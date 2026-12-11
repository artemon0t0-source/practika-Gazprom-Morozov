using System;

namespace PpeOrdersIvanovo.Models
{
    internal class OrderSummary
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string ClientFullName { get; set; } = string.Empty;
        public int LineCount { get; set; }
        public decimal Total { get; set; }
    }
}
