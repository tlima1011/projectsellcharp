using System.Globalization;
using System.Text;

namespace projectsellcsharp.Entities
{
    internal class Product
    {
        protected string Name { get; set; }
        protected double Price { get; set; }

        public Product()
        {

        }
        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public virtual string PriceTag()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Name + "$ " + Price.ToString("F2",CultureInfo.InvariantCulture));
            return sb.ToString();
        }
    }
}
