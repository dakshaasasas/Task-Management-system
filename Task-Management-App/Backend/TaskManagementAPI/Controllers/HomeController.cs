using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITaskService _taskService;

        public HomeController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// MVC Action to display tasks (Server-side rendering)
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var tasks = await _taskService.GetAllTasksAsync();
                return View(tasks);
            }
            catch (Exception)
            {
                ViewBag.Error = "Failed to load tasks";
                return View(new List<object>());
            }
        }

        /// <summary>
        /// Dashboard page
        /// </summary>
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
