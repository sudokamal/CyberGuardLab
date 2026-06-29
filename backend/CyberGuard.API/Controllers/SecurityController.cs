using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CyberGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SecurityController : ControllerBase
    {
        private static readonly string[] CommonPasswords = new[]
        {
            "password", "123456", "123456789", "qwerty", "admin", "welcome", "letmein1", "password123", "cyberguard"
        };

        public class PasswordAnalysisRequest
        {
            public string Password { get; set; } = string.Empty;
        }

        public class PasswordAnalysisResponse
        {
            public int Score { get; set; } // 0 to 5
            public string Strength { get; set; } = "Very Weak"; // Very Weak, Weak, Medium, Strong, Very Strong
            public double Entropy { get; set; }
            public List<string> Warnings { get; set; } = new();
            public List<string> Suggestions { get; set; } = new();
            public bool HasUppercase { get; set; }
            public bool HasLowercase { get; set; }
            public bool HasDigit { get; set; }
            public bool HasSpecialChar { get; set; }
            public int Length { get; set; }
        }

        [HttpPost("analyze-password")]
        public IActionResult AnalyzePassword([FromBody] PasswordAnalysisRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Password is required." });
            }

            var password = request.Password;
            var response = new PasswordAnalysisResponse
            {
                Length = password.Length,
                HasUppercase = password.Any(char.IsUpper),
                HasLowercase = password.Any(char.IsLower),
                HasDigit = password.Any(char.IsDigit),
                HasSpecialChar = password.Any(c => !char.IsLetterOrDigit(c))
            };

            // Calculate entropy
            int poolSize = 0;
            if (response.HasLowercase) poolSize += 26;
            if (response.HasUppercase) poolSize += 26;
            if (response.HasDigit) poolSize += 10;
            if (response.HasSpecialChar) poolSize += 33;

            if (poolSize > 0 && password.Length > 0)
            {
                response.Entropy = Math.Round(password.Length * Math.Log2(poolSize), 1);
            }

            // Warnings and suggestions
            if (password.Length < 8)
            {
                response.Warnings.Add("Password is too short.");
                response.Suggestions.Add("Increase password length to at least 12 characters.");
            }
            else if (password.Length < 12)
            {
                response.Suggestions.Add("A length of 12 or more characters is highly recommended for security.");
            }

            if (!response.HasUppercase)
            {
                response.Warnings.Add("Password lacks uppercase letters.");
                response.Suggestions.Add("Add one or more uppercase letters (A-Z).");
            }
            if (!response.HasLowercase)
            {
                response.Warnings.Add("Password lacks lowercase letters.");
                response.Suggestions.Add("Add one or more lowercase letters (a-z).");
            }
            if (!response.HasDigit)
            {
                response.Warnings.Add("Password lacks numbers.");
                response.Suggestions.Add("Add one or more digits (0-9).");
            }
            if (!response.HasSpecialChar)
            {
                response.Warnings.Add("Password lacks special characters.");
                response.Suggestions.Add("Add one or more special characters (e.g. !, @, #, $, %, etc.).");
            }

            // Common weak password check
            if (CommonPasswords.Any(cp => password.Equals(cp, StringComparison.OrdinalIgnoreCase)) ||
                password.ToLower().Contains("password") || password.ToLower().Contains("12345"))
            {
                response.Warnings.Add("Password contains a common weak pattern or dictionary word.");
                response.Suggestions.Add("Avoid using dictionary words, sequential numbers, or names.");
                response.Score = 0;
                response.Strength = "Very Weak";
                return Ok(response);
            }

            // Score calculation
            int score = 0;
            if (password.Length >= 8) score++;
            if (password.Length >= 12) score++;
            if (response.HasUppercase && response.HasLowercase) score++;
            if (response.HasDigit) score++;
            if (response.HasSpecialChar) score++;

            // Penalty for low entropy
            if (response.Entropy < 40)
            {
                score = Math.Min(score, 1);
            }
            else if (response.Entropy < 60)
            {
                score = Math.Min(score, 3);
            }

            response.Score = score;
            response.Strength = score switch
            {
                0 => "Very Weak",
                1 => "Weak",
                2 => "Medium",
                3 => "Medium",
                4 => "Strong",
                5 => "Very Strong",
                _ => "Very Weak"
            };

            return Ok(response);
        }
    }
}
