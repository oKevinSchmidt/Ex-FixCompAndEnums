using System.Globalization;
using Ex_FixCompAndEnums.Entities.Enums;

namespace Ex_FixCompAndEnums.Entities.Enums
{
    public class OrderItem
    {
        public int quantity { get; set; }
        public double price { get; set; }
        public Product Product { get; set; }

        public OrderItem() { }
        public OrderItem(int quantity, double price, Product product)
        {
            this.quantity = quantity;
            this.price = price;
            Product = product;
        }

        public double subTotal()
        {
            return price * quantity;
        }
        public override string ToString()
        {
            return Product.name
                + ", $"
                + price.ToString("F2", CultureInfo.InvariantCulture)
                + ", Quantity: "
                + quantity
                + ", Subtotal: $"
                + subTotal().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
