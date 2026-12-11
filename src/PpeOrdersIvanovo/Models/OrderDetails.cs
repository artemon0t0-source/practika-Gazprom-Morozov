using System.Collections.Generic;

namespace PpeOrdersIvanovo.Models
{
    internal class OrderDetails
    {
        public OrderSummary Summary { get; }
        public List<SavedOrderItem> Items { get; }

        public OrderDetails(OrderSummary summary, List<SavedOrderItem> items)
        {
            Summary = summary;
            Items = items;
        }
    }
}
