using CafeMenu.Application.Services; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Mvc.Filters;
namespace CafeMenu.API.Filters;
public class CafeSettingsFilter : IAsyncActionFilter {
    private readonly ICafeSettingsService _settingsService;
    public CafeSettingsFilter(ICafeSettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var executedContext = await next();

        if (executedContext.Controller is Controller controller)
        {
            var settings = await _settingsService.GetSettingsAsync();
            controller.ViewBag.CafeSettings = settings;
        }
    }
}
