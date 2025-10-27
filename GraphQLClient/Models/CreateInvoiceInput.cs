using GraphQLClient.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLClient.Models
{
    public class CreateInvoiceInput
    {
        public string NodeId { get; set; } = default!;
        public long AmountMsats { get; set; }
        public string? Memo { get; set; }
        public InvoiceType? InvoiceType { get; set; }
        public int? ExpirySecs { get; set; }
        public string? PaymentHash { get; set; }
        public string? PreimageNonce { get; set; }
    }

    public class CreateInvoiceOutput
    {
        public Invoice? Invoice { get; set; }
    }
}
