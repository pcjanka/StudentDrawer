using System.Collections.ObjectModel;

namespace DrawingANumber.Models
{
    public class AllClasses
    {
        public ObservableCollection<ClassList> Classes { get; set; } = new();

        private readonly string appDataPath = FileSystem.AppDataDirectory;
        public int LuckyNumber { get; private set; } = -1;

        public AllClasses()
        {
            LoadClasses();
        }

        public void LoadClasses()
        {
            Classes.Clear();

            foreach (var file in Directory.EnumerateFiles(appDataPath, "*.class.txt"))
            {
                Classes.Add(new ClassList(file));
            }
        }

        public void AddClass(string className)
        {
            string filename = Path.Combine(
                appDataPath,
                $"{Path.GetRandomFileName()}.class.txt"
            );

            var classList = new ClassList(filename)
            {
                ClassName = className
            };

            classList.Save();
            Classes.Add(classList);
        }
        public int? DrawLuckyNumber()
        {
            if (Classes.Count == 0)
                return null;

            int max = Classes.Max(c => c.Students.Count);

            if (max == 0)
                return null;

            Random rnd = new();
            LuckyNumber = rnd.Next(1, max + 1);

            return LuckyNumber;
        }
    }
}
