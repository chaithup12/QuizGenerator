using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace QuizGeneratorApi.Api.Models
{
    public class Quiz
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public List<Question> Questions { get; set; } = new();

        public string Category { get; set; }

        public List<string> Tags { get; set; } = new();

        public string Difficulty { get; set; }

        public int? TimeLimit { get; set; }   // nullable, since it can be null in JSON

        public int Points { get; set; }

        public Stats Stats { get; set; } = new();

        public string CreatedBy { get; set; }

        public bool IsPublic { get; set; }

        public bool IsFeatured { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedAt { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime UpdatedAt { get; set; }

        public int __v { get; set; }
    }

    public class Question
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string QuestionText { get; set; }

        public List<string> Options { get; set; } = new();

        public int CorrectAnswer { get; set; }
    }

    public class Stats
    {
        public int TotalAttempts { get; set; }

        public double AverageScore { get; set; }

        public int TotalTime { get; set; }

        public double AverageRating { get; set; }

        public List<int> Ratings { get; set; } = new();
    }
}
