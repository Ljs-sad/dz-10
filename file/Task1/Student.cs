namespace file.Task1
{
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
        }

        public override string ToString()
        {
            return $"Student: {Name}\nGroup: {Group}";
        }
    }
}
