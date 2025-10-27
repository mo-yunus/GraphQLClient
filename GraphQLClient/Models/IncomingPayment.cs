using GraphQLClient.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLClient.Models
{
    public class IncomingPayment
    {
        // 1. ID
        public string Id { get; set; } = default!;

        // 2. created_at
        public DateTime CreatedAt { get; set; }

        // 3. updated_at
        public DateTime UpdatedAt { get; set; }

        // 4. status (enum: SUCCESS, FAILED, PENDING, etc.)
        public TransactionStatus Status { get; set; }

        // 5. resolved_at (optional)
        public DateTime? ResolvedAt { get; set; }

        // 6. amount (nested object)
        public CurrencyAmount Amount { get; set; } = default!;

        // 7. transaction_hash (optional)
        public string? TransactionHash { get; set; }

        // 8. is_uma
        public bool IsUma { get; set; }

        // 9. destination (nested object)
        public LightsparkNode Destination { get; set; } = default!;

        // 10. attempts (nested object connection)
        public IncomingPaymentToAttemptsConnection Attempts { get; set; } = default!;

        // 11. payment_request (optional)
        public PaymentRequest? PaymentRequest { get; set; }

        // 12. uma_post_transaction_data (optional list)
        public List<PostTransactionData>? UmaPostTransactionData { get; set; }

        // 13. is_internal_payment
        public bool IsInternalPayment { get; set; }
    }


    public class IncomingPaymentsForInvoiceResponse
    {
        public List<IncomingPayment> Payments { get; set; } = new();
    }

    public class LightsparkNode
    {
        // 1. id
        public string Id { get; set; } = default!;

        // 2. created_at
        public DateTime CreatedAt { get; set; }

        // 3. updated_at
        public DateTime UpdatedAt { get; set; }

        // 4. alias (optional)
        public string? Alias { get; set; }

        // 5. bitcoin_network
        public BitcoinNetwork BitcoinNetwork { get; set; }

        // 6. color (optional)
        public string? Color { get; set; }

        // 7. conductivity (optional) — deprecated
        public int? Conductivity { get; set; }

        // 8. display_name
        public string DisplayName { get; set; } = default!;

        // 9. public_key (optional)
        public string? PublicKey { get; set; }

        // 10. addresses
        public NodeToAddressesConnection? Addresses { get; set; }

        // 11. owner
        public LightsparkNodeOwner Owner { get; set; } = default!;

        // 12. channels
        public LightsparkNodeToChannelsConnection? Channels { get; set; }

        // 13. status (optional)
        public LightsparkNodeStatus? Status { get; set; }

        // 14. total_balance (deprecated)
        public CurrencyAmount? TotalBalance { get; set; }

        // 15. total_local_balance (deprecated)
        public CurrencyAmount? TotalLocalBalance { get; set; }

        // 16. local_balance (deprecated)
        public CurrencyAmount? LocalBalance { get; set; }

        // 17. remote_balance (deprecated)
        public CurrencyAmount? RemoteBalance { get; set; }

        // 18. blockchain_balance (deprecated)
        public BlockchainBalance? BlockchainBalance { get; set; }

        // 19. uma_prescreening_utxos
        public List<string> UmaPrescreeningUtxos { get; set; } = new();

        // 20. balances
        public Balances? Balances { get; set; }

        // 21. daily_liquidity_forecasts
        public LightsparkNodeToDailyLiquidityForecastsConnection? DailyLiquidityForecasts { get; set; }
    }

}
