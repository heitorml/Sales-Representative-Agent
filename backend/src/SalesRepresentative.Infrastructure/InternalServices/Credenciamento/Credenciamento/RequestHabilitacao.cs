namespace SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento
{
    public class RequestHabilitacao
    {
        public string documentNumber { get; set; } = string.Empty;
        public string uuid { get; set; } = string.Empty;
        public bool serparPromotional { get; set; }
        public Contact contact { get; set; } = new();
        public Bankdata bankData { get; set; } = new();
        public Affiliation[] affiliations { get; set; } = [];
    }

    public class Contact
    {
        public string documentNumber { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
    }

    public class Bankdata
    {
        public string name { get; set; } = string.Empty;
        public string account { get; set; } = string.Empty;
        public string agency { get; set; } = string.Empty;
        public string code { get; set; } = string.Empty;
    }

    public class Affiliation
    {
        public string acquirerCode { get; set; } = string.Empty;
        public string pv { get; set; } = string.Empty;
        public string ecVan { get; set; } = string.Empty;
    }
}
