using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HowzzatBook.ViewModel
{
    public class BookReview : IComparable<BookReview>
    {
        private const int RowWidth = 250;
        public string ReviewFromSite { get; set; }
        public string LinkToSite { get; set; }
        public string LinkToSiteText { get; set; }
        public int FiveStarCount { get; set; }
        public int FourStarCount { get; set; }
        public int ThreeStarCount { get; set; }
        public int TwoStarCount { get; set; }
        public int OneStarCount { get; set; }
        public int TotalReviewCount { get; set; }
        public string AverageReview { get; set; }

        public string FiveStarPercent
        {
            get
            {
                if (TotalReviewCount == 0)
                {
                    return "0";
                }
                return string.Format("{0} %", Math.Round(FiveStarCount / (TotalReviewCount * 1.0), 3) * 100);
            }
        }

        public string FourStarPercent
        {
            get
            {
                if (TotalReviewCount == 0)
                {
                    return "0";
                }
                return string.Format("{0} %", Math.Round(FourStarCount / (TotalReviewCount * 1.0), 3) * 100);
            }
        }

        public string ThreeStarPercent
        {
            get
            {
                if (TotalReviewCount == 0)
                {
                    return "0";
                }
                return string.Format("{0} %", Math.Round(ThreeStarCount / (TotalReviewCount * 1.0), 3) * 100);
            }
        }

        public string TwoStarPercent
        {
            get
            {
                if (TotalReviewCount == 0)
                {
                    return "0";
                }
                return string.Format("{0} %", Math.Round(TwoStarCount / (TotalReviewCount * 1.0), 3) * 100);
            }
        }

        public string OneStarPercent
        {
            get
            {
                if (TotalReviewCount == 0)
                {
                    return "0";
                }
                return string.Format("{0} %", Math.Round(OneStarCount / (TotalReviewCount * 1.0), 3) * 100);
            }
        }
        
        public double FiveStarWidth
        {
            get
            {
                return Math.Round(FiveStarCount / (TotalReviewCount * 1.0), 3) * RowWidth;
            }
        }

        public double FourStarWidth
        {
            get
            {
                return Math.Round(FourStarCount / (TotalReviewCount * 1.0), 3) * RowWidth;
            }
        }

        public double ThreeStarWidth
        {
            get
            {
                return Math.Round(ThreeStarCount / (TotalReviewCount * 1.0), 3) * RowWidth;
            }
        }

        public double TwoStarWidth
        {
            get
            {
                return Math.Round(TwoStarCount / (TotalReviewCount * 1.0), 3) * RowWidth;
            }
        }

        public double OneStarWidth
        {
            get
            {
                return Math.Round(OneStarCount / (TotalReviewCount * 1.0), 3) * RowWidth;
            }
        }

        public int CompareTo(BookReview other)
        {
            return this.ReviewFromSite.CompareTo(other.ReviewFromSite);
        }
    }
}
