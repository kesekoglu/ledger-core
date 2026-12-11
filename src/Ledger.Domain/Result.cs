using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Domain
{
    public class Result
    {
        public bool IsSuccess { get; }
        public string Error { get; }

        public Result(bool isSuccess, string error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }
    }
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public string Error { get; }

        public T? Value { get; }

        public Result(bool isSuccess, string error, T? value)
        {
            IsSuccess = isSuccess;
            Error = error;
            Value = value;
        }
    }
}