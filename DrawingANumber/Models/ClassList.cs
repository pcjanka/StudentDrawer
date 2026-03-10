using System.Collections.ObjectModel;

namespace DrawingANumber.Models
{
    public class ClassList
    {
        public string ClassName { get; set; }
        public string Filename { get; set; }

        public ObservableCollection<Student> Students { get; set; } = new();

        private int last1 = 0;
        private int last2 = 0;
        private int last3 = 0;

        public ClassList(string filename)
        {
            Filename = filename;
            Load();
        }

        public void Load()
        {
            Students.Clear();

            if (!File.Exists(Filename))
                return;

            var lines = File.ReadAllLines(Filename);
            if (lines.Length == 0)
                return;

            ClassName = lines[0];

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split('|');

                Students.Add(new Student
                {
                    Number = int.Parse(parts[0]),
                    Name = parts[1]
                });
            }
        }

        public void Save()
        {
            List<string> lines = new();
            lines.Add(ClassName);

            foreach (var student in Students)
                lines.Add($"{student.Number}|{student.Name}");

            File.WriteAllLines(Filename, lines);
        }

        public Student DrawStudent(int luckyNumber = -1)
        {
            if (Students.Count == 0)
                return null;

            bool luckyExists = Students.Any(s => s.Number == luckyNumber);

            var available = Students
                .Where(s => (!luckyExists || s.Number != luckyNumber)
                            && s.Number != last1
                            && s.Number != last2
                            && s.Number != last3)
                .ToList();

            if (available.Count == 0)
            {
                if (luckyExists && Students.Count == 1)
                {
                    return null;
                }

                available = Students.ToList();
                if (luckyExists)
                    available = available.Where(s => s.Number != luckyNumber).ToList();

                if (available.Count == 0)
                    return null; 
            }

            Random rnd = new Random();
            var chosen = available[rnd.Next(available.Count)];

            last3 = last2;
            last2 = last1;
            last1 = chosen.Number;

            return chosen;
        }
    }
}