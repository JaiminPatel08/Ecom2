using System;

namespace UrbanStore.Models
{
    public class AdminUserOrderViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public string ShippingAddress { get; set; }
        public string ShippingCity { get; set; }
    }
}
