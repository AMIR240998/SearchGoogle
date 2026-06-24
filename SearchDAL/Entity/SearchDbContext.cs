using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Runtime.CompilerServices;

namespace SearchDAL.Entity
{
    public class SearchDbContext : DbContext
    {
        public SearchDbContext() : base("Data Source=.;Initial Catalog=Search;Integrated Security=True;Encrypt=False")
        {
            
        }
        public DbSet<SearchWord> SearchWords { get; set; }
        public DbSet<Result> Results { get; set; }
    }
}
