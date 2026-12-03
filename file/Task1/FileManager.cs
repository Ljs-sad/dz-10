namespace file.Task1
{
    public class FileManager
    {
        public const string StudentsFile = "..//..//..//students.txt";
        public const string EventsFile = "..//..//..//events.txt";

        public static List<Student> LoadStudents()
        {
            List<Student> students = new List<Student>();

            // Если файла нет, создаем тестовый
            if (!File.Exists(StudentsFile))
            {
                File.WriteAllLines(StudentsFile, new string[] {
                    "Иванов Иван;Группа 09-621",
                    "Петров Петр;Группа 09-621",
                    "Сидоров Сидор;Группа 09-621",
                    "Смирнова Анна;Группа 09-621",
                    "Кузнецова Ольга;Группа 09-621",
                    "Волков Алексей;Группа 09-621",
                    "Морозова Елена;Группа 09-621",
                    "Павлов Дмитрий;Группа 09-621",
                    "Соколова Виктория;Группа 09-621",
                    "Тимофеев Михаил;Группа 09-621",
                    "Кузнецов Алексей;Группа 09-622",
                    "Попова Мария;Группа 09-622",
                    "Васильев Дмитрий;Группа 09-622",
                    "Шатанов Глеб;Группа 09-622",
                    "Козлова Елена;Группа 09-622",
                    "Новиков Николай;Группа 09-622",
                    "Федорова Ольга;Группа 09-622",
                    "Морозов Сергей;Группа 09-622",
                    "Соколова Виктория;Группа 09-622",
                    "Михайлов Михаил;Группа 09-622",
                });
            }

            foreach (string line in File.ReadAllLines(StudentsFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(';');
                if (parts.Length == 2)
                {
                    students.Add(new Student(parts[0], parts[1]));
                }
            }
            return students;
        }

        // Чтение истории мероприятий
        public static List<Event> LoadEvents()
        {
            List<Event> events = new List<Event>();
            if (!File.Exists(EventsFile))
            {
                return events;
            }
            return events;
        }

        // Запись мероприятия в файл
        public static void SaveEvent(Event newEvent)
        {
            using (StreamWriter sw = new StreamWriter(EventsFile, append: true))
            {
                if (new FileInfo(EventsFile).Length == 0)
                {
                    sw.WriteLine();
                }

                sw.WriteLine($"Дата: {newEvent.Date}");
                sw.WriteLine($"Мероприятие: {newEvent.Name}");
                foreach (var s in newEvent.Participants)
                {
                    sw.WriteLine($"- {s.Name} ({s.Group})");
                }
                sw.WriteLine();
            }
        }
    }
}
