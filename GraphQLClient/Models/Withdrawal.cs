namespace GraphQLClient.Models
{
    public class Withdrawal
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public decimal Amount { get; set; }
        public string Destination { get; set; }
    }

    public class WithdrawResponse
    {
        public WithdrawPayload Withdraw { get; set; }
    }

    public class WithdrawPayload
    {
        public Withdrawal Withdrawal { get; set; }
    }
}