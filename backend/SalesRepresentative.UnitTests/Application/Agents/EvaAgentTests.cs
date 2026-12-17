using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using SalesRepresentative.Application.Agents.Eva;
using Microsoft.Agents.AI;

namespace SalesRepresentative.UnitTests.Application.Agents;

public class EvaAgentTests
{
    [Fact]
    public void AddAgentEva_DependenciasConfiguradas_DeveCriarAgente()
    {
        var azureClient = new AzureOpenAIClient(
            new Uri("https://example.openai.azure.com"),
            new AzureKeyCredential("unit-test-key"));
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConsultaService:FullUrl"] = "https://example.test/cards",
                ["EligibilityService:FullUrl"] = "https://example.test/eligibility",
                ["EligibilityService:FullUrlCredenciamento"] = "https://example.test/enrollment",
                ["SaldoService:FullUrl"] = "https://example.test/balance",
                ["SaldoService:Token"] = "unit-test-token",
                ["ReemissaoService:FullUrl"] = "https://example.test/reissues",
                ["ReemissaoService:Token"] = "unit-test-token",
                ["LogisticaService:FullUrl"] = "https://example.test/deliveries"
            })
            .Build();

        var agent = EvaAgent.AddAgentEva(
            azureClient,
            Mock.Of<IServiceScopeFactory>(),
            configuration);

        Assert.IsType<ChatClientAgent>(agent);
    }
}
