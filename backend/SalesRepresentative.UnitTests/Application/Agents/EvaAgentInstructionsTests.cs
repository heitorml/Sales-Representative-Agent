using SalesRepresentative.Application.Agents.Eva;

namespace SalesRepresentative.UnitTests.Application.Agents;

public class EvaAgentInstructionsTests
{
    [Fact]
    public void GetInstructions_InstrucaoGerada_DeveIncluirRegrasDeAtendimentoEElegibilidade()
    {
        var instructions = EvaAgentInstructions.GetInstructions();

        Assert.False(string.IsNullOrWhiteSpace(instructions));
        Assert.Contains("Português Brasileiro", instructions);
        Assert.Contains("Nunca invente informações", instructions);
        Assert.Contains("ConsultaElegibilidade.ConsultaElegibilidade", instructions);
        Assert.Contains("ConsultaEntrega.ConsultaEntregaAsync", instructions);
    }
}
