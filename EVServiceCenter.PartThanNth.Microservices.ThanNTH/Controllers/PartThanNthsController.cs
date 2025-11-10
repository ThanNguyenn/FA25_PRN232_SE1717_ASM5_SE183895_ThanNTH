using EVServiceCenter.BusinessObject.Shared.Models.ThanNTH;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

using PartThanNthObject = EVServiceCenter.BusinessObject.Shared.Models.ThanNTH.PartThanNth;
namespace EVServiceCenter.PartThanNth.Microservices.ThanNTH.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PartThanNthsController : ControllerBase
{
    private readonly ILogger<PartThanNthsController> _logger;
    private readonly IBus _bus;

    // In-memory mock data
    private static readonly List<PartThanNthObject> _partThanNths = new();

    public PartThanNthsController(ILogger<PartThanNthsController> logger, IBus bus)
    {
        _logger = logger;
        _bus = bus;

        // Seed once at startup
        if (_partThanNths.Count == 0)
        {
            SeedMockData();
        }
    }

    private void SeedMockData()
    {
        _partThanNths.AddRange(new[]
        {
            new PartThanNthObject
            {
                PartThanNthid = 1,
                PartName = "Brake Pad",
                Price = 50.0,
                CompanyName = "AutoTech Co.",
                Description = "High-durability brake pad for EVs"
            },
            new PartThanNthObject
            {
                PartThanNthid = 2,
                PartName = "Battery Module",
                Price = 1200.0,
                CompanyName = "PowerCore Inc.",
                Description = "Lithium-ion battery module for electric vehicles"
            },
            new PartThanNthObject
            {
                PartThanNthid = 3,
                PartName = "Charging Port",
                Price = 150.0,
                CompanyName = "ChargeX Systems",
                Description = "Universal Type-2 charging port assembly"
            },
            new PartThanNthObject
            {
                PartThanNthid = 4,
                PartName = "Cooling Fan",
                Price = 85.0,
                CompanyName = "ThermoDrive Ltd.",
                Description = "High-efficiency motor cooling fan"
            }
        });

        _logger.LogInformation("Seeded {Count} mock parts at startup time: {Time}", _partThanNths.Count, DateTime.UtcNow);
    }

    // GET: api/PartThanNths
    [HttpGet]
    public ActionResult<IEnumerable<PartThanNthObject>> GetAll()
    {
        _logger.LogInformation("Retrieving all parts. Total count: {Count} at {Time}", _partThanNths.Count, DateTime.UtcNow);
        return Ok(_partThanNths);
    }

    // GET: api/PartThanNths/5
    [HttpGet("{id}")]
    public ActionResult<PartThanNthObject> GetById(int id)
    {
        var part = _partThanNths.FirstOrDefault(p => p.PartThanNthid == id);
        _logger.LogInformation("Retrieving part with ID {Id} at {Time}", id, DateTime.UtcNow);
        if (part == null)
            return NotFound($"Part with ID {id} not found.");
        return Ok(part);
    }

    // POST (optional for now, can be used later for admin UI)
    [HttpPost]
    public IActionResult Post([FromBody] PartThanNthObject newPart)
    {
        if (newPart == null)
            return BadRequest("Invalid part data.");

        newPart.PartThanNthid = _partThanNths.Any()
            ? _partThanNths.Max(p => p.PartThanNthid) + 1
            : 1;

        _partThanNths.Add(newPart);
        _logger.LogInformation("Added new part: {Name}", newPart.PartName);
        return CreatedAtAction(nameof(GetById), new { id = newPart.PartThanNthid }, newPart);
    }
}
