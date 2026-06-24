using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchSHARE
{
    public class OprationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
    }
    public class OperationResault<T> : OprationResult
    {
        public T Data { get; set; }
    }
}
