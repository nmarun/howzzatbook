using HowzzatBook.ViewModel;
using MarkedUp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Networking.Connectivity;
using Windows.Storage;
using Windows.Storage.Streams;
using Windows.System;
using Windows.UI.ApplicationSettings;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Grouped Items Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=234231

namespace HowzzatBook
{
    /// <summary>
    /// A page that displays a grouped collection of items.
    /// </summary>
    public sealed partial class Search : HowzzatBook.Common.LayoutAwarePage
    {
        private const string SearchBy = "Search by";
        private const string TitleSearch = "Title search - ";
        private const string RecentSearches = "Your recent searches";
        private const string SearchBooksImagePath = "Assets/Images/SearchBooks.png";
        
        // marking these as public as they are used from the BookReviewSplitPage as well
        public const string AuthorSearch = "Author search - ";
        public const string SearchAuthorsImagePath = "Assets/Images/SearchAuthors.png";

        private Popup clearHistoryPopup;
        private Rect windowBounds;
        private SettingsPane appSettings;
        private SearchPageModel _searchPageModel;

        public static Search Current;

        public Search()
        {
            this.InitializeComponent();

            // This is a static public property that will allow downstream pages to get
            // a handle to the Search instance in order to call methods that are in this class.
            Current = this;

            Loaded += Search_Loaded;
            LayoutUpdated += Search_LayoutUpdated;
            windowBounds = Window.Current.Bounds;
        }

        #region Events
        void Search_Loaded(object sender, RoutedEventArgs e)
        {
            appSettings = SettingsPane.GetForCurrentView();
            appSettings.CommandsRequested += appSettings_CommandsRequested;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (_searchPageModel == null)
            {
                _searchPageModel = AddQuickLinks();
            }

            if (ModelRepository.RecentSearchItems != null && ModelRepository.RecentSearchItems.Any())
            {
                Category recentSearchCategory = GetRecentSearchCategory();
                if (recentSearchCategory != null)
                {
                    recentSearchCategory.MatchingItems = ModelRepository.RecentSearchItems;
                }
                else
                {
                    _searchPageModel.Categories.Add(new Category
                    {
                        CategoryName = RecentSearches,
                        MatchingItems = ModelRepository.RecentSearchItems,
                    });
                }
            }
            DefaultViewModel["Groups"] = _searchPageModel.Categories;
        }

        void Search_LayoutUpdated(object sender, object e)
        {
            var newViewState = Windows.UI.ViewManagement.ApplicationView.Value;

            if (newViewState == Windows.UI.ViewManagement.ApplicationViewState.Snapped)
            {
                titlePanel.Visibility = Visibility.Collapsed;
                searchGridView.Visibility = Visibility.Collapsed;
                snappedGrid.Visibility = Visibility.Visible;
            }
            else
            {
                titlePanel.Visibility = Visibility.Visible;
                searchGridView.Visibility = Visibility.Visible;
                snappedGrid.Visibility = Visibility.Collapsed;
            }
        }

        private void appSettings_CommandsRequested(SettingsPane sender, SettingsPaneCommandsRequestedEventArgs args)
        {
            args.Request.ApplicationCommands.Clear();
            SettingsCommand help = new SettingsCommand("0", "Help", (handler) =>
            {
                ucHelp.Margin = new Thickness(0, 0, 0, 0);
            });
            args.Request.ApplicationCommands.Add(help);
            SettingsCommand aboutUs = new SettingsCommand("1", "About", (handler) =>
            {
                ucAbout.Margin = new Thickness(0, 0, 0, 0);
            });
            args.Request.ApplicationCommands.Add(aboutUs);
            SettingsCommand privacyPolicy = new SettingsCommand("2", "Privacy Policy", (handler) =>
            {
                Launcher.LaunchUriAsync(new Uri("http://services.arunmahendrakar.com/HowzzatBookPrivacy.html"));
            });
            args.Request.ApplicationCommands.Add(privacyPolicy);
        }

        private void ItemSelected(object sender, ItemClickEventArgs e)
        {
            MatchingItem selectedItem = e.ClickedItem as MatchingItem;
            if (selectedItem is QuickLink)
            {
                if (selectedItem.SubTitle == "Title")
                {
                    ShowTitleSearchPopup();
                }
                else if (selectedItem.SubTitle == "Author")
                {
                    ShowAuthorSearchPopup();
                }
                else if (selectedItem.SubTitle == "Amazon")
                {
                    AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Amazon Top Sellers");
                    _searchPageModel.BookContext.PerformSearchTopSellersFlag = true;
                    _searchPageModel.BookContext.SearchByTitle = selectedItem.SubTitle;
                    _searchPageModel.BookContext.SearchResultsPageHeader = "Amazon Top Sellers Books";
                    Frame.Navigate(typeof(SearchResult), _searchPageModel);
                }
            }
            else if (selectedItem is RecentSearchByTitle)
            {
                AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Recent search by title");
                ModelRepository.InsertNewOrUpdatePositionAsync(selectedItem);
                _searchPageModel.BookContext.SearchByTitle = selectedItem.SubTitle;
                _searchPageModel.BookContext.SearchResultsPageHeader = string.Format("Books matching title \"{0}\"",
                                                                       _searchPageModel.BookContext.SearchByTitle);

                _searchPageModel.BookContext.PerformSearchForTitlesFlag = true;
                Frame.Navigate(typeof(SearchResult), _searchPageModel);
            }
            else if (selectedItem is RecentSearchByAuthor)
            {
                AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Recent search by author");
                ModelRepository.InsertNewOrUpdatePositionAsync(selectedItem);
                _searchPageModel.BookContext.SearchByAuthor = selectedItem.SubTitle;
                _searchPageModel.BookContext.SearchResultsPageHeader = string.Format("Books by \"{0}\"",
                                                                       _searchPageModel.BookContext.SearchByAuthor);
                _searchPageModel.BookContext.PerformSearchByAuthorFlag = true;
                Frame.Navigate(typeof(SearchResult), _searchPageModel);
            }
        }

        private void TitleSearchTapped(object sender, TappedRoutedEventArgs e)
        {
            SearchBasedOnTitle();
        }

        private void ShowSearchByTitlePopup(object sender, TappedRoutedEventArgs e)
        {
            ShowTitleSearchPopup();
        }

        private void ShowSearchByAuthorPopup(object sender, TappedRoutedEventArgs e)
        {
            ShowAuthorSearchPopup();
        }

        private void ShowSearchByAuthorAppBarClick(object sender, RoutedEventArgs e)
        {
            ShowAuthorSearchPopup();
        }

        private void ShowSearchByTitleAppBarClick(object sender, RoutedEventArgs e)
        {
            ShowTitleSearchPopup();
        }

        private void ClearHistoryClick(object sender, RoutedEventArgs e)
        {
            ShowClearHistoryPopup();
        }

        private void AuthorSearchTapped(object sender, TappedRoutedEventArgs e)
        {
            SearchBasedOnAuthor();
        }

        private void ClearHistoryTapped(object sender, TappedRoutedEventArgs e)
        {
            ShowClearHistoryPopup();
        }

        private void TitleSearchBoxKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter)
            {
                SearchBasedOnTitle();
            }
        }

        private void AuthorSearchBoxKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter)
            {
                SearchBasedOnAuthor();
            }
        }
        #endregion

        #region Methods
        private void SearchBasedOnTitle()
        {
            if (TitleSearchBox.Text.Length > 0)
            {
                AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Search based on title");
                _searchPageModel.BookContext.SearchByTitle = TitleSearchBox.Text;
                _searchPageModel.BookContext.PerformSearchForTitlesFlag = true;

                // This method also gets called by the search contract
                // in which case the IsOpen was false to begin with,
                // But since setting it to false does not cause any side-effects
                // there is no check for IsOpen being done here.
                TitleSearchPopup.IsOpen = false;

                _searchPageModel.BookContext.SearchResultsPageHeader = string.Format("Books matching title \"{0}\"",
                    _searchPageModel.BookContext.SearchByTitle);
                RecentSearchByTitle recentTitleSearch = new RecentSearchByTitle(TitleSearch,
                    _searchPageModel.BookContext.SearchByTitle, SearchBooksImagePath);
                // no need to await this one
                // this can run asynchronously
                ModelRepository.InsertNewOrUpdatePositionAsync(recentTitleSearch);
                this.Frame.Navigate(typeof(SearchResult), _searchPageModel);
            }
        }

        internal void ProcessQueryText(string queryText)
        {
            AnalyticClient.SearchRequested(Frame.CurrentSourcePageType.Name, "Search contract called");
            // just set the textbox with the value
            // so we can reuse the SeaerchBasedOnTitle method
            TitleSearchBox.Text = queryText;
            SearchBasedOnTitle();
        }

        private Category GetRecentSearchCategory()
        {
            return _searchPageModel.Categories.ToList().Find(category => category.CategoryName == RecentSearches);
        }

        private SearchPageModel AddQuickLinks()
        {
            SearchPageModel searchPageModel = new SearchPageModel();
            Category quickLinkCategory = new Category
            {
                CategoryName = "Quick Links",
            };

            QuickLink quickLink = new QuickLink(SearchBy, "Title", SearchBooksImagePath);
            quickLinkCategory.MatchingItems.Add(quickLink);

            quickLink = new QuickLink(SearchBy, "Author", SearchAuthorsImagePath);
            quickLinkCategory.MatchingItems.Add(quickLink);

            if (HasInternetConnectivity())
            {
                quickLinkCategory.MatchingItems.Add(new AdvertItem());
            }

            quickLink = new QuickLink("Best seller titles on", "Amazon", "Assets/Images/TopSellers.png");
            quickLinkCategory.MatchingItems.Add(quickLink);

            searchPageModel.Categories.Add(quickLinkCategory);

            return searchPageModel;
        }

        private bool HasInternetConnectivity()
        {
            try
            {
                ConnectionProfile internetConnectionProfile = NetworkInformation.GetInternetConnectionProfile();
                if (internetConnectionProfile == null)
                {
                    return false;
                }

                switch (internetConnectionProfile.GetNetworkConnectivityLevel())
                {
                    case NetworkConnectivityLevel.InternetAccess:
                        return true;
                    default:
                        return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // you can add a Popup element on the XAML as done for Title and Author
        // the below code is retained just as a reference for using dynamic popups
        // there is an issue with using the below code
        // if there is an input control in the popup and when the element gets a touch focus,
        // the virtual keyboard appears on top and hides the popup
        // that was the reason the other two popups were modified to static popups declared in code
        // once you find out the event that fires when the virtual keyboard shows up
        // you need to reset the VerticalOffset property to make sure it does not get hidden
        private void ShowClearHistoryPopup()
        {
            // if we already have one showing, don't create another one
            if (clearHistoryPopup == null)
            {
                // create the Popup in code
                clearHistoryPopup = new Popup
                {
                    IsLightDismissEnabled = true,
                };
                // we are creating this in code and need to handle multiple instances
                // so we are attaching to the Popup.Closed event to remove our reference
                clearHistoryPopup.Closed += (senderPopup, argsPopup) =>
                {
                    clearHistoryPopup = null;
                };

                PopupClearHistoryConfirmation popupChild = new PopupClearHistoryConfirmation(_searchPageModel);
  
                clearHistoryPopup.HorizontalOffset = (windowBounds.Width - popupChild.Width)/2;

                clearHistoryPopup.VerticalOffset = windowBounds.Bottom - 280;

                // set the content to our UserControl
                clearHistoryPopup.Child = popupChild;

                // open the Popup
                clearHistoryPopup.IsOpen = true;
            }
        }

        private void ShowTitleSearchPopup()
        {
            if (!TitleSearchPopup.IsOpen)
            {
                TitleSearchBox.Focus(FocusState.Programmatic);
                TitleSearchPopup.IsOpen = true;
                TitleSearchPopup.VerticalOffset = windowBounds.Height - 300;
            }
        }

        private void ShowAuthorSearchPopup()
        {
            if (!AuthorSearchPopup.IsOpen)
            {
                AuthorSearchPopup.IsOpen = true;
                AuthorSearchPopup.VerticalOffset = windowBounds.Height - 300;
            }
        }

        private void SearchBasedOnAuthor()
        {
            if (AuthorSearchBox.Text.Length > 0)
            {
                AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Search based on author");
                _searchPageModel.BookContext.SearchByAuthor = AuthorSearchBox.Text;
                _searchPageModel.BookContext.PerformSearchByAuthorFlag = true;
                _searchPageModel.BookContext.SearchResultsPageHeader = string.Format("Books by \"{0}\"",
                    _searchPageModel.BookContext.SearchByAuthor);
                RecentSearchByAuthor recentAuthorSearch = new RecentSearchByAuthor(AuthorSearch,
                    _searchPageModel.BookContext.SearchByAuthor, SearchAuthorsImagePath);

                // no need to await this one
                // the internal calls are awaited
                ModelRepository.InsertNewOrUpdatePositionAsync(recentAuthorSearch);

                Frame.Navigate(typeof(SearchResult), _searchPageModel);
            }
        }

        // this method was used only to add recent search
        // items during testing and debugging
        // leaving it in here in case I need it in future
        //private async Task SaveRecentSearch()
        //{
        //    List<MatchingItem> matchingItems = new List<MatchingItem>();
        //    RecentSearchByTitle recentTitleSearch = new RecentSearchByTitle(TitleSearch, "cosmos", SearchBooksImagePath);
        //    matchingItems.Add(recentTitleSearch);

        //    RecentSearchByAuthor recentAuthorSearch = new RecentSearchByAuthor(TitleSearch, "Richard Dawkins", SearchAuthorsImagePath);
        //    matchingItems.Add(recentAuthorSearch);

        //    recentAuthorSearch = new RecentSearchByAuthor(TitleSearch, "Chetan Bhagat", SearchAuthorsImagePath);
        //    matchingItems.Add(recentAuthorSearch);

        //    recentTitleSearch = new RecentSearchByTitle(TitleSearch, "asp.net", SearchBooksImagePath);
        //    matchingItems.Add(recentTitleSearch);

        //    recentTitleSearch = new RecentSearchByTitle(TitleSearch, "Economics", SearchBooksImagePath);
        //    matchingItems.Add(recentTitleSearch);

        //    await ModelRepository.SaveRecentSearchesAsync(matchingItems);
        //}
        #endregion
    }
}
