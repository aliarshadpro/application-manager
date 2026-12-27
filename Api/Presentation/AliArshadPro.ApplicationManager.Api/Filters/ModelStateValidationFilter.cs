using System.Net;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AliArshadPro.ApplicationManager.Api.Filters;

public class ModelStateValidationFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ModelState.IsValid) return;
        var errors = context.ModelState.Values.Where(v => v.Errors.Count > 0)
            .SelectMany(v => v.Errors)
            .Select(v => v.ErrorMessage)
            .ToList();
        context.Result = new JsonResult(new Response<bool>
        {
            IsSuccess = false,
            Errors = errors,
            Message = nameof(HttpStatusCode.BadRequest)
        })
        {
            StatusCode = (int)HttpStatusCode.BadRequest
        };
    }
}