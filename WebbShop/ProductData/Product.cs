//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace WebbShop.ProductData
{
    public class Product
    {   //class varible
        public static double GlobalDiscount = 0.0;
        public static int NextID = 1;
        public static int TotalCount = 0;

        //object varibles
        public int Id;
        public string Name;
        public string Brand;
        public double Price;

        //constructor
        public Product()
        {
            Id = NextID;
            NextID ++;
            TotalCount++;
        }

        public virtual string ProductInfo()
        {
            return $"{Id} {Name} {Brand} {Price}";
        }

        public string ProductDetails()
        {
            return $"{Id} {Name} {Price}";
        }

        public static void SetGlobalDiscountPercent(double percent)
        {
            GlobalDiscount = percent / 100;
        }

        public virtual double FinalPrice()
        {
            double discountFactor = 1 - GlobalDiscount;
            return Price * discountFactor;
        }

    }
    //slkjsdi

}
