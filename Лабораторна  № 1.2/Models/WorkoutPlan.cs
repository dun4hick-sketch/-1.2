using System;
using System.Collections.Generic;

namespace FitnessCoachApp.Models
{
    public class WorkoutPlan
    {
        private string _name;

        public Guid Id { get; private set; }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва плану не може бути порожньою");
                _name = value;
            }
        }

        public DateTime CreatedAt { get; private set; }

        public List<Exercise> Exercises { get; private set; }

        public WorkoutPlan(string name)

        {
            Id = Guid.NewGuid();
            Name = name;
            CreatedAt = DateTime.Now;
            Exercises = new List<Exercise>();
        }

        public void AddExercise(Exercise exercise)
        {
            Exercises.Add(exercise);
        }

        public override string ToString()
        {
            return $"{Name} — вправ: {Exercises.Count}";
        }
    }
}
