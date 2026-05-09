using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml.Data;

namespace HowzzatBook.Common
{
    public class StringTruncateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            int maxLength;
            if (int.TryParse(parameter.ToString(), out maxLength))
            {
                string stringToBeTruncated = (value == null) ? null : value.ToString();
                if (stringToBeTruncated != null && stringToBeTruncated.Length > maxLength)
                {
                    int spaceNearestToMaxLength = stringToBeTruncated.IndexOf(" ", maxLength);
                    if (spaceNearestToMaxLength < 0)
                    {
                        spaceNearestToMaxLength += maxLength + 1;
                    }

                    return stringToBeTruncated.Substring(0, spaceNearestToMaxLength) + "...";
                }
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
