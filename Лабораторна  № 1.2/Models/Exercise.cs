using System;

namespace FitnessCoachApp.Models
{
    public class Exercise
    {
        private string _title;

        public Guid Id { get; private set; }
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва вправи не може бути порожньою");
                _title = value;
            }
        }

        public int Repetitions { get; set; }
        public int Sets { get; set; }

        public Exercise(string title, int repetitions, int sets)
        {
            Id = Guid.NewGuid();
            Title = title;
            Repetitions = repetitions;
            Sets = sets;
        }

        public override string ToString()
        {
            return $"{Title} — {Sets} підходів по {Repetitions} повторень";
        }
    }
}
