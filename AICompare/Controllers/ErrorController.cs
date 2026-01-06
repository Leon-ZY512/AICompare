using System;
using System.Diagnostics;
using AICompare.ViewModels;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AICompare.Controllers
{
    public class ErrorController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ErrorController> _logger;

        public ErrorController(IWebHostEnvironment environment, ILogger<ErrorController> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            var statusCodeResult = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            
            var model = new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };
            
            switch (statusCode)
            {
                case 404:
                    ViewBag.ErrorMessage = "Sorry, the resource you requested could not be found";
                    _logger.LogWarning($"404 error occurred. Path = {statusCodeResult?.OriginalPath}");
                    
                    if (_environment.IsDevelopment())
                    {
                        return View("DevelopmentError", model);
                    }
                    else
                    {
                        return View("404", model);  
                    }
                    
                case 500:
                    ViewBag.ErrorMessage = "An internal server error occurred";
                    _logger.LogError($"500 Error Occurred. Path = {statusCodeResult?.OriginalPath}");
                    break;
                default:
                    ViewBag.ErrorMessage = "An error occurred while processing your request";
                    _logger.LogWarning($"{statusCode} Error Occurred. Path = {statusCodeResult?.OriginalPath}");
                    break;
            }

            if (_environment.IsDevelopment())
            {
                return View("DevelopmentError", model);
            }
            else if (_environment.IsStaging() || _environment.IsEnvironment("Testing"))
            {
                return View("StagingError", model);
            }
            else
            {
                return View("ProductionError", model);
            }
        }

        [Route("Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var exceptionDetails = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            var exception = exceptionDetails?.Error;
            
            _logger.LogError(exception, "Unhandled exception occurred");
            
            var model = new ErrorViewModel 
            { 
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                Exception = exception,
                StackTrace = _environment.IsDevelopment() ? exception?.StackTrace : null
            };

            if (_environment.IsDevelopment())
            {
                return View("DevelopmentError", model);
            }
            else if (_environment.IsStaging() || _environment.IsEnvironment("Testing"))
            {
                return View("StagingError", model);
            }
            else
            {
                return View("ProductionError", model);
            }
        }
    }
} 