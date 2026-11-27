using Library.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Library.MVC.Filters;

/// <summary>
/// Catches unhandled exceptions from controllers, logs them and shows the
/// friendly error page instead of a stack trace.
/// </summary>
public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger) => _logger = logger;

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Unhandled exception while calling {Path}",
            context.HttpContext.Request.Path);

        if (context.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            context.Result = new JsonResult(new
            {
                success = false,
                message = "Something went wrong. Please try again."
            })
            { StatusCode = StatusCodes.Status500InternalServerError };

            context.ExceptionHandled = true;
            return;
        }

        var model = new ErrorViewModel
        {
            RequestId = context.HttpContext.TraceIdentifier,
            Message = "Something went wrong while processing your request."
        };

        context.Result = new ViewResult
        {
            ViewName = "~/Views/Shared/Error.cshtml",
            ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), context.ModelState)
            {
                Model = model
            }
        };

        context.ExceptionHandled = true;
    }
}
