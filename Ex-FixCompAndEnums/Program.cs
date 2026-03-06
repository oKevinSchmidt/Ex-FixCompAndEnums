using Ex_FixCompAndEnums.Entities.Enums;
using System;

namespace Ex_FixCompAndEnums.Entities.Enums
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter client data: ");
            Console.Write("Name: ");
            string clientName = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Birth date (DD/MM/YYYY): ");
            DateTime birthDate = DateTime.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine("Enter order data: ");
            Console.Write("Status: ");
            OrderStatus status = Enum.Parse<OrderStatus>(Console.ReadLine());

            Console.Write("How many items to this order?");
            int quant = int.Parse(Console.ReadLine());

            Client client = new Client(clientName, email, birthDate);
            Order order = new Order(DateTime.Now, status, client);

            for (int i = 1; i <= quant; i++)
            {
                Console.WriteLine($"Enter #{i} item data: ");
                Console.Write("Product name: ");
                string nameProd = Console.ReadLine();
                Console.Write("Product Price: ");
                double price = double.Parse(Console.ReadLine());

                Product product = new Product(nameProd, price);

                Console.Write("Quantity: ");
                int prodQuant = int.Parse(Console.ReadLine());
                OrderItem Items = new OrderItem(prodQuant, price, product);

                order.AddItem(Items);


            }
            Console.WriteLine();
            Console.WriteLine("ORDER SUMMARY:");
            Console.WriteLine(order);


        }

    }
}

