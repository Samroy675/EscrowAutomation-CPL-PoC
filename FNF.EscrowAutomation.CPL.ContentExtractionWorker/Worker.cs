using Azure.Messaging.ServiceBus;
using FNF.EscrowAutomation.CPL.Application.Interfaces;
using FNF.EscrowAutomation.CPL.Domain.Entities;
using FNF.EscrowAutomation.CPL.Domain.Interfaces;
using FNF.EscrowAutomation.CPL.Infrastructure.Messaging;
using FNF.EscrowAutomation.CPL.Shared.Events;
using FNF.EscrowAutomation.CPL.Shared.Models;
using System.Text.Json;

namespace FNF.EscrowAutomation.CPL.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IDocumentIntelligenceService _documentIntelligenceService;
    private readonly IAzureOpenAiService _azureOpenAiService;
    private readonly ServiceBusSubscriber _serviceBusSubscriber;
    private readonly IServiceScopeFactory _scopeFactory;

    public Worker(
        ILogger<Worker> logger,
        IDocumentIntelligenceService documentIntelligenceService, 
        IAzureOpenAiService azureOpenAiService,
        IServiceScopeFactory scopeFactory,
        ServiceBusSubscriber serviceBusSubscriber)
    {
        _logger = logger;
        _documentIntelligenceService = documentIntelligenceService;
        _azureOpenAiService = azureOpenAiService;
        _scopeFactory = scopeFactory;
        _serviceBusSubscriber = serviceBusSubscriber;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker started.");

        await _serviceBusSubscriber.StartProcessingAsync(
            HandleMessageAsync,
            HandleErrorAsync);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task HandleMessageAsync(
        ProcessMessageEventArgs args)
    {
        var messageBody = args.Message.Body.ToString();

        _logger.LogInformation(
            "Message received: {Message}",
            messageBody);

        var envelope = JsonSerializer.Deserialize<ServiceBusEnvelope>(
            messageBody);

        if(envelope is null)
        {
            await args.CompleteMessageAsync(args.Message);
            return;
        }

        if (envelope?.EventType != nameof(OrderCreatedEvent))
        {
            await args.CompleteMessageAsync(args.Message);
            return;
        }

        if (envelope is not null)
        {
            var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(
                envelope.Payload.ToString());

            if (orderEvent is not null)
            {
                var extractedText =
                    await _documentIntelligenceService
                        .ExtractTextAsync(orderEvent.DocumentPath);

                Console.WriteLine();
                Console.WriteLine();


                Console.WriteLine(
                    "========== EXTRACTED TEXT ==========");

                Console.WriteLine(extractedText);

                Console.WriteLine(
                    "====================================");

                var structuredJson = await _azureOpenAiService.ExtractStructuredDataAsync(extractedText);

                Console.WriteLine();
                Console.WriteLine();

                Console.WriteLine(
                    "========== STRUCTURED JSON ==========");

                Console.WriteLine(structuredJson);

                Console.WriteLine(
                    "====================================");

                Console.WriteLine();
                Console.WriteLine();

                using var scope = _scopeFactory.CreateScope();

                var repository = scope.ServiceProvider.GetRequiredService<IExtractedDocumentRepository>();

                structuredJson = structuredJson.Replace("```json","").Replace("```", "").Trim();

                await repository.SaveAsync(new ExtractedDocument
                {
                    OrderId = orderEvent.OrderId,
                    ExtractedJson = structuredJson,
                    CreatedAt = DateTime.UtcNow
                });

                var publisher = scope.ServiceProvider.GetRequiredService<IServiceBusPublisher>();

                await publisher.PublishAsync(
                    new ContentExtractedEvent
                    {
                        OrderId = orderEvent.OrderId,
                     },
                    nameof(ContentExtractedEvent));
            }
        }
            await args.CompleteMessageAsync(args.Message);
    }

    private Task HandleErrorAsync(
        ProcessErrorEventArgs args)
    {
        _logger.LogError(
            args.Exception,
            "Error occurred while processing Service Bus message.");

        return Task.CompletedTask;
    }
}