using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using System.Text.Json;

using FNF.EscrowAutomation.CPL.Application.Interfaces;
using FNF.EscrowAutomation.CPL.Shared.Configurations;
using FNF.EscrowAutomation.CPL.Shared.Models;

namespace FNF.EscrowAutomation.CPL.Infrastructure.Messaging;

public class ServiceBusPublisher : IServiceBusPublisher
{
    private readonly AzureSettings _azureSettings;
    private readonly ServiceBusClient _serviceBusClient;
    private readonly ServiceBusSender _serviceBusSender;

    public ServiceBusPublisher(IOptions<AzureSettings> azureSettings)
    {
        _azureSettings = azureSettings.Value;

        _serviceBusClient = new ServiceBusClient(
            _azureSettings.ServiceBusConnectionString);

        _serviceBusSender = _serviceBusClient.CreateSender(
            _azureSettings.TopicName);
    }

    public async Task PublishAsync<T>(T message, string eventType)
    {
        var envelope = new ServiceBusEnvelope
        {
            EventType = eventType,
            CorrelationId = Guid.NewGuid().ToString(),
            Payload = message
        };

        var serializedMessage = JsonSerializer.Serialize(envelope);

        var serviceBusMessage = new ServiceBusMessage(serializedMessage)
        {
            Subject = eventType
        };

        await _serviceBusSender.SendMessageAsync(serviceBusMessage);
    }
}