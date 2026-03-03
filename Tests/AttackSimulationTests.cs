using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Tests
{
    [TestClass]
    public class AttackSimulationTests
    {
        // Simulate SQL injection attempt
        [TestMethod]
        public void SqlInjectionAttemptIsBlocked()
        {
            string maliciousInput = "admin' OR '1'='1";
            string sanitized = InputSanitizer.ValidateUsername(maliciousInput);
            Assert.IsNull(sanitized, "SQL injection input should be blocked by sanitizer.");
        }

        // Simulate XSS attack attempt
        [TestMethod]
        public void XssAttackIsBlocked()
        {
            string maliciousInput = "<script>alert('XSS')</script>";
            string sanitized = InputSanitizer.SanitizeInput(maliciousInput);
            Assert.IsFalse(sanitized.Contains("<script>"), "Script tags should be removed.");
            Assert.IsFalse(sanitized.Contains("</script>"), "Script tags should be removed.");
        }
    }

    // Dummy sanitizer class for demonstration
    public static class InputSanitizer
    {
        public static string SanitizeInput(string input)
        {
            // Remove script tags and HTML
            input = System.Text.RegularExpressions.Regex.Replace(input, "<[^>]*>?", "");
            // Remove SQL meta-characters
            input = input.Replace("\"", "").Replace("'", "").Replace(";", "").Replace("--", "");
            // Remove potentially dangerous characters
            input = input.Replace("\\", "").Replace("/", "");
            // Trim whitespace
            input = input.Trim();
            return input;
        }

        public static string ValidateUsername(string username)
        {
            string sanitized = SanitizeInput(username);
            bool valid = System.Text.RegularExpressions.Regex.IsMatch(sanitized, "^[A-Za-z0-9_]{3,20}$");
            return valid ? sanitized : null;
        }
    }
}
