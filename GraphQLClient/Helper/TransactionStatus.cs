using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLClient.Generic
{
    public enum TransactionStatus
    {
        SUCCESS,
        FAILED,
        PENDING,
        NOT_STARTED,
        EXPIRED,
        CANCELLED
    }

    public enum InvoiceType
    {
        STANDARD,
        AMP
    }

    public class CurrencyAmount
    {
        public long OriginalValue { get; set; }
        public string OriginalUnit { get; set; } = default!;
        public string PreferredCurrencyUnit { get; set; } = default!;
        public double PreferredCurrencyValueRounded { get; set; }
    }
}
