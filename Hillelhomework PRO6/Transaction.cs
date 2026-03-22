using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Hillelhomework_PRO6
{
    [TransactionInfo("Transfer", "1.0")]
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }

        [JsonPropertyName("sender_full_name")]
        public string SenderName { get; set; }

        [JsonIgnore]
        public string SecretAuthCode { get; set; }
    }
}
