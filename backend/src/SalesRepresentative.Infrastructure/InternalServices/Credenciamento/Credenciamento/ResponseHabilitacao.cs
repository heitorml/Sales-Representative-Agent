namespace SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento
{
    /// <summary>Representa a confirmação retornada por uma solicitação de habilitação.</summary>
    public class ResponseHabilitacao
    {
        public string id { get; set; } = string.Empty;
        public bool success { get; set; }
        public string message { get; set; } = string.Empty;
    }

    /// <summary>Representa os detalhes de erro retornados pela API de credenciamento.</summary>
    public class ResponseErrorsHabilitacao
    {
        public string type { get; set; } = string.Empty;
        public string title { get; set; } = string.Empty;
        public int status { get; set; }
        public string detail { get; set; } = string.Empty;
        public string instance { get; set; } = string.Empty;
        public string additionalProp1 { get; set; } = string.Empty;
        public string additionalProp2 { get; set; } = string.Empty;
        public string additionalProp3 { get; set; } = string.Empty;
    }
}
