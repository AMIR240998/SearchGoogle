using SearchDAL.Entity;
using SearchSHARE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SearchDAL
{
    public class SearchWordRepository
    {
        SearchDbContext db;
        public SearchWordRepository()
        {
            db = new SearchDbContext();
        }
        public async Task<int> InsertAsync(SearchWordDto wordDto)
        {
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var data = new Entity.SearchWord()
                    {
                        KeyWord = wordDto.KeyWord,
                        RiquestTime = wordDto.RiquestTime,
                        NumberOfRequest = wordDto.NumberOfRequest,
                    };
                    db.SearchWords.Add(data);
                    await db.SaveChangesAsync();
                    tran.Commit();
                    return db.SearchWords.Where(s => s.KeyWord == wordDto.KeyWord).Select(s => s.ID).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    return 0;
                }
            }
        }

        public async Task<int> SearchWord(string Word)
        {
            var res = db.SearchWords.Where(s => s.KeyWord == Word).Select(s => s.ID).FirstOrDefault();
            if (res >= 1)
            {
                var up = db.SearchWords.Where(s => s.ID == res).FirstOrDefault();
                up.NumberOfRequest += 1;
                await db.SaveChangesAsync();
                return res;
            }
            else
                return 0;
        }
    }
}
