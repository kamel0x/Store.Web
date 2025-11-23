using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Shared.ErrorModels
{
    public class ValidationErrorResponse
    {
        public int statuscode { get; set; } = StatusCodes.Status400BadRequest;
        public string errormessage { get; set; } = "Validation Error";
        public IEnumerable<ValidationError> Errors { get; set; }

    }
}
