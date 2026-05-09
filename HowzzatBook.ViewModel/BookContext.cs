using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HowzzatBook.ViewModel
{
    public class BookContext
    {
        private bool _performSearchForTitlesFlag;
        private bool _performSearchByAuthorFlag;
        private bool _performSearchTopSellersFlag;

        public bool PerformSearchForTitlesFlag 
        {
            get { return _performSearchForTitlesFlag; }
            set
            {
                _performSearchForTitlesFlag = value;
                if (value)
                {
                    _performSearchByAuthorFlag = !value;
                    _performSearchTopSellersFlag = !value;
                }
            }
        }
        
        public bool PerformSearchByAuthorFlag
        {
            get { return _performSearchByAuthorFlag; }
            set
            {
                _performSearchByAuthorFlag = value;
                if (value)
                {
                    _performSearchForTitlesFlag = !value;
                    _performSearchTopSellersFlag = !value;
                }
            }
        }
        
        public bool PerformSearchTopSellersFlag
        {
            get { return _performSearchTopSellersFlag; }
            set
            {
                _performSearchTopSellersFlag = value;
                if (value)
                {
                    _performSearchForTitlesFlag = !value;
                    _performSearchByAuthorFlag = !value;
                }
            }
        }

        public string SearchResultsPageHeader {get; set;}

        public string SearchByTitle { get; set; }
        public string SearchByAuthor { get; set; }
        public List<BaseBookModel> MatchingBooks { get; set; }
        public Book SelectedBook { get; set; }
        public List<BookReview> BookReviews { get; set; }
        public BookReview BookReviewAggregate { get; set; }
        public List<string> BookReviewObservations { get; set; }
        public string NoReviewsFoundText { get; set; }
        public bool HasReturnedFromDescriptionPage { get; set; }
        public bool HasReturnedFromReviewsPage { get; set; }
        public bool ShowBookReviews
        {
            get
            {
                return BookReviews != null;
            }
        }
    }
}
