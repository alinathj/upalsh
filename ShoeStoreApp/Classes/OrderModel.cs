using System;

namespace ShoeStoreApp.Classes
{
    public class OrderModel
    {
        public int OrderID { get; set; }
        public string OrderArticle => OrderID.ToString(); 
        public string ProductArticle { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string StatusName { get; set; }
        public string PickupAddress { get; set; }
        public string ClientName { get; set; }
    }
}