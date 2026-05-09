using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Streams;


namespace HowzzatBook.ViewModel
{
    public class SearchPageModel : INotifyPropertyChanged
    {
        private ObservableCollection<Category> _categories;

        public SearchPageModel()
        {
            BookContext = new BookContext();
            _categories = new ObservableCollection<Category>();
            _categories.CollectionChanged += Categories_CollectionChanged;
        }

        void Categories_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (var item in e.OldItems)
                {
                    (item as INotifyPropertyChanged).PropertyChanged -= new PropertyChangedEventHandler(item_PropertyChanged);
                }
            }

            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (var item in e.NewItems)
                {
                    (item as INotifyPropertyChanged).PropertyChanged += new PropertyChangedEventHandler(item_PropertyChanged);
                }
            }
        }

        void item_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {

        }

        public ObservableCollection<Category> Categories
        {
            get
            {
                return _categories;
            }

            set
            {
                if (value != _categories)
                {
                    _categories = value;
                    OnPropertyChanged("Categories");
                }
                
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        // there is no need for these properties to raise 
        // the OnPropertyChanged event when their values change
        public BookContext BookContext { get; set; }
    }

    [DataContract]
    [KnownType(typeof(RecentSearchByTitle))]
    [KnownType(typeof(RecentSearchByAuthor))]
    public class MatchingItem : INotifyPropertyChanged
    {
        private string _title;
        private string _subTitle;
        private string _imagePath;

        [DataMember]
        public string Title
        {
            get { return _title; }
            set 
            {
                if (value != _title)
                {
                    _title = value;
                    OnPropertyChanged("Title");
                }
            }
        }

        [DataMember]
        public string SubTitle
        {
            get
            {
                return _subTitle;
            }
            set
            {
                if (value != _subTitle)
                {
                    _subTitle= value;
                    OnPropertyChanged("SubTitle");
                }
            }
        }
        
        [DataMember]
        public string ImagePath 
        {
            get
            {
                return _imagePath;
            }
            set
            {
                if (value != _imagePath)
                {
                    _imagePath = value;
                    OnPropertyChanged("ImagePath");
                }
            }
        }

        public MatchingItem() { }

        public MatchingItem(string title, string subTitle, string imagePath)
        {
            Title = title;
            SubTitle = subTitle;
            ImagePath = imagePath;
        }
        //TODO: change the base class of Book to MatchingItem

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    public class AdvertItem : MatchingItem { }

    public class QuickLink : MatchingItem
    {
        public QuickLink(string title, string subtitle, string imagePath) : base(title, subtitle, imagePath)
        { }
    }

    [DataContract]
    public class RecentSearchByTitle : MatchingItem
    {
        public RecentSearchByTitle (string title, string subtitle, string imagePath) : base(title, subtitle, imagePath)
        { }
    }

    [DataContract]
    public class RecentSearchByAuthor : MatchingItem
    {
        public RecentSearchByAuthor(string title, string subtitle, string imagePath)
            : base(title, subtitle, imagePath)
        { }
    }

    [DataContract]
    public class Category : INotifyPropertyChanged
    {
        public Category()
        {
            _matchingItems = new ObservableCollection<MatchingItem>();
            _matchingItems.CollectionChanged += MatchingItems_CollectionChanged;
        }

        void MatchingItems_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (var item in e.OldItems)
                {
                    (item as INotifyPropertyChanged).PropertyChanged -= new PropertyChangedEventHandler(item_PropertyChanged);
                }
            }

            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (var item in e.NewItems)
                {
                    (item as INotifyPropertyChanged).PropertyChanged += new PropertyChangedEventHandler(item_PropertyChanged);
                }
            }
        }

        void item_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {

        }

        private string _categoryName;
        private ObservableCollection<MatchingItem> _matchingItems;

        [DataMember]
        public string CategoryName {
            get
            {
                return _categoryName;
            }
            set
            {
                if (value != _categoryName)
                {
                    _categoryName = value;
                    OnPropertyChanged("CategoryName");
                }
            }
        }
        
        [DataMember]
        public ObservableCollection<MatchingItem> MatchingItems {
            get
            {
                return _matchingItems;
            }
            set
            {
                if (value != _matchingItems)
                {
                    _matchingItems = value;
                    OnPropertyChanged("MatchingItems");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
