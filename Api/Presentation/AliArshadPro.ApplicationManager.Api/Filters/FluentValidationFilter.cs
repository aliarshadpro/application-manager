using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AliArshadPro.ApplicationManager.Api.Filters;

public class FluentValidationFilter : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not ValidationException exception) return;
        context.HttpContext.Response.ContentType = "application/json";
        context.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Result = new JsonResult(exception.Message);
    }
}