using Microsoft.AspNetCore.Mvc;
using event_management_system.Models;
using event_management_system.Services;

namespace event_management_system.Controllers
{
    public class NotificationController : Controller
    {
        private readonly NotificationService _notificationService;
        private readonly ApplicationData _data;

        public NotificationController(
            NotificationService notificationService,
            ApplicationData data)
        {
            _notificationService = notificationService;
            _data = data;
        }

        // GET: /Notification
        public IActionResult Index(int userId = 1)
        {
            var user = _data.Users
                .FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            var notifications =
                _notificationService.GetUserNotifications(userId);

            ViewBag.User = user;

            return View(notifications);
        }

        // POST: /Notification/MarkAsRead
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAsRead(
            int notificationId,
            int userId = 1)
        {
            try
            {
                _notificationService.MarkAsRead(notificationId);

                return RedirectToAction(
                    nameof(Index),
                    new { userId = userId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return RedirectToAction(
                    nameof(Index),
                    new { userId = userId });
            }
        }
    }
}