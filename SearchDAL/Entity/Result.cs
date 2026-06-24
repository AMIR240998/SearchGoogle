using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchDAL.Entity
{
    public class Result
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int Rank { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Link { get; set; }
        [Required]
        public int IdWord { get; set; }
        public SearchWord SearchWord { get; set; }
    }
}
