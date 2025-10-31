using EVServiceCenter.BusinessObject.Shared.Models.ThanNTH;
using MassTransit;

namespace EVServiceCenter.PartThanNth.Microservices.ThanNTH.Consumer;

public class CenterPartThanNthMicroserviceConsumer : IConsumer<CenterPartThanNth>
{
    private readonly ILogger<CenterPartThanNthMicroserviceConsumer> _logger;
    public CenterPartThanNthMicroserviceConsumer(ILogger<CenterPartThanNthMicroserviceConsumer> logger)
    {
        _logger = logger;
    }
    public async Task Consume(ConsumeContext<CenterPartThanNth> context)
    {
        var receiveData = context.Message;

        var receiveDataJsonString = System.Text.Json.JsonSerializer.Serialize(receiveData);

        var logMessage = string.Format("CenterPartThanNth {0} has been received from the queue at {1}.", receiveDataJsonString, DateTime.Now);
        _logger.LogInformation(logMessage);
    }
}
