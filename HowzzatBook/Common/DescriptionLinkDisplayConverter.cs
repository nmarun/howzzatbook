using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;

namespace HowzzatBook.Common
{

    public class DescriptionLinkDisplayConverter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            int maxLength;
            if (int.TryParse(parameter.ToString(), out maxLength))
            {
                string stringToBeTruncated = (value == null) ? null : value.ToString();
                return (stringToBeTruncated.Length > maxLength) ? Visibility.Visible : Visibility.Collapsed;
            }

            return Visibility.Collapsed;

        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
