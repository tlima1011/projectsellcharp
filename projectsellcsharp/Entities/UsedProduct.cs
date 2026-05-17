using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace projectsellcsharp.Entities
{
    internal class UsedProduct : Product
    {
        public DateTime ManufactureDate { get; set; }

        public UsedProduct()
        {

        }

        public UsedProduct(string name, double price, DateTime manufactureDate) : base(name, price)
        {
            ManufactureDate = manufactureDate;
        }

        public override string PriceTag()
        {
            StringBuilder sb = new StringBuilder();
            //Iphone(used) $ 400.00(Manufacture date: 15 / 03 / 2017)
            sb.Append(Name +"(used)" + " $ " + Price.ToString("F2",CultureInfo.InvariantCulture) + " (Manufacture date: " + ManufactureDate.ToString("dd/MM/yyyy") + ")");
            return sb.ToString();
        }
    }
}
