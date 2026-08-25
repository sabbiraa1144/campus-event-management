using Microsoft.AspNetCore.Mvc;
using event_management_system.Models;
using event_management_system.Services;

namespace event_management_system.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly RegistrationService _registrationService;
        private readonly EventService _eventService;
        private readonly ApplicationData _data;

        public RegistrationController(
            RegistrationService registrationService,
            EventService eventService,
            ApplicationData data)
        {
            _registrationService = registrationService;
            _eventService = eventService;
            _data = data;
        }

        public IActionResult Index()
        {
            var events = _eventService.GetUpcomingEvents();

            return View(events);
        }

        [HttpGet]
        public IActionResult Create(int eventId)
        {
            var selectedEvent = _eventService.GetEventById(eventId);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            if (selectedEvent.IsCancelled)
            {
                return BadRequest(
                    "Registration is not available for a cancelled event.");
            }

            ViewBag.Event = selectedEvent;
            ViewBag.Users = _data.Users;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            int eventId,
            int userId)
        {
            try
            {
                var registration = new Registration
                {
                    EventId = eventId,
                    UserId = userId
                };

                _registrationService.RegisterParticipant(
                    registration);

                return RedirectToAction(
                    nameof(Success),
                    new { eventId = eventId });
            }
            catch (Exception ex)
            {
                ViewBag.Event =
                    _eventService.GetEventById(eventId);

                ViewBag.Users = _data.Users;
                ViewBag.ErrorMessage = ex.Message;

                return View();
            }
        }

        public IActionResult Success(int eventId)
        {
            var selectedEvent =
                _eventService.GetEventById(eventId);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            ViewBag.Event = selectedEvent;

            return View();
        }
    }
}