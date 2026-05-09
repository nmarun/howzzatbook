using HowzzatBook.Contracts.BookReviewServiceReference;
using HowzzatBook.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Streams;

namespace HowzzatBook
{
    public class ModelRepository
    {
        private const string RecentSearchFileName = "RecentSearches.xml";
        private const string RecentSearchNewFileName = "RecentSearches.Creating.xml";
        private const string AmazonTopSellersFileName = "AmazonTopSellers.xml";
        private const string AmazonTopSellersNewFileName = "AmazonTopSellers.Creating.xml";
        public static ObservableCollection<MatchingItem> RecentSearchItems = new ObservableCollection<MatchingItem>();
        public static AmazonTopSellersCache AmazonTopSellersCache = new AmazonTopSellersCache
            {
                TopSellers = new List<ViewModel.BaseBookModel>(),
            };
        private static Task _saveTask;
        private static Task _saveAmazonTopSellersTask;

        public ModelRepository()
        { }

        // using the thread pool to perform the save operation
        // to avoid running this on the UI thread
        private static Task SaveRecentSearches(IEnumerable<MatchingItem> recentSearchItems)
        {
            return Task.Factory.StartNew(() => SaveRecentSearchesAsync(recentSearchItems).Wait());
        }

        async static public Task SaveRecentSearchesAsync(IEnumerable<MatchingItem> recentSearchItems)
        {
            try
            {
                StorageFile file = await ApplicationData.Current.LocalFolder.CreateFileAsync(RecentSearchNewFileName, CreationCollisionOption.ReplaceExisting);
                using (IRandomAccessStream raStream = await file.OpenAsync(FileAccessMode.ReadWrite))
                {
                    using (IOutputStream outStream = raStream.GetOutputStreamAt(0))
                    {
                        DataContractSerializer serializer = new DataContractSerializer(typeof(IEnumerable<MatchingItem>));
                        serializer.WriteObject(outStream.AsStreamForWrite(), recentSearchItems);
                        await outStream.FlushAsync();
                    }
                }

                await file.RenameAsync(RecentSearchFileName, NameCollisionOption.ReplaceExisting);
                file = null;
            }
            catch (Exception)
            { }
        }

        public static Task InsertNewOrUpdatePositionAsync(MatchingItem recentSearchItem)
        {
            MatchingItem matchingItem = RecentSearchItems.FirstOrDefault(item => item.SubTitle.ToLower() == recentSearchItem.SubTitle.ToLower());

            if (matchingItem != null)
            {
                RecentSearchItems.Remove(matchingItem);
            }

            RecentSearchItems.Insert(0, recentSearchItem);

            // save only the top 10 searches
            var copy = RecentSearchItems.Take(10);
            // add the save to a task queue
            return AddItemToSaveQueueAsync(()=>SaveRecentSearches(copy));
        }

        private static Task AddItemToSaveQueueAsync(Func<Task> workItemAsync)
        {
            // check if the previous task is complete
            if (_saveTask == null || _saveTask.IsCompleted)
            {
                // if yes, then start the save immediately
                _saveTask = workItemAsync();
            }
            else
            {
                // if not, wait for the current task the complete
                // before starting the next one
                _saveTask = Chain(_saveTask, workItemAsync);
            }
            return _saveTask;
        }

        private static async Task Chain(Task current, Func<Task> workItemAsync)
        {
            // make sure the save operations don't overlap
            await current;
            await workItemAsync();
        }

        public static async Task CompleteAllOutstandingSaveWorkAsync()
        {
            if (_saveTask != null && !_saveTask.IsCompleted)
            {
                await _saveTask;
            }
            if (_saveAmazonTopSellersTask != null && !_saveAmazonTopSellersTask.IsCompleted)
            {
                await _saveAmazonTopSellersTask;
            }
        }

        public static async Task LoadRecentSearchCategoryModelAsync()
        {
            var ioTask = Task.Factory.StartNew(() => LoadModelAsyncIoAsync().Result);
            IEnumerable<MatchingItem> storedRecentSearchItems = await ioTask;

            foreach (MatchingItem item in storedRecentSearchItems)
            {
                RecentSearchItems.Add(item);
            }
        }

        private static async Task<IEnumerable<MatchingItem>> LoadModelAsyncIoAsync()
        {
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;

            StorageFile file;
            try
            {
                file = await localFolder.GetFileAsync(RecentSearchFileName);
            }
            catch (FileNotFoundException)
            {
                return Enumerable.Empty<MatchingItem>();
            }

            IInputStream inStream = await file.OpenReadAsync();
            DataContractSerializer serializer = new DataContractSerializer(typeof(MatchingItem[]));
            using (Stream clrStream = inStream.AsStreamForRead())
            {
                return (MatchingItem[]) serializer.ReadObject(clrStream);
            }
        }

        // caching amazon top sellers
        private static async System.Threading.Tasks.Task<List<ViewModel.BaseBookModel>> PerformAmazonTopSellersSearch()
        {
            try
            {
                BookReviewServiceClient serviceClient = new BookReviewServiceClient();
                AmazonTopSellersResponse amazonTopSellersResponse = await serviceClient.GetAmazonTopSellerBooksAsync();

                return GetBooksFromAmazonTopSellers(amazonTopSellersResponse);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static List<ViewModel.BaseBookModel> GetBooksFromAmazonTopSellers(AmazonTopSellersResponse amazonTopSellersResponse)
        {
            List<ViewModel.BaseBookModel> books = (from topSellerBook in amazonTopSellersResponse.TopSellersBooks
                                          select new ViewModel.Book
                                          {
                                              Authors = topSellerBook.Authors.ToList(),
                                              CustomerReviewsUrl = topSellerBook.CustomerReviewUrl,
                                              Description = topSellerBook.Description,
                                              DirectLinkToWebsite = topSellerBook.DirectLinkOnWebsite,
                                              ImageUrl = topSellerBook.ImageUrl,
                                              Isbn = topSellerBook.Isbn,
                                              NumberOfPages = topSellerBook.NumberOfPages,
                                              PublicationDate = topSellerBook.PublicationDate,
                                              Publisher = topSellerBook.Publisher,
                                              Title = topSellerBook.Title,
                                          }).ToList<BaseBookModel>();

            return books;
        }

        public async static Task CacheAmazonTopSellers()
        {
            List<ViewModel.BaseBookModel> amazonTopSellers = await PerformAmazonTopSellersSearch();

            AmazonTopSellersCache.TopSellers = amazonTopSellers;
            AmazonTopSellersCache.LastUpdatedOn = DateTime.Today;

            await AddAmazonTopSellersToSaveQueueAsync(() => SaveAmazonTopSellers(AmazonTopSellersCache));
        }

        private static Task AddAmazonTopSellersToSaveQueueAsync(Func<Task> workItemAsync)
        {
            // check if the previous task is complete
            if (_saveAmazonTopSellersTask == null || _saveAmazonTopSellersTask.IsCompleted)
            {
                // if yes, then start the save immediately
                _saveAmazonTopSellersTask = workItemAsync();
            }
            else
            {
                // if not, wait for the current task the complete
                // before starting the next one
                _saveAmazonTopSellersTask = ChainTopSellers(_saveAmazonTopSellersTask, workItemAsync);
            }
            return _saveAmazonTopSellersTask;
        }

        private static async Task ChainTopSellers(Task current, Func<Task> workItemAsync)
        {
            // make sure the save operations don't overlap
            await current;
            await workItemAsync();
        }

        // using the thread pool to perform the save operation
        // to avoid running this on the UI thread
        private static Task SaveAmazonTopSellers(AmazonTopSellersCache amazonTopSellersCache)
        {
            return Task.Factory.StartNew(() => SaveAmazonTopSellersAsync(amazonTopSellersCache).Wait());
        }

        async static private Task SaveAmazonTopSellersAsync(AmazonTopSellersCache amazonTopSellersCache)
        {
            try
            {
                StorageFile file = await ApplicationData.Current.LocalFolder.CreateFileAsync(AmazonTopSellersNewFileName, CreationCollisionOption.ReplaceExisting);
                using (IRandomAccessStream raStream = await file.OpenAsync(FileAccessMode.ReadWrite))
                {
                    using (IOutputStream outStream = raStream.GetOutputStreamAt(0))
                    {
                        DataContractSerializer serializer = new DataContractSerializer(typeof(AmazonTopSellersCache));
                        serializer.WriteObject(outStream.AsStreamForWrite(), amazonTopSellersCache);
                        await outStream.FlushAsync();
                    }
                }

                await file.RenameAsync(AmazonTopSellersFileName, NameCollisionOption.ReplaceExisting);
                file = null;
            }
            catch (Exception)
            { }
        }

        public static async Task LoadAmazonTopSellersAsync()
        {
            var ioTask = Task.Factory.StartNew(() => LoadAmazonTopSellersIoAsync().Result);
            AmazonTopSellersCache = await ioTask;
        }

        private static async Task<AmazonTopSellersCache> LoadAmazonTopSellersIoAsync()
        {
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;

            StorageFile file;
            try
            {
                file = await localFolder.GetFileAsync(AmazonTopSellersFileName);
            }
            catch (FileNotFoundException)
            {
                return new AmazonTopSellersCache
                    {
                        LastUpdatedOn = DateTime.MinValue,
                    };
            }

            IInputStream inStream = await file.OpenReadAsync();
            DataContractSerializer serializer = new DataContractSerializer(typeof(AmazonTopSellersCache));
            using (Stream clrStream = inStream.AsStreamForRead())
            {
                return (AmazonTopSellersCache)serializer.ReadObject(clrStream);
            }
        }
    }
}
