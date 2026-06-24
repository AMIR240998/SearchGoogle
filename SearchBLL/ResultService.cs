using SearchDAL;
using SearchSHARE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchBLL
{
    public class ResultService
    {
        ResultRepository resultRepository;
        ResultDto resultDto;
        public ResultService()
        {
            resultRepository = new ResultRepository();
            resultDto = new ResultDto();
        }
        public async Task<OprationResult> InsertAsync(List<ResultDto> results)
        {
            var res = await resultRepository.InsertAsync(results);
            if(res)
            {
                return new OprationResult
                {
                    IsValid = true,
                    Message = ""
                };
            }
            else
            {
                return new OprationResult
                {
                    IsValid = false,
                    Message = ""
                };
            }
        }

        public OperationResault<List<ResultDto>> GetResults(int keyId)
        {
            var res = resultRepository.GetResults(keyId);
            if(res != null)
            {
                return new OperationResault<List<ResultDto>>
                {
                    IsValid = true,
                    Data = res,
                    Message = OprationMessage.Found,
                };
            }
            else
            {
                return new OperationResault<List<ResultDto>>
                {
                    IsValid = false,
                    Data = null,
                    Message = OprationMessage.Error
                };
            }
        }
    }
}
