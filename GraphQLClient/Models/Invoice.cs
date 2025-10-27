namespace GraphQLClient.Models
{
    public class Invoice
    {
        public string Id { get; set; } = default!;
        public string? Memo { get; set; }
        public long AmountMsats { get; set; }
        public int ExpirySecs { get; set; }
        public string? PaymentHash { get; set; }
    }

    public class CreateInvoiceResponse
    {
        public Invoice Invoice { get; set; } = default!;
    }

    public class CreateInvoicePayload
    {
        public Invoice Invoice { get; set; }
    }

    public class GetInvoiceResponse
    {
        public Invoice Invoice { get; set; }
    }
}