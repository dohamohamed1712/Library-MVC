using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Library.MVC.Filters;

/// <summary>
/// Global action filter that measures each action and exposes the elapsed
/// time as an X-Elapsed-Ms response header.
/// </summary>
public class TimingActionFilter : IAsyncActionFilter
{
    private readonly ILogger<TimingActionFilter> _logger;

    public TimingActionFilter(ILogger<TimingActionFilter> logger) => _logger = logger;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        var executed = await next();
        stopwatch.Stop();

        var action = $"{context.ActionDescriptor.RouteValues["controller"]}/{context.ActionDescriptor.RouteValues["action"]}";
        _logger.LogInformation("{Action} took {Elapsed} ms (status {StatusCode})",
            action, stopwatch.ElapsedMilliseconds, executed.HttpContext.Response.StatusCode);

        context.HttpContext.Response.Headers["X-Elapsed-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
    }
}
