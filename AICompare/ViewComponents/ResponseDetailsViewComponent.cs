using AICompare.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AICompare.ViewComponents
{
    public class ResponseDetailsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int? responseId, string modelName, string response, bool showRateButton = true)
        {
            var viewModel = new ResponseDetailsViewModel
            {
                ResponseId = responseId,
                ModelName = modelName,
                Response = response,
                ResponseHtml = response?.Replace("\n", "<br />"),
                ShowRateButton = showRateButton
            };
            
            return View(viewModel);
        }
    }
} 