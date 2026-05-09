using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HowzzatBook.ViewModel
{
    public class AmazonTopSellersCache
    {
        [System.Xml.Serialization.XmlAttribute("LastUpdatedOn", DataType="date")]
        public DateTime LastUpdatedOn { get; set; }
        public List<BaseBookModel> TopSellers { get; set; }
    }
}
