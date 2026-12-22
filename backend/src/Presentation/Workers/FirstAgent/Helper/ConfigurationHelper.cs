using Microsoft.Extensions.Configuration;

namespace FirstAgent
{
    public static class ConfigurationHelper
    {
        private static IConfiguration? s_configuration;

        public static void SetConfiguration(IConfiguration configuration)
        {
            s_configuration = configuration;
        }

        public static IConfiguration GetConfiguration()
        {
            if (s_configuration == null)
            {
                throw new InvalidOperationException(
                    "Configuration not initialized. Call ConfigurationHelper.SetConfiguration() first.");
            }

            return s_configuration;
        }
    }
}
