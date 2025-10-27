using GraphQL.Client.Http;
using GraphQL;
using GraphQLClient.Models;
using GraphQL.Client.Serializer.SystemTextJson;

namespace GraphQLClient.Services
{
    public class LightSparkService
    {
        private readonly GraphQLHttpClient _graphQLHttpClient;

        public LightSparkService(string endpoint)
        {   
            _graphQLHttpClient = new GraphQLHttpClient(endpoint, new SystemTextJsonSerializer());
        }

        //public async Task<Invoice> CreateInvoice(decimal amount, string memo)
        //{
        //    var request = new GraphQLRequest
        //    {
        //        Query = @"
        //            mutation CreateInvoice($amount: Float!, $memo: String!) {
        //                createInvoice(input: {amount: $amount, memo: $memo}) {
        //                    invoice {
        //                        id
        //                        encodedPaymentRequest
        //                        amount
        //                        memo
        //                    }
        //                }
        //            }",
        //        Variables = new
        //        {
        //            amount,
        //            memo
        //        }
        //    };

        //    var response = await _graphQLHttpClient.SendMutationAsync<CreateInvoiceResponse>(request);
        //    return response.Data?.CreateInvoice?.Invoice;
        //}

        //public async Task<SendPaymentInput> SendPayment(string paymentRequest)
        //{
        //    var request = new GraphQLRequest
        //    {
        //        Query = @"
        //            mutation SendPayment($paymentRequest: String!) {
        //                sendPayment(input: {paymentRequest: $paymentRequest}) {
        //                    payment {
        //                        id
        //                        status
        //                        amount
        //                    }
        //                }
        //            }",
        //        Variables = new
        //        {
        //            paymentRequest
        //        }
        //    };

        //    var response = await _graphQLHttpClient.SendMutationAsync<SendPaymentResponse>(request);
        //    return response.Data?.SendPayment?.Payment;
        //}

        //public async Task<Invoice> ReceivePayment(string invoiceId)
        //{
        //    var request = new GraphQLRequest
        //    {
        //        Query = @"
        //            query GetInvoice($invoiceId: ID!) {
        //                invoice(id: $invoiceId) {
        //                    id
        //                    status
        //                    amount
        //                    memo
        //                }
        //            }",
        //        Variables = new
        //        {
        //            invoiceId
        //        }
        //    };

        //    var response = await _graphQLHttpClient.SendQueryAsync<GetInvoiceResponse>(request);
        //    return response.Data?.Invoice;
        //}

        //public async Task<FundingTransaction> Funding(decimal amount)
        //{
        //    var request = new GraphQLRequest
        //    {
        //        Query = @"
        //            mutation FundWallet($amount: Float!) {
        //                fundWallet(input: {amount: $amount}) {
        //                    fundingTransaction {
        //                        id
        //                        status
        //                        amount
        //                    }
        //                }
        //            }",
        //        Variables = new
        //        {
        //            amount
        //        }
        //    };

        //    var response = await _graphQLHttpClient.SendMutationAsync<FundWalletResponse>(request);
        //    return response.Data?.FundWallet?.FundingTransaction;
        //}

        //public async Task<Withdrawal> Withdrawals(decimal amount, string destination)
        //{
        //    var request = new GraphQLRequest
        //    {
        //        Query = @"
        //            mutation Withdraw($amount: Float!, $destination: String!) {
        //                withdraw(input: {amount: $amount, destination: $destination}) {
        //                    withdrawal {
        //                        id
        //                        status
        //                        amount
        //                        destination
        //                    }
        //                }
        //            }",
        //        Variables = new
        //        {
        //            amount,
        //            destination
        //        }
        //    };

        //    var response = await _graphQLHttpClient.SendMutationAsync<WithdrawResponse>(request);
        //    return response.Data?.Withdraw?.Withdrawal;
        //}
    }
}
