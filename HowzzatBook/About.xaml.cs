using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Networking.Connectivity;
using Windows.UI.ApplicationSettings;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Documents;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=234238

namespace HowzzatBook
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class About : Page
    {
        public About()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Invoked when this page is about to be displayed in a Frame.
        /// </summary>
        /// <param name="e">Event data that describes how this page was reached.  The Parameter
        /// property is typically used to configure the page.</param>
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
        }

        async private void LinkClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (HasInternetConnectivity())
                {
                    string url = ((HyperlinkButton)sender).Tag.ToString();
                    var options = new Windows.System.LauncherOptions();
                    if (url.Contains("www.arunmahendrakar.com"))
                    {
                        options.ContentType = "application/x-silverlight-2";
                        options.FallbackUri = new Uri(string.Format("{0}/installSilverlight.html", url));
                    }

                    await Windows.System.Launcher.LaunchUriAsync(new Uri(url), options);
                }
                else
                {
                    ShowInternetProblemError();
                }
            }
            catch (Exception)
            {
                ShowInternetProblemError();
            }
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
                    case NetworkConnectivityLevel.None:
                    case NetworkConnectivityLevel.LocalAccess:
                    case NetworkConnectivityLevel.ConstrainedInternetAccess:
                        return false;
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

        private async void ShowInternetProblemError()
        {
            MessageDialog popup = new MessageDialog("There seems to be an issue with your internet connection. Please verify and then try again.", "Internet connectivity issue");
            popup.Commands.Add(new UICommand("Ok"));
            await popup.ShowAsync();
        }

        private void backClick(object sender, RoutedEventArgs e)
        {
            Thickness thickness = new Thickness(0, 0, -500, 0);
            this.Margin = thickness;
            SettingsPane.Show();
        }
    }
}
