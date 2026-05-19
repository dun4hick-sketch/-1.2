using System;
using FitnessCoachApp.Models;

class Program
{
    static void Main()
    {
        // УВАГА! Додаємо для правильного виводу українських літер
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Створюємо клієнта
        Client client = new Client("Андрій", "Схуднення");

        // Створюємо тренувальний план
        WorkoutPlan plan = new WorkoutPlan("План для новачка");

        // Додаємо вправи
        plan.AddExercise(new Exercise("Присідання", 15, 3));
        plan.AddExercise(new Exercise("Віджимання", 10, 3));

        // Привʼязуємо план до клієнта
        client.AddWorkoutPlan(plan);

        // Виводимо інформацію
        Console.WriteLine(client);
        Console.WriteLine(plan);

        foreach (var exercise in plan.Exercises)
        {
            Console.WriteLine(" - " + exercise);
        }
    }
}
