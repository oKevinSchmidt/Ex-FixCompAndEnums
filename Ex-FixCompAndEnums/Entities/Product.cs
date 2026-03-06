using Ex_FixCompAndEnums.Entities.Enums;

namespace Ex_FixCompAndEnums.Entities.Enums
{
    public class Product
    {
        public string name { get; set; }
        public double price { get; set; }

        public Product(string name, double price)
        {
            name = name;
            price = price;

        }
        public Product()
        {

        }
    }
}
