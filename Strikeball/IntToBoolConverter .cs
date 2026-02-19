using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Strikeball
{
    public class IntToBoolConverter: IValueConverter
    
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int intValue)
                return intValue == 1;

            if (value is bool boolValue)
                return boolValue;

            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool checkedValue)
                return checkedValue ? 1 : 0;

            return 0;
        }
    }
}
