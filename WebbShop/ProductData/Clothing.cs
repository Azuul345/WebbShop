using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebbShop.ProductData
{
    public class Clothing : Product
    {
        public string Size;


        public override string ProductInfo()
        {
            return $"{Name} made by {Brand}, Size: {Size}, Price: {Price}";
        }
    }

   
}
