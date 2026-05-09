using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace HowzzatBook.ViewModel
{
    public class Book : BaseBookModel
    {
        public string Title { get; set; }
        public List<string> Authors { get; set; }
        public string CommaSeparatedAuthors
        {
            get
            {
                if (Authors != null && Authors.Any())
                {
                    return string.Join(", ", Authors);
                }
                return null;
            }
        }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Isbn { get; set; }
        public string DirectLinkToWebsite { get; set; }
        public string CustomerReviewsUrl { get; set; }
        public string NumberOfPages { get; set; }
        public string PublicationDate { get; set; }
        public string Publisher { get; set; }
        public string BackgroundColor { get; set; }
    }

    [KnownType(typeof(Book))]
    public class BaseBookModel { }

    public class AdvertModel : BaseBookModel { }
}
