using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoApp.Application.Shared.Response
{
    public abstract class Response
    {
        protected Response(string message = null, int statusCode = 200)
        {
            Message = message;
            StatusCode = statusCode;
        }
        public string Message { get; set; }
        public int StatusCode { get; set; }

    }
}