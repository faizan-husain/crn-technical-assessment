using System;
using System.Collections.Generic;

namespace ProductsApi.Domain.Exceptions
{
    public class ValidationAppException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationAppException()
            : base("One or more validation failures have occurred.")
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationAppException(IDictionary<string, string[]> errors)
            : base("One or more validation failures have occurred.")
        {
            Errors = errors;
        }
    }
}
