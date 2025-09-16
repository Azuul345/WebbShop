using System.Threading.Channels;
using WebbShop.ProductData;

namespace WebbShop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //List<Product> inventory = new List<Product>();
            List<Product> inventory = new List<Product>()
            {
                new Book {Name ="potato", Brand= "potato united", Price = 99.99, Author = "Kamo", Id = 1},
                new Clothing {Name = "t-shirt", Brand = "HM", Price = 149.99, Size = "M", Id = 2}
            };

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Tamims Webshop Admin Panel ===");
                Console.WriteLine("[1]: Add product");
                Console.WriteLine("[2]: Print list of products");
                Console.WriteLine("[3]: Print amount of products");
                Console.WriteLine("[4]: Total value");
                Console.WriteLine("[5]: Change Global discount");
                Console.WriteLine("[6]: Exit");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddProduct(inventory);
                        break;
                    case 2:
                        ListProducts(inventory);
                        break;
                    case 3:
                        Console.WriteLine(Product.TotalCount);
                        break;
                    case 4:
                        //double sum = CalculateTotalValue(inventory);
                        Console.WriteLine($"Total value of inventory is: {CalculateTotalValue(inventory)}");
                        break;
                    case 5:
                        ChangeGlobalDiscount();
                        Console.WriteLine("The discount is now added to all products");
                        break;
                    case 6:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }




            }


            Console.ReadKey();
        }

        static void AddProduct(List<Product> inventory)
        {
            Console.WriteLine("[1]: Book");
            Console.WriteLine("[2]: Electronics");
            Console.WriteLine("[3]: Clothing");

        int choice = int.Parse(Console.ReadLine());

        switch(choice)
            {
                case 1:
                    Book b = new Book();
                    FillCommonField(b);
                    Console.Write("Auhter: ");
                    b.Author = Console.ReadLine();
                    inventory.Add(b);
                    break;
                case 2:
                    Electronics e = new Electronics();
                    FillCommonField(e);
                    Console.Write("How many years of warranty?: ");
                    e.WarrentyYears = int.Parse(Console.ReadLine());
                    inventory.Add(e);
                    break;
                case 3:
                    Clothing c = new Clothing();
                    FillCommonField(c);
                    Console.Write("Add Size: ");
                    c.Size = Console.ReadLine();
                    inventory.Add(c);
                    break;
                default:
                    Console.WriteLine("Unable to execute");
                    break;
            }
        

        }


        static void FillCommonField(Product p)
        {
            Console.Write("Name: ");
            p.Name = Console.ReadLine();
            Console.Write("Brand: ");
            p.Brand = Console.ReadLine();
            Console.Write("Price: ");
            p.Price = double.Parse(Console.ReadLine());

        }

        static void ListProducts(List<Product> products)
        {
            foreach(Product p in products)
            {
                Console.WriteLine(p.ProductDetails());
            }
        }

        static double CalculateTotalValue(List<Product> products)
        {
            double sum = 0;
            foreach(Product p in products)
            {
                sum += p.Price;
            }

            return sum;
        }

        static void ChangeGlobalDiscount()
        {
            Console.Write("New Discount in %");
            double precent = double.Parse(Console.ReadLine());
            Product.SetGlobalDiscountPercent(precent);
        }

    }
}
