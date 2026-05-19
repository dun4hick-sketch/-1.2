using System;
using System.Collections.Generic;

namespace FitnessCoachApp.Models
{
    public class Client
    {
        // ---------- КРОК 1: ПОЛЯ ----------
        private string _name;
        private string _goal;

        // ---------- КРОК 2: ВЛАСТИВОСТІ ----------
        public Guid Id { get; private set; }
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім");
                _name = value;
            }
        }

        public string Goal
        {
            get => _goal;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ціль не може бути порожньою");
                _goal = value;
            }
        }

        public DateTime CreatedAt { get; private set; }

        // Клієнт може мати список тренувальних планів
        public List<WorkoutPlan> WorkoutPlans { get; private set; }

        // ---------- КРОК 3: КОНСТРУКТОР ----------
        public Client(string name, string goal)
        {
            Id = Guid.NewGuid();
            Name = name;
            Goal = goal;
            CreatedAt = DateTime.Now;
            WorkoutPlans = new List<WorkoutPlan>();
        }

        // ---------- КРОК 4: МЕТОДИ ----------
        public void AddWorkoutPlan(WorkoutPlan plan)
        {
            WorkoutPlans.Add(plan);
        }

        // ---------- КРОК 5: ToString ----------
        public override string ToString()
        {
            return $"{Name} — ціль: {Goal}, тренувальних планів: {WorkoutPlans.Count}";
        }
    }
}