using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using BCryptNet = BCrypt.Net.BCrypt;

namespace QuizGeneratorApi.Api.Models
{
    public class RegisterDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateProfileDto
    {
        public ProfileDto? Profile { get; set; }
        public Dictionary<string, string>? Preferences { get; set; }
    }

    public class ProfileDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }

    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("username")]
        public string Username { get; set; }

        [BsonElement("email")]
        public string Email { get; set; }

        [BsonElement("passwordHash")]
        public string PasswordHash { get; set; }

        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;

        [BsonElement("lastLogin")]
        public DateTime? LastLogin { get; set; }

        [BsonElement("firstName")]
        public string FirstName { get; set; }

        [BsonElement("lastName")]
        public string LastName { get; set; }

        [BsonElement("stats")]
        public UserStats Stats { get; set; } = new();

        [BsonElement("preferences")]
        public UserPreferences Preferences { get; set; } = new();
        [BsonElement("profile")]
        public UserProfile Profile { get; set; } = new();

        // Password helpers
        public void SetPassword(string password)
        {
            PasswordHash = BCryptNet.HashPassword(password);
        }

        public bool VerifyPassword(string password)
        {
            return BCryptNet.Verify(password, PasswordHash);
        }

        public object GetPublicProfile()
        {
            return new
            {
                Id,
                Username,
                Email,
                FirstName,
                LastName,
                Preferences
            };
        }
    }

    public class UserProfile
    {
        [BsonElement("firstName")]
        public string FirstName { get; set; } = string.Empty;

        [BsonElement("lastName")]
        public string LastName { get; set; } = string.Empty;
    }

    public class UserStats
    {
        [BsonElement("totalQuizzes")]
        public int TotalQuizzes { get; set; }

        [BsonElement("totalScore")]
        public int TotalScore { get; set; }

        [BsonElement("averageScore")]
        public double AverageScore { get; set; }

        [BsonElement("quizzesCreated")]
        public int QuizzesCreated { get; set; }

        [BsonElement("badges")]
        public List<string> Badges { get; set; } = new();

        [BsonElement("level")]
        public int Level { get; set; } = 1;

        [BsonElement("experience")]
        public int Experience { get; set; }
    }

    public class UserPreferences
    {
        [BsonElement("theme")]
        public string Theme { get; set; } = "light";

        [BsonElement("notifications")]
        public bool Notifications { get; set; } = true;

        [BsonElement("publicProfile")]
        public bool PublicProfile { get; set; } = true;
    }
}
