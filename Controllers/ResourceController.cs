using Microsoft.AspNetCore.Mvc;
using event_management_system.Models;
using event_management_system.Services;

namespace event_management_system.Controllers
{
    public class ResourceController : Controller
    {
        private readonly ResourceService _resourceService;
        private readonly ApplicationData _data;

        public ResourceController(
            ResourceService resourceService,
            ApplicationData data)
        {
            _resourceService = resourceService;
            _data = data;
        }

        // GET: /Resource
        public IActionResult Index()
        {
            var resources = _data.Resources
                .OrderBy(r => r.Name)
                .ToList();

            return View(resources);
        }

        // GET: /Resource/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Resource
            {
                IsAvailable = true
            });
        }

        // POST: /Resource/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Resource resource)
        {
            if (!ModelState.IsValid)
            {
                return View(resource);
            }

            try
            {
                resource.Id = _data.Resources.Count == 0
                    ? 1
                    : _data.Resources.Max(r => r.Id) + 1;

                _resourceService.AddResource(resource);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message
                );

                return View(resource);
            }
        }
    }
}