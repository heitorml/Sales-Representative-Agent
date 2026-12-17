namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade
{
    /// <summary>Representa o resultado da consulta de elegibilidade e os produtos associados.</summary>
    public class EligibilityResponse
    {
        public string id { get; set; } = string.Empty;
        public string documentNumber { get; set; } = string.Empty;
        public Status[] status { get; set; } = [];
        public Eligibleproduct[] eligibleProducts { get; set; } = [];
        public Registeredproduct[] registeredProducts { get; set; } = [];
        public string companyName { get; set; } = string.Empty;
    }

    /// <summary>Representa uma ocorrência de status registrada para a elegibilidade.</summary>
    public class Status
    {
        public DateTime dateRegister { get; set; }
        public int status { get; set; }
        public string description { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
        public bool current { get; set; }
    }

    /// <summary>Representa um produto para o qual o cliente está elegível.</summary>
    public class Eligibleproduct
    {
        public string acronyms { get; set; } = string.Empty;
        public string code { get; set; } = string.Empty;
        public Businesscondition businessCondition { get; set; } = new();
    }

    /// <summary>Representa um produto já registrado para o cliente.</summary>
    public class Registeredproduct
    {
        public string acronyms { get; set; } = string.Empty;
        public string code { get; set; } = string.Empty;
        public Businesscondition businessCondition { get; set; } = new();
    }

    /// <summary>Representa as condições comerciais associadas a um produto.</summary>
    public class Businesscondition
    {
        public float administrationFee { get; set; }
        public float paymentManagementFee { get; set; }
        public float transactionFee { get; set; }
        public int joinFee { get; set; }
        public bool annualFee { get; set; }
        public int closeDay { get; set; }
        public int refundPeriod { get; set; }
    }

    /// <summary>Representa os erros retornados pela aplicação de elegibilidade.</summary>
    public class Errors
    {
        public string application { get; set; } = string.Empty;
        public string[] messages { get; set; } = [];
    }
}
