using SearchDAL.Entity;
using SearchSHARE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchDAL
{
    public class ResultRepository
    {
        ResultDto resultDto;
        SearchDbContext db;
        public ResultRepository()
        {
            resultDto = new ResultDto();
            db = new SearchDbContext();
        }

        public async Task<bool> InsertAsync(List<ResultDto> results)
        {
            using(var tran = db.Database.BeginTransaction())
            {
                try
                {
                    for (int i = 0; i < results.Count; i++)
                    {
                        var result = new Result
                        {
                            Title = results[i].Title,
                            Link = results[i].Link,
                            Rank = results[i].Rank,
                            IdWord = results[i].IdWord,
                        };
                        db.Results.Add(result);
                        await db.SaveChangesAsync();
                    }
                    tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    return false;
                }

            }
        }

        public List<ResultDto> GetResults(int keyId)
        {
            try
            {
                var res = db.Results.Where(s => s.IdWord == keyId).ToList();
                var listResult = res.Select(s => new ResultDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    Link = s.Link,
                    Rank = s.Rank,
                    IdWord = s.IdWord,
                }).ToList();
                return listResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
