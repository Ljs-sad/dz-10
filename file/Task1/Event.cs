namespace file.Task1
{
    public class Event
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public List<Student> Participants { get; set; } = new List<Student>();

        public Event(string name, string date)
        {
            Name = name;
            DateTime.TryParse(date, out DateTime parsedDate);
            Date = parsedDate;
        }
    }
}
