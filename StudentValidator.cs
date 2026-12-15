using System;

namespace Week4_CrudApp
{
    public class StudentValidator
    {
        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string Message { get; set; } = "";
        }

        public static ValidationResult Validate(string fullName, string course, string yearText, out int yearLevel)
        {
            yearLevel = 0;

            if (string.IsNullOrWhiteSpace(fullName))
                return new ValidationResult { IsValid = false, Message = " Full name is required." };

            if (string.IsNullOrWhiteSpace(course))
                return new ValidationResult { IsValid = false, Message = " Course is required." };

            if (fullName.Length > 100)
                return new ValidationResult { IsValid = false, Message = " Name too long (max 100 characters)." };

            if (course.Length > 20)
                return new ValidationResult { IsValid = false, Message = " Course too long (max 20 characters)." };

            if (!int.TryParse(yearText, out yearLevel))
                return new ValidationResult { IsValid = false, Message = " Year must be a number." };

            if (yearLevel < 1 || yearLevel > 4)
                return new ValidationResult { IsValid = false, Message = " Year must be between 1 and 4." };

            return new ValidationResult { IsValid = true, Message = " Valid input!" };
        }

        public static string GetFriendlyError(Exception ex)
        {
            string msg = ex.Message.ToLower();

            if (msg.Contains("network") || msg.Contains("connect"))
                return " Cannot connect to database. Check your connection.";

            if (msg.Contains("check constraint"))
                return " Year level must be between 1 and 4.";

            return " Error: " + ex.Message;
        }
    }
}
