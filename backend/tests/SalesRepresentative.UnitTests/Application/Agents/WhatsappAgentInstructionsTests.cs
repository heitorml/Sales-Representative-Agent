using SalesRepresentative.Application.Agents.WhatsappInterpreter;

namespace SalesRepresentative.UnitTests.Application.Agents;

public class WhatsappAgentInstructionsTests
{
    [Fact]
    public void GetInstructions_InstrucaoGerada_DeveDefinirInterpretacaoEFormatoDaMensagem()
    {
        var instructions = WhatsappAgentInstructions.GetInstructions();

        Assert.False(string.IsNullOrWhiteSpace(instructions));
        Assert.Contains("WhatsApp", instructions);
        Assert.Contains("ReservationTemplate", instructions);
        Assert.Contains("JSON estruturado", instructions);
        Assert.Contains("respostas rápidas", instructions);
    }
}
