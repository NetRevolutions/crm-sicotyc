using System;
using System.Collections.Generic;
using System.Text;

namespace Jarasoft.Sicotyc.Domain.Models
{
    public class Result
    {
        public bool IsSuccess { get; }
        public string Message { get; }
        public int ErrorCode { get; }
        public IReadOnlyCollection<string> Errors { get; }

        protected internal Result(
            bool isSuccess,
            string message,
            int errorCode,
            IEnumerable<string>? errors = null)
        {
            IsSuccess = isSuccess;
            Message = message;
            ErrorCode = errorCode;
            Errors = errors?.ToList() ?? new List<string>();
        }

        public static Result Success(string message = "Operation completed successfully.")
        {
            return new Result(true, message, 0);
        }

        public static Result Failure(string message, int errorCode = 0)
        {
            return new Result(false, message, errorCode);
        }

        public static Result Failure(IEnumerable<string> errors)
        {
            return new Result(false, "Operation failed.", 0, errors);
        }
    }

    public class Result<T> : Result
    {
        public T? Data { get; }
        protected internal Result(
            bool isSuccess,
            string message,
            int errorCode,
            T? data = default,
            IEnumerable<string>? errors = null)
            : base(isSuccess, message, errorCode, errors)
        {
            Data = data;
        }
        public static Result<T> Success(T data, string message = "Operation completed successfully.")
        {
            return new Result<T>(true, message, 0, data);
        }
        public static new Result<T> Failure(string message, int errorCode = 0)
        {
            return new Result<T>(false, message, errorCode);
        }
        public static new Result<T> Failure(IEnumerable<string> errors)
        {
            return new Result<T>(false, "Operation failed.", 0, default, errors);
        }
    }
}
