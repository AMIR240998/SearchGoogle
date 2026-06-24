using SearchDAL;
using SearchSHARE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace SearchBLL
{
    public class SearchWordService
    {
        SearchWordRepository searchWordRepository; 
        public SearchWordService()
        {
            searchWordRepository = new SearchWordRepository();
        }
        public async Task<OperationResault<int>> InsertAsync(SearchWordDto searchWordDto)
        {
            var result = await searchWordRepository.InsertAsync(searchWordDto);
            if(result >= 1)
            {
                return new OperationResault<int>
                { 
                    Data = result,
                    IsValid = true,
                    Message = OprationMessage.Insert,
                };
            }
            else
            {
                return new OperationResault<int>
                {
                    Data = 0,
                    IsValid = false,
                    Message = OprationMessage.Error,
                };
            }
        }

        public async Task<OperationResault<int>> SearchWord(string word)
        {
            var res = await searchWordRepository.SearchWord(word);
            if(res >= 1)
            {
                return new OperationResault<int>
                {
                    Data = res,
                    IsValid = true,
                    Message = OprationMessage.Found,
                };
            }
            else
            {
                return new OperationResault<int>
                {
                    Data = 0,
                    IsValid = false,
                    Message = OprationMessage.NotFound,
                };
            }
        }
    }
}
