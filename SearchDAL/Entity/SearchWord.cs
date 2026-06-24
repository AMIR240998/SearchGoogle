using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchDAL.Entity
{
    public class SearchWord
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string KeyWord { get; set; }
        [Required]
        public DateTime RiquestTime { get; set; }
        [Required]
        public int NumberOfRequest { get; set; }
        public virtual ICollection<Result> Results { get; set; }
    }
}
