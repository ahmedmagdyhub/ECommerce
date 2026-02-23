using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.CommonResult
{
    public class Error
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public ErrorType Type { get; set; }
        private Error(string code,string description,ErrorType type)
        {
             Code= code;
            Description= description;
            Type= type;
        }
        public static Error Failure(string code= "General.Failure",string description= "General.Failure has occur")
        {
            return new Error(code,description,ErrorType.Failure);
        }
        public static Error NotFound(string code= "General.NotFound", string description= "General.NotFound has occur")
        {
            return new Error(code,description,ErrorType.NotFound);
        }
        public static Error Validation(string code= "General.Validation", string description= "General.Validation has occur")
        {
            return new Error(code,description,ErrorType.Validation);
        }
        public static Error InvalidCridinals(string code= "General.InvalidCridinals", string description= "General.InvalidCridinals has occur")
        {
            return new Error(code,description,ErrorType.InvalidCridinals);
        }
        public static Error Forbidden(string code= "General.Forbidden", string description= "General.Forbidden has occur")
        {
            return new Error(code,description,ErrorType.forbidden);
        }
        public static Error Unauthorized(string code= "General.Unauthorized", string description= "General.Unauthorized has occur")
        {
            return new Error(code,description,ErrorType.Unauthorized);
        }

    }
}
