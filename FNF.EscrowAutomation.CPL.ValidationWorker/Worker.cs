using Azure.Messaging.ServiceBus;
using FNF.EscrowAutomation.CPL.Application.Interfaces;
using FNF.EscrowAutomation.CPL.Domain.Entities;
using FNF.EscrowAutomation.CPL.Domain.Interfaces;
using FNF.EscrowAutomation.CPL.Infrastructure.Messaging;
using FNF.EscrowAutomation.CPL.Shared.Events;
using FNF.EscrowAutomation.CPL.Shared.Models;
using System.Text.Json;

namespace FNF.EscrowAutomation.CPL.ValidationWorker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ServiceBusSubscriber _serviceBusSubscriber;
    private readonly IServiceScopeFactory _scopeFactory;

    public Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory scopeFactory,
        ServiceBusSubscriber serviceBusSubscriber)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _serviceBusSubscriber = serviceBusSubscriber;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Validation Worker started.");

        await _serviceBusSubscriber.StartProcessingAsync(
            HandleMessageAsync,
            HandleErrorAsync);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }

    private async Task HandleMessageAsync(
        ProcessMessageEventArgs args)
    {
        var messageBody = args.Message.Body.ToString();

        _logger.LogInformation(
            "Validation message received: {Message}",
            messageBody);

        var envelope =
            JsonSerializer.Deserialize<ServiceBusEnvelope>(
                messageBody);

        if (envelope is null)
        {
            await args.CompleteMessageAsync(args.Message);
            return;
        }

        if (envelope.EventType != nameof(ContentExtractedEvent))
        {
            await args.CompleteMessageAsync(args.Message);
            return;
        }

        var contentExtractedEvent =
            JsonSerializer.Deserialize<ContentExtractedEvent>(
                envelope.Payload.ToString());

        if (contentExtractedEvent is null)
        {
            await args.CompleteMessageAsync(args.Message);
            return;
        }

        using var scope = _scopeFactory.CreateScope();

        var extractedRepository =
            scope.ServiceProvider
                .GetRequiredService<IExtractedDocumentRepository>();

        var validationService =
            scope.ServiceProvider
                .GetRequiredService<IValidationService>();

        var extractedDocument =
            await extractedRepository.GetByOrderIdAsync(
                contentExtractedEvent.OrderId);

        if (extractedDocument is null)
        {
            _logger.LogWarning(
                "No extracted document found for OrderId {OrderId}",
                contentExtractedEvent.OrderId);

            await args.CompleteMessageAsync(args.Message);
            return;
        }

        var validationResult =
    await validationService.ValidateOrderAsync(
        contentExtractedEvent.OrderId,
        extractedDocument.ExtractedJson);

        var validationResultRepository =
            scope.ServiceProvider
                .GetRequiredService<IValidationResultRepository>();

        var orderRepository =
            scope.ServiceProvider
                .GetRequiredService<IOrderRepository>();

        var resultEntity = new ValidationResults
        {
            OrderId = contentExtractedEvent.OrderId,
            IsValid = validationResult.IsValid,
            ValidationDetails =
                string.Join("; ", validationResult.Errors),
            CreatedAt = DateTime.UtcNow
        };

        await validationResultRepository.SaveAsync(resultEntity);

        var order =
            await orderRepository.GetByOrderIdAsync(
                contentExtractedEvent.OrderId);

        if (order != null)
        {
            order.ValidationStatus =
                validationResult.IsValid
                    ? "Validated"
                    : "ValidationFailed";

            order.UpdatedAt = DateTime.UtcNow;

            await orderRepository.UpdateAsync(order);
        }

        _logger.LogInformation(
            "Validation completed for OrderId {OrderId}. Result: {Result}",
            contentExtractedEvent.OrderId,
            validationResult.IsValid);

        await args.CompleteMessageAsync(args.Message);
    }

    private Task HandleErrorAsync(
        ProcessErrorEventArgs args) 
    {
        _logger.LogError(
            args.Exception,
            "Error occurred while processing validation message.");

        return Task.CompletedTask;
    }
}