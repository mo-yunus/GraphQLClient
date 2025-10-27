namespace GraphQLClient.Models
{
    public class SendPaymentInput
    {
        public string NodeId { get; set; } = default!;
        public string DestinationPublicKey { get; set; } = default!;
        public int TimeoutSecs { get; set; }
        public long AmountMsats { get; set; }
        public long MaximumFeesMsats { get; set; }
        public string? IdempotencyKey { get; set; }
    }

    public class OutgoingPayment
    {
        public string Id { get; set; } = default!;
        public string Status { get; set; } = default!;
        public long AmountMsats { get; set; }
        public long FeesMsats { get; set; }
        public string DestinationPublicKey { get; set; } = default!;
    }

    public class SendPaymentResponse
    {
        public  OutgoingPayment Payment { get; set; }
    }

    public class SendPaymentResponseWrapper
    {
        public SendPaymentResponse SendPayment { get; set; }
    }
}