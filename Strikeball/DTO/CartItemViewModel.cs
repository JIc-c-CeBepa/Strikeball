using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Strikeball.DTO
{
    public class CartItemViewModel
    {
        public string Name { get; set; }
        public BitmapImage Image { get; set; }
        public int Amount { get; set; }
        public decimal Price { get; set; }

        public int GoodId { get; set; }
        public string Category { get; set; }
    }
}
