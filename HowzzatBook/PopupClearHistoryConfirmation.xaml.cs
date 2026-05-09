using HowzzatBook.ViewModel;
using MarkedUp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The User Control item template is documented at http://go.microsoft.com/fwlink/?LinkId=234236

namespace HowzzatBook
{
    public sealed partial class PopupClearHistoryConfirmation : UserControl
    {
        private SearchPageModel _searchPageModel;

        public PopupClearHistoryConfirmation()
        {
            this.InitializeComponent();
        }

        public PopupClearHistoryConfirmation(SearchPageModel searchPageModel)
        {
            this.InitializeComponent();
            _searchPageModel = searchPageModel;
        }

        private void NoButton(object sender, RoutedEventArgs e)
        {
            ClosePopup();
        }

        private async void YesButton(object sender, RoutedEventArgs e)
        {
            AnalyticClient.InputFormSubmitted("PopupClearHistoryConfirmation", "History cleared");
            Category recentSearchCategory = _searchPageModel.Categories.ToList().Find(category => category.CategoryName == "Your recent searches");
            if (recentSearchCategory != null)
            {
                recentSearchCategory.MatchingItems.Clear();
                _searchPageModel.Categories.Remove(recentSearchCategory);
                await ModelRepository.SaveRecentSearchesAsync(recentSearchCategory.MatchingItems);
            }
            ClosePopup();
        }

        private void ClosePopup()
        {
            Popup p = this.Parent as Popup;
            p.IsOpen = false;
        }
    }
}
