using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebbShop.ProductData
{
    public class Book:Product
    {
        public string Author;

        public override string ProductInfo()
        {
            return $"The book {Name} is written by {Author} and published by {Brand}. Price: {Price} ID: {Id}";
        }



    }
}
