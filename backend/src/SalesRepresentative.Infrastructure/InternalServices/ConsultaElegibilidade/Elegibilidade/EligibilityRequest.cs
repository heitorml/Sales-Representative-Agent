namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade
{
    /// <summary>Representa a solicitação de consulta de elegibilidade de um cliente.</summary>
    public class EligibilityRequest
    {
        public string DocumentNumber { get; set; } = string.Empty;
    }
}
