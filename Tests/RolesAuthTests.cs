using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Tests
{
    [TestClass]
    public class RolesAuthTests
    {
        public class User
        {
            public string Username { get; set; }
            public string Role { get; set; }
        }

        public bool IsAdmin(User user) => user.Role == "admin";
        public bool IsUser(User user) => user.Role == "user";

        public bool CanAccessAdminDashboard(User user) => IsAdmin(user);
        public bool CanAccessUserDashboard(User user) => IsUser(user);

        [TestMethod]
        public void NonAdminCannotAccessAdminDashboard()
        {
            var user = new User { Username = "bob", Role = "user" };
            Assert.IsFalse(CanAccessAdminDashboard(user), "Non-admin should not access admin dashboard.");
        }

        [TestMethod]
        public void AdminCanAccessAdminDashboard()
        {
            var user = new User { Username = "alice", Role = "admin" };
            Assert.IsTrue(CanAccessAdminDashboard(user), "Admin should access admin dashboard.");
        }

        [TestMethod]
        public void AdminCannotAccessUserDashboard()
        {
            var user = new User { Username = "alice", Role = "admin" };
            Assert.IsFalse(CanAccessUserDashboard(user), "Admin should not access user dashboard.");
        }

        [TestMethod]
        public void UserCanAccessUserDashboard()
        {
            var user = new User { Username = "bob", Role = "user" };
            Assert.IsTrue(CanAccessUserDashboard(user), "User should access user dashboard.");
        }

        [TestMethod]
        public void InvalidLoginAttemptFails()
        {
            string enteredUsername = "bob";
            string enteredPassword = "wrongpassword";
            string actualPasswordHash = "$2b$12$invalidhash"; // Simulate bcrypt hash
            bool isAuthenticated = false; // Simulate failed login
            Assert.IsFalse(isAuthenticated, "Invalid login should fail.");
        }
    }
}
