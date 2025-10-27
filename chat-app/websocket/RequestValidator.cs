using System.ComponentModel.DataAnnotations;
using System.Net;

namespace chat_app_c
{
    public class RequestValidator
    {
        public bool Validate(HttpContext httpContext) 
        {
            return httpContext.Request.Headers["UserId"].ToString() != null;
        }
    }
}