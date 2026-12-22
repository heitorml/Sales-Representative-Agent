using Azure;

namespace SalesRepresentative.Api.Configs
{
    public static class AIConfig
    {
        private static readonly Lazy<(Uri Endpoint, AzureKeyCredential KeyCredential)> s_values =
        new(() =>
        {
            var endpoint = Environment.GetEnvironmentVariable("AIConfig:Endpoint");
            var key = Environment.GetEnvironmentVariable("AIConfig:APIKey");

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException(
                    "Environment variables 'AIConfig:Endpoint' and 'AIConfig:APIKey' must be set.");
            }

            return (new Uri(endpoint), new AzureKeyCredential(key));
        }, isThreadSafe: true);

        public static Uri Endpoint => s_values.Value.Endpoint;
        public static AzureKeyCredential KeyCredential => s_values.Value.KeyCredential;
        public static string ModelDeployment => "gpt-4o";
        public static (Uri Endpoint, AzureKeyCredential KeyCredential) GetValues() => s_values.Value;
    }
}

