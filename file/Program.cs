using file.Task1;
using file.Task2;

namespace file
{
    public class Program
    {
        public static void Task1()
        {
            Console.WriteLine("- Задание 1 -\nНаписать программу для распределения студентов на мероприятия.");

            List<Student> allStudents = FileManager.LoadStudents();
            if (allStudents.Count == 0)
            {
                Console.WriteLine("Нет студентов. Проверьте students.txt");
                return;
            }

            List<Event> history = FileManager.LoadEvents();

            Console.Write("Название мероприятия: ");
            string eventName = Console.ReadLine();

            Console.Write("Дата (например, 30.11.2022): ");
            string date = Console.ReadLine();

            Console.Write("Сколько студентов от каждой группы нужно: ");
            int countPerGroup = 0;
            while (!int.TryParse(Console.ReadLine(), out countPerGroup) || countPerGroup <= 0)
            {
                Console.Write("Ошибка! Введите положительное число: ");
            }

            List<string> recentNames = Organisation.GetRecentParticipants(history);
            List<Student> selected = Organisation.SelectStudents(allStudents, recentNames, countPerGroup);

            Console.WriteLine("\n- Выбранные участники");
            foreach (var s in selected)
            {
                Console.WriteLine($"- {s.Name} ({s.Group})");
            }

            Event newEvent = new Event(eventName, date);
            newEvent.Participants = selected;
            FileManager.SaveEvent(newEvent);

            Console.WriteLine($"\nЗаписано в файл {FileManager.EventsFile}");

            Console.ReadKey();
        }

        public static void Task2()
        {
            Console.WriteLine("\n- Задание 2 -\nНаписать программу для слежения за интересующим событием.");

            WhatEvent publisher = new WhatEvent();

            Person anna = new Person("Анна", "сериал", "Ура! Беру попкорн и смотрю весь сезон залпом.");
            Person ivan = new Person("Иван", "концерт", "Круто! Пойду покупать билеты в первый ряд.");
            Person maria = new Person("Мария", "книги", "Отлично, закажу новинку на маркетплейсе.");
            Person petr = new Person("Петр", "футбол", "Быстрее к телевизору, начинается матч!");

            publisher.OnEvent += anna.HandleEvent;
            publisher.OnEvent += ivan.HandleEvent;
            publisher.OnEvent += maria.HandleEvent;
            publisher.OnEvent += petr.HandleEvent;

            Console.WriteLine("Доступные события для проверки:");
            Console.WriteLine("- сериал\n- концерт\n- книги\n- футбол\n- выставка");

            Console.Write("\nВведите интересующее вас событие: ");
            string userEvent = Console.ReadLine();

            publisher.TriggerEvent(userEvent);

            Console.ReadKey();
        }
        static void Main(string[] args)
        {
            Task1();
            Task2();    
        }
    }
}
