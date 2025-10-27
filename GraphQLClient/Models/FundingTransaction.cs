namespace GraphQLClient.Models
{
    public class FundingTransaction
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public decimal Amount { get; set; }
    }

    public class FundWalletResponse
    {
        public FundWalletPayload FundWallet { get; set; }
    }

    public class FundWalletPayload
    {
        public FundingTransaction FundingTransaction { get; set; }
    }
}