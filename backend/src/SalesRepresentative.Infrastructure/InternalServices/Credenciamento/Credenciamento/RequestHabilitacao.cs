namespace SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento
{
    /// <summary>Representa os dados necessários para solicitar a habilitação de um cliente.</summary>
    public class RequestHabilitacao
    {
        public string documentNumber { get; set; } = string.Empty;
        public string uuid { get; set; } = string.Empty;
        public bool serparPromotional { get; set; }
        public Contact contact { get; set; } = new();
        public Bankdata bankData { get; set; } = new();
        public Affiliation[] affiliations { get; set; } = [];
    }

    /// <summary>Representa os dados de contato do cliente no credenciamento.</summary>
    public class Contact
    {
        public string documentNumber { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
    }

    /// <summary>Representa os dados bancários informados no credenciamento.</summary>
    public class Bankdata
    {
        public string name { get; set; } = string.Empty;
        public string account { get; set; } = string.Empty;
        public string agency { get; set; } = string.Empty;
        public string code { get; set; } = string.Empty;
    }

    /// <summary>Representa os dados de afiliação de um adquirente.</summary>
    public class Affiliation
    {
        public string acquirerCode { get; set; } = string.Empty;
        public string pv { get; set; } = string.Empty;
        public string ecVan { get; set; } = string.Empty;
    }
}
