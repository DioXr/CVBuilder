using CVBuilder.Data;
using CVBuilder.Models;
using CVBuilder.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CVBuilder.Controllers
{
    [Authorize]
    public class DashboardController : CvBaseController
    {
        private static readonly List<TemplateOptionViewModel> TemplateOptions =
        [
            new() { Key = "modern", Name = "Modern", Description = "Clean and balanced layout with subtle accents." },
            new() { Key = "classic", Name = "Classic", Description = "Professional single-column resume with timeless styling." },
            new() { Key = "minimal", Name = "Minimal", Description = "Simple typography-first template for concise CVs." }
        ];

        public DashboardController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager
        ) : base(context, userManager)
        {
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cv = EnsureUserCv();
            var model = new DashboardViewModel
            {
                SelectedTemplate = cv.TemplateName,
                Templates = TemplateOptions
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SelectTemplate(string templateName)
        {
            if (!TemplateOptions.Any(t => t.Key == templateName))
            {
                templateName = "modern";
            }

            EnsureUserCv(templateName);
            return RedirectToAction("Preview", "CV");
        }
    }
}
