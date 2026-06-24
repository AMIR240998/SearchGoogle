using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchSHARE
{
    public class SearchWordDto
    {
        public int ID { get; set; }
        public string KeyWord { get; set; }
        public DateTime RiquestTime { get; set; }
        public int NumberOfRequest { get; set; }
    }
}
