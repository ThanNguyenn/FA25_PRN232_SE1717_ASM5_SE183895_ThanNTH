using EVServiceCenter.BusinessObject.Shared.Models.ThanNTH;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

// Alias for clarity
using CenterPartThanNthObject = EVServiceCenter.BusinessObject.Shared.Models.ThanNTH.CenterPartThanNth;

namespace EVServiceCenter.CenterPartThanNth.Microservices.ThanNTH.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CenterPartThanNthsController : ControllerBase
{
    private readonly ILogger<CenterPartThanNthsController> _logger;
    private readonly IBus _bus;

    private static readonly List<CenterPartThanNthObject> _centerPartThanNths = new();

    public CenterPartThanNthsController(ILogger<CenterPartThanNthsController> logger, IBus bus)
    {
        _logger = logger;
        _bus = bus;

        if (_centerPartThanNths.Count == 0)
        {
            SeedMockData();
        }
    }

    private void SeedMockData()
    {
        _centerPartThanNths.Add(new CenterPartThanNthObject
        {
            CenterPartThanNthid = 1,
            PartId = 1,
            CenterId = 1,
            AvailableQuantity = 10,
            MinimumQuantity = 2,
            Description = "Center Part 1",
            PartStatus = "Available",
            IsDeleted = false,
            CreateDate = DateTime.Now,
            UpdateDate = DateTime.Now,
            Part = new PartThanNth
            {
                PartThanNthid = 1,
                PartName = "Part 1",
                Price = 100.0,
                CompanyName = "Company A",
                Description = "Description for Part 1"
            },
            Center = new ServiceCenterHieupt
            {
                ServiceCenterHieuptId = 1,
                ServiceCenterName = "Service Center 1",
                Address = "123 Main St",
                Status = "Open",
                TimeOpen = new TimeOnly(8, 0),
                TimeClose = new TimeOnly(18, 0),
                Rating = 4.5,
                PhoneNumber = "123-456-7890",
                Email = "servicecenter1@example.com"
            }
        });

        _logger.LogInformation("Seeded initial mock CenterPartThanNth data at startup time: {Time}.", DateTime.UtcNow);
    }

    // GET: api/CenterPartThanNths
    [HttpGet]
    public ActionResult<IEnumerable<CenterPartThanNthObject>> GetAll()
    {
        _logger.LogInformation("Retrieving {Count} CenterPartThanNth records at {Time}.", _centerPartThanNths.Count, DateTime.UtcNow);
        return Ok(_centerPartThanNths);
    }

    // GET: api/CenterPartThanNths/5
    [HttpGet("{id}")]
    public ActionResult<CenterPartThanNthObject> GetById(int id)
    {
        var item = _centerPartThanNths.FirstOrDefault(x => x.CenterPartThanNthid == id);
        _logger.LogInformation("Retrieving CenterPartThanNth with ID {Id} at {Time}.", id, DateTime.UtcNow);
        if (item == null)
            return NotFound($"CenterPartThanNth with ID {id} not found.");
        return Ok(item);
    }

    // POST: api/CenterPartThanNths
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CenterPartThanNthObject newItem)
    {
        if (newItem == null)
            return BadRequest("Invalid data.");

        newItem.CenterPartThanNthid = _centerPartThanNths.Any()
            ? _centerPartThanNths.Max(x => x.CenterPartThanNthid) + 1
            : 1;

        newItem.CreateDate = DateTime.Now;
        newItem.UpdateDate = DateTime.Now;

        _centerPartThanNths.Add(newItem);

        // Publish to RabbitMQ
        var uri = new Uri("rabbitmq://localhost/centerPartThanNthQueue");
        var endPoint = await _bus.GetSendEndpoint(uri);
        await endPoint.Send(newItem);

        _logger.LogInformation(
            "CenterPartThanNth {Item} sent to queue at {Time}.",
            JsonSerializer.Serialize(newItem),
            DateTime.Now
        );

        return CreatedAtAction(nameof(GetById), new { id = newItem.CenterPartThanNthid }, newItem);
    }

    // PUT: api/CenterPartThanNths/5
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] CenterPartThanNthObject updatedItem)
    {
        var existing = _centerPartThanNths.FirstOrDefault(x => x.CenterPartThanNthid == id);
        if (existing == null)
            return NotFound($"CenterPartThanNth with ID {id} not found.");

        existing.PartId = updatedItem.PartId;
        existing.CenterId = updatedItem.CenterId;
        existing.AvailableQuantity = updatedItem.AvailableQuantity;
        existing.MinimumQuantity = updatedItem.MinimumQuantity;
        existing.Description = updatedItem.Description;
        existing.PartStatus = updatedItem.PartStatus;
        existing.IsDeleted = updatedItem.IsDeleted;
        existing.UpdateDate = DateTime.Now;

        existing.Part = updatedItem.Part;
        existing.Center = updatedItem.Center;

        _logger.LogInformation("CenterPartThanNth with ID {Id} updated at {Time}.", id, DateTime.UtcNow);
        return Ok(existing);
    }

    // DELETE: api/CenterPartThanNths/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _centerPartThanNths.FirstOrDefault(x => x.CenterPartThanNthid == id);
        if (existing == null)
            return NotFound($"CenterPartThanNth with ID {id} not found.");

        _centerPartThanNths.Remove(existing);
        _logger.LogInformation("CenterPartThanNth with ID {Id} deleted at {Time}.", id, DateTime.UtcNow);
        return NoContent();
    }
}
