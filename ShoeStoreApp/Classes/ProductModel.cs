namespace ShoeStoreApp.Classes
{
    public class ProductModel
    {
        public string Article { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ManufacturerName { get; set; }
        public string SupplierName { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string UnitName { get; set; }
        public int StockQuantity { get; set; }
        public string Photo { get; set; }

        // Логика для XAML (цвета и цены)
        public decimal FinalPrice => Price - (Price * Discount / 100);
        public bool HasDiscount => Discount > 0;
        public bool IsHighDiscount => Discount > 15;
        public bool IsOutOfStock => StockQuantity == 0;
    }
}