using HowzzatBook.ViewModel;
using MarkedUp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.System;
using Windows.UI.ApplicationSettings;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Item Detail Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=234232

namespace HowzzatBook
{
    /// <summary>
    /// A page that displays details for a single item within a group while allowing gestures to
    /// flip through other items belonging to the same group.
    /// </summary>
    public sealed partial class BookDescriptionPage : Page
    {
        private SettingsPane appSettings = null;
        private SearchPageModel _searchPageModel;

        public BookDescriptionPage()
        {
            this.InitializeComponent();
            Loaded += BookDescriptionPage_Loaded;
            LayoutUpdated +=BookDescriptionPage_LayoutUpdated;
        }

        void BookDescriptionPage_Loaded(object sender, RoutedEventArgs e)
        {
            appSettings = SettingsPane.GetForCurrentView();
            appSettings.CommandsRequested += appSettings_CommandsRequested;
        }

        void BookDescriptionPage_LayoutUpdated(object sender, object e)
        {
            var newViewState = Windows.UI.ViewManagement.ApplicationView.Value;

            if (newViewState == Windows.UI.ViewManagement.ApplicationViewState.Snapped)
            {
                titlePanel.Visibility = Visibility.Collapsed;
                scrollViewer.Visibility = Visibility.Collapsed;
                snappedGrid.Visibility = Visibility.Visible;
            }
            else
            {
                titlePanel.Visibility = Visibility.Visible;
                scrollViewer.Visibility = Visibility.Visible;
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

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            AnalyticClient.EnterPage(Frame.CurrentSourcePageType.Name);

            _searchPageModel = e.Parameter as SearchPageModel;
            if (_searchPageModel.BookContext != null)
            {
                richTextColumns.DataContext = _searchPageModel.BookContext.SelectedBook;
            }
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            _searchPageModel.BookContext.HasReturnedFromDescriptionPage = true;
            this.Frame.Navigate(typeof(BookReviewsSplitPage), _searchPageModel);
        }

        private void AuthorSearchLinkTapped(object sender, TappedRoutedEventArgs e)
        {
            HyperlinkButton hyperlinkButton = sender as HyperlinkButton;
            if (hyperlinkButton != null)
            {
                _searchPageModel.BookContext.SearchByAuthor = hyperlinkButton.Content.ToString();
                _searchPageModel.BookContext.SearchByTitle = string.Empty;
                _searchPageModel.BookContext.BookReviewAggregate = null;
                _searchPageModel.BookContext.BookReviewObservations = null;
                _searchPageModel.BookContext.BookReviews = null;
                _searchPageModel.BookContext.PerformSearchByAuthorFlag = true;
                _searchPageModel.BookContext.MatchingBooks = null;
                _searchPageModel.BookContext.SelectedBook = null;
                _searchPageModel.BookContext.SearchResultsPageHeader = string.Format("Books by \"{0}\"",
                                 _searchPageModel.BookContext.SearchByAuthor);

                RecentSearchByAuthor recentAuthorSearch = new RecentSearchByAuthor(Search.AuthorSearch,
                        _searchPageModel.BookContext.SearchByAuthor, Search.SearchAuthorsImagePath);

                // no need to await this one
                // the internal calls are awaited
                ModelRepository.InsertNewOrUpdatePositionAsync(recentAuthorSearch);

                this.Frame.Navigate(typeof(SearchResult), _searchPageModel);
            }
        }
    }
}
