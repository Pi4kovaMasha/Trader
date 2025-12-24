using System;
using System.Linq;
using System.Windows.Media;

namespace Trader
{
    public partial class Order
    {
        public decimal TotalCost
        {
            get
            {
                decimal sum = 0;
                foreach (var item in OrderProduct)
                {
                    sum += (decimal)(item.ProductCount ?? 0) * item.Product.ProductCost;
                }
                return sum;
            }
        }

        public string ProductList
        {
            get
            {
                string text = "";
                foreach (var item in OrderProduct)
                {
                    text += item.Product.ProductName + " (" + item.ProductCount + " шт.), ";
                }
                if (text.Length > 2) text = text.Substring(0, text.Length - 2);
                return text;
            }
        }

        public SolidColorBrush StatusColor
        {
            get
            {
                if (OrderStatus == "Новый")
                    return new SolidColorBrush(Colors.LightGreen);
                else
                    return new SolidColorBrush(Colors.White);
            }
        }
    }
}