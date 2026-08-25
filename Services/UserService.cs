using System;
using System.Collections.Generic;
using System.Linq;
using event_management_system.Models;

namespace event_management_system.Services
{
    public class UserService
    {
        private readonly ApplicationData _data;

        public UserService(ApplicationData data)
        {
            _data = data;
        }

        public void AddUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            user.Id = _data.Users.Count == 0
                ? 1
                : _data.Users.Max(u => u.Id) + 1;

            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;

            _data.Users.Add(user);
        }

        public void UpdateUser(User updatedUser)
        {
            if (updatedUser == null)
            {
                throw new ArgumentNullException(nameof(updatedUser));
            }

            User? existingUser = _data.Users
                .FirstOrDefault(u => u.Id == updatedUser.Id);

            if (existingUser == null)
            {
                throw new KeyNotFoundException(
                    "User not found.");
            }

            existingUser.FullName = updatedUser.FullName;
            existingUser.Email = updatedUser.Email;
            existingUser.StudentOrEmployeeId = updatedUser.StudentOrEmployeeId;
            existingUser.Role = updatedUser.Role;
            existingUser.UpdatedAt = DateTime.Now;
        }

        public User? GetUserById(int userId)
        {
            return _data.Users
                .FirstOrDefault(u => u.Id == userId);
        }

        public User? GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            return _data.Users
                .FirstOrDefault(u =>
                    u.Email.Equals(
                        email,
                        StringComparison.OrdinalIgnoreCase));
        }

        public List<User> GetAllUsers()
        {
            return _data.Users
                .OrderBy(u => u.FullName)
                .ToList();
        }

        public List<User> GetUsersByRole(UserRole role)
        {
            return _data.Users
                .Where(u => u.Role == role)
                .OrderBy(u => u.FullName)
                .ToList();
        }

        public void DeleteUser(int userId)
        {
            User? user = _data.Users
                .FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                throw new KeyNotFoundException(
                    "User not found.");
            }

            _data.Users.Remove(user);
        }
    }
}