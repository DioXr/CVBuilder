using CVBuilder.Data;
using CVBuilder.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CVBuilder.Controllers
{
    public abstract class CvBaseController : Controller
    {
        protected readonly ApplicationDbContext _context;
        protected readonly UserManager<ApplicationUser> _userManager;

        protected CvBaseController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        protected CV EnsureUserCv(string? templateName = null)
        {
            var userId = _userManager.GetUserId(User);
            var cv = _context.CVs.FirstOrDefault(c => c.UserId == userId);

            if (cv == null)
            {
                cv = new CV
                {
                    UserId = userId,
                    TemplateName = string.IsNullOrWhiteSpace(templateName) ? "modern" : templateName
                };

                _context.CVs.Add(cv);
                _context.SaveChanges();
            }
            else if (!string.IsNullOrWhiteSpace(templateName) && cv.TemplateName != templateName)
            {
                cv.TemplateName = templateName;
                _context.SaveChanges();
            }

            return cv;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                EnsureUserCv();
            }

            base.OnActionExecuting(context);
        }
    }
}
