using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;

using FNF.EscrowAutomation.CPL.Shared.Configurations;

namespace FNF.EscrowAutomation.CPL.Infrastructure.Messaging;

public class ServiceBusSubscriber
{
    private readonly AzureSettings _azureSettings;
    private readonly ServiceBusProcessor _serviceBusProcessor;

    public ServiceBusSubscriber(IOptions<AzureSettings> azureSettings)
    {
        _azureSettings = azureSettings.Value;

        var client = new ServiceBusClient(
            _azureSettings.ServiceBusConnectionString);

        _serviceBusProcessor = client.CreateProcessor(
            _azureSettings.TopicName,
            _azureSettings.SubscriptionName,
            new ServiceBusProcessorOptions());
    }

    public async Task StartProcessingAsync(
        Func<ProcessMessageEventArgs, Task> messageHandler,
        Func<ProcessErrorEventArgs, Task> errorHandler)
    {
        _serviceBusProcessor.ProcessMessageAsync += messageHandler;

        _serviceBusProcessor.ProcessErrorAsync += errorHandler;

        await _serviceBusProcessor.StartProcessingAsync();
    }

    public async Task StopProcessingAsync()
    {
        await _serviceBusProcessor.StopProcessingAsync();
    }
}