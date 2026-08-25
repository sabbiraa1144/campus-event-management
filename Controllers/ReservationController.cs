using Microsoft.AspNetCore.Mvc;
using event_management_system.Models;
using event_management_system.Services;

namespace event_management_system.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ReservationService _reservationService;
        private readonly ResourceService _resourceService;
        private readonly EventService _eventService;
        private readonly ApplicationData _data;

        public ReservationController(
            ReservationService reservationService,
            ResourceService resourceService,
            EventService eventService,
            ApplicationData data)
        {
            _reservationService = reservationService;
            _resourceService = resourceService;
            _eventService = eventService;
            _data = data;
        }

        [HttpGet]
        public IActionResult Create(int resourceId)
        {
            var resource = _data.Resources
                .FirstOrDefault(r => r.Id == resourceId);

            if (resource == null)
            {
                return NotFound();
            }

            ViewBag.Resource = resource;
            ViewBag.Events = _eventService.GetUpcomingEvents();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            int resourceId,
            int eventId,
            DateTime reservationDate,
            DateTime startTime,
            DateTime endTime)
        {
            try
            {
                var reservation = new Reservation
                {
                    ResourceId = resourceId,
                    EventId = eventId,
                    ReservationDate = reservationDate,
                    StartTime = startTime,
                    EndTime = endTime
                };

                _reservationService.CreateReservation(reservation);

                return RedirectToAction(
                    nameof(Success),
                    new { resourceId = resourceId });
            }
            catch (Exception ex)
            {
                ViewBag.Resource = _data.Resources
                    .FirstOrDefault(r => r.Id == resourceId);

                ViewBag.Events =
                    _eventService.GetUpcomingEvents();

                ViewBag.ErrorMessage = ex.Message;

                return View();
            }
        }

        public IActionResult Success(int resourceId)
        {
            var resource = _data.Resources
                .FirstOrDefault(r => r.Id == resourceId);

            if (resource == null)
            {
                return NotFound();
            }

            ViewBag.Resource = resource;

            return View();
        }
    }
}