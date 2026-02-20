namespace ProductAPI.Models
{
    public class Product
    {
        public int Id { get; set; }        // Primary Key
        public string Name { get; set; }   // Product Name
        public decimal Price { get; set; } // Product Price
        public int Quantity { get; set; }  // Stock Quantity
    }
}
