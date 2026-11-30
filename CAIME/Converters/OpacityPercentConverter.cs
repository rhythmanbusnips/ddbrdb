// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using System;
using System.Globalization;
using System.Windows.Data;

namespace CAIME.Converters
{
    public class OpacityPercentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return OpacityPercent.FromOpacity((byte)value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return OpacityPercent.ToOpacity(System.Convert.ToDouble(value, culture));
        }
    }
}
