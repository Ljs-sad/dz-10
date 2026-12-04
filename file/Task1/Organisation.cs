namespace file.Task1
{
     public class Organisation
    {
        public static List<string> GetRecentParticipants(List<Event> history)
        {
            List<string> names = new List<string>();
            int startIndex = Math.Max(0, history.Count - 3);

            for (int i = startIndex; i < history.Count; i++)
            {
                foreach (var participant in history[i].Participants)
                {
                    names.Add(participant.Name);
                }
            }
            return names;
        }

        public static List<Student> SelectStudents(List<Student> allStudents, List<string> recentNames, int countPerGroup)
        {
            List<Student> selected = new List<Student>();
            Random rnd = new Random();

            List<string> groups = new List<string>();
            foreach (var student in allStudents)
            {
                if (!groups.Contains(student.Group))
                {
                    groups.Add(student.Group);
                }
            }

            foreach (string group in groups)
            {
                List<Student> groupStudents = new List<Student>();
                foreach (var student in allStudents)
                {
                    if (student.Group == group)
                    {
                        groupStudents.Add(student);
                    }
                }

                List<Student> slackers = new List<Student>();
                List<Student> active = new List<Student>();

                foreach (var student in groupStudents)
                {
                    if (recentNames.Contains(student.Name))
                    {
                        active.Add(student);
                    }
                    else
                    {
                        slackers.Add(student);
                    }
                }

                slackers = slackers.OrderBy(x => rnd.Next()).ToList();
                active = active.OrderBy(x => rnd.Next()).ToList();

                List<Student> sortedGroup = new List<Student>();
                sortedGroup.AddRange(slackers);
                sortedGroup.AddRange(active);

                for (int i = 0; i < Math.Min(countPerGroup, sortedGroup.Count); i++)
                {
                    selected.Add(sortedGroup[i]);
                }
            }

            return selected;
        }
    }
}
