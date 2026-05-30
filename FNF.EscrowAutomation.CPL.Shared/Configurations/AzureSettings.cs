namespace FNF.EscrowAutomation.CPL.Shared.Configurations
{
    public class AzureSettings
    {
        public string ServiceBusConnectionString { get; set; } = default!;
        public string TopicName { get; set; } = default!;
        public string SubscriptionName { get; set; } = default!;


        public string DocumentIntelligenceEndpoint { get; set; } = default!;
        public string DocumentIntelligenceKey { get; set; } = default!;


        public string OpenAiEndpoint { get; set; } = default!;
        public string OpenAiKey { get; set; } = default!;
        public string OpenAiDeploymentName { get; set; } = default!;


        public string SqlConnectionString { get; set; } = default!;
    }
}
