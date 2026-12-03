namespace file.Task2
{
    public class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }
        public string Reaction { get; set; }

        public Person(string name, string hobby, string reaction)
        {
            Name = name;
            Hobby = hobby;
            Reaction = reaction;
        }

        public void HandleEvent(string incomingEvent)
        {
            if (Hobby.ToLower() == incomingEvent.ToLower())
            {
                Console.WriteLine($"{Name} (Хобби: {Hobby})\nРеакция: {Reaction}");
            }
        }
    }
}
