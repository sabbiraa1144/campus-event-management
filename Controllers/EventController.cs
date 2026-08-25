using Microsoft.AspNetCore.Mvc;
using event_management_system.Models;
using event_management_system.Services;

namespace event_management_system.Controllers
{
    public class EventController : Controller
    {
        private readonly EventService _eventService;

        public EventController(EventService eventService)
        {
            _eventService = eventService;
        }

        // =========================================
        // EVENT LIST
        // =========================================

        public IActionResult Index()
        {
            var events = _eventService.GetAllEvents();

            return View(events);
        }


        // =========================================
        // EVENT DETAILS
        // =========================================

        public IActionResult Details(int id)
        {
            var selectedEvent = _eventService.GetEventById(id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }


        // =========================================
        // CREATE EVENT - GET
        // =========================================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        // =========================================
        // CREATE EVENT - POST
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event newEvent)
        {
            if (!ModelState.IsValid)
            {
                return View(newEvent);
            }

            try
            {
                _eventService.AddEvent(newEvent);

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(newEvent);
            }
        }


        // =========================================
        // EDIT EVENT - GET
        // =========================================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var selectedEvent = _eventService.GetEventById(id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }


        // =========================================
        // EDIT EVENT - POST
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Event updatedEvent)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedEvent);
            }

            try
            {
                _eventService.UpdateEvent(updatedEvent);

                return RedirectToAction(
                    nameof(Details),
                    new { id = updatedEvent.Id });
            }
            catch (KeyNotFoundException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(updatedEvent);
            }
        }


        // =========================================
        // CANCEL EVENT
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            try
            {
                _eventService.CancelEvent(id);

                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}