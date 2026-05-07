using ProductCRUDApp.Data;

namespace ProductCRUDApp.Models
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDBContext context = new ApplicationDBContext();
            //Create
            var products = new List<Product>
            {
                new Product{Name="Laptop",Price=50000},
                new Product{Name="Mobile",Price=20000},
                new Product{Name="Tablet",Price=30000},
                new Product{Name="Keyboard",Price=1500},
                new Product{Name="Mouse",Price=800},
                new Product{Name="Monitor",Price=12000},
                new Product{Name="Printer",Price=7000},
                new Product{Name="Camera",Price=25000},
                new Product{Name="Speaker",Price=3500},
                new Product{Name="Headphones",Price=4000},
                new Product{Name="Smart Watch",Price=10000},
                new Product{Name="Microphone",Price=2800},
                new Product{Name="Router",Price=2200},
                new Product{Name="SSD",Price=6000},
                new Product{Name="Hard Disk",Price=4500},
                new Product{Name="USB Flash",Price=700},
                new Product{Name="Power Bank",Price=1800},
                new Product{Name="Projector",Price=32000},
                new Product{Name="Gaming Chair",Price=14000},
                new Product{Name="Graphics Card",Price=55000}
            };
            context.Products.AddRange(products);
            //context.SaveChanges();

            //Update
            var Updateproduct= context.Products.Find(6);
            if (Updateproduct != null)
            {
                Updateproduct.Name = "Gaming Laptop";
                Updateproduct.Price = 75000;

                ///context.SaveChanges();
            }

            //delete
            var productRemove = context.Products.Find(10);
            if (productRemove != null)
            {
                context.Products.Remove(productRemove);
                //context.SaveChanges();
            }
            //read -->LINQ
            var AllProducts = context.Products.ToList();
            foreach(var product in AllProducts)
            {
                Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Price: {product.Price}");
               
            }

            //select product with id 6
            var productSix = context.Products.Find(6);
            Console.WriteLine($"Id: {productSix.Id}, Name: {productSix.Name}");

            //select product with price greater than 50000
            var expensiveProducts = context.Products.Where(p => p.Price > 50000).ToList();
            foreach (var product in expensiveProducts)
            {
                Console.WriteLine($" Name: {product.Name}, Price: {product.Price}");

            }

            //select product with name containing "Laptop"
            var LaptopProduct = context.Products.Where(c=>c.Name.Contains("laptop")).ToList();
            foreach (var product in LaptopProduct)
            {
                Console.WriteLine($"Id: {product.Id}, Name: {product.Name}");

            }

            //select product contaian "t" and price leess than 10000
            var tProduct = context.Products.Where(c => c.Name.Contains("t") && c.Price<10000).ToList();
            foreach (var product in tProduct)
            {
                Console.WriteLine($" Name: {product.Name}, Price: {product.Price}");

            }
            //Order by price
            var orderProduct = context.Products.OrderBy(p => p.Price).ToList();
            foreach (var product in orderProduct)
            {
                Console.WriteLine($" Name: {product.Name}, Price: {product.Price}");
            }

            //select Id & name

            var selectProduct = context.Products.Select(p => new
            {
                id = p.Id,
                name=p.Name,
            });
            foreach(var product in selectProduct)
                {
                    Console.WriteLine($"Id: {product.id}, Name: {product.name}");
                }

            //select first product
            var FirstProduct = context.Products.First();
            Console.WriteLine($"Id: {FirstProduct.Id}, Name: {FirstProduct.Name}, Price: {FirstProduct.Price}");


        }
    }
}
