using Microsoft.AspNetCore.Mvc;
using event_management_system.Models;

namespace event_management_system.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationData _data;

        public UserController(ApplicationData data)
        {
            _data = data;
        }

        public IActionResult Index()
        {
            return View(_data.Users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            user.Id = _data.Users.Count == 0
                ? 1
                : _data.Users.Max(u => u.Id) + 1;

            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;

            _data.Users.Add(user);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _data.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, User user)
        {
            var existingUser = _data.Users.FirstOrDefault(u => u.Id == id);

            if (existingUser == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(user);
            }

            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.StudentOrEmployeeId = user.StudentOrEmployeeId;
            existingUser.Role = user.Role;
            existingUser.UpdatedAt = DateTime.Now;

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = _data.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = _data.Users.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                _data.Users.Remove(user);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}