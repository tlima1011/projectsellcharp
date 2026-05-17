using projectsellcsharp.Entities;
using System;
using System.Globalization;
using System.Xml.Linq;
namespace projectsellcharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> list = new List<Product>(); 

            Console.WriteLine("Enter the number of products: "); 
            int n = int.Parse(Console.ReadLine()); 

            for(int i = 1; i <= n; i++)
            {
                Console.WriteLine($"Product #{i} data:");
                Console.Write("Common, used or imported(c / u / i)? ");
                char opcao = char.Parse(Console.ReadLine());
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Price $");
                double price = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture); 
                if(opcao == 'i' || opcao == 'I')
                {
                    Console.Write("Customs fee: ");
                    double customsFee = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    list.Add(new ImportedProduct(name, price, customsFee));
                }
                else if(opcao == 'u' || opcao == 'U')
                {
                    Console.Write("Manufacture date(DD/ MM / YYYY): ");
                    //15 / 03 / 2017
                    DateTime manufacture = DateTime.Parse(Console.ReadLine());
                    list.Add(new UsedProduct(name, price, manufacture));
                }
                else if (opcao == 'c' || opcao == 'C')
                {
                    list.Add(new Product(name, price)); 
                }
            }
            Console.WriteLine("\nPRICE TAGS:"); 
            foreach (Product p in list)
            {
                Console.WriteLine(p.PriceTag());
            }
        }
    }
}
