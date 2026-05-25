using Microsoft.AspNetCore.Mvc;

namespace Mvc_All.ViewComponents
{
    public class ExpertsViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
