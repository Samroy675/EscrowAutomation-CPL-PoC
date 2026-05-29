namespace FNF.EscrowAutomation.CPL.Application.Interfaces
{
    public interface IServiceBusPublisher
    {
        Task PublishAsync<T>(T message, string eventType);
    }
}
