using HowzzatBook.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace HowzzatBook.Common
{
    public class CustomTemplateSelector : DataTemplateSelector
    {
        public DataTemplate AdvertTemplate { get; set; }
        public DataTemplate NormalTemplate { get; set; }

        protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
        {
            if (item is AdvertItem || item is AdvertModel)
            {
                return AdvertTemplate;
            }

            return NormalTemplate;
        }
    }
}
