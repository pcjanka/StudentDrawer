using DrawingANumber.Models;

namespace DrawingANumber.Views
{
    public partial class StudentsPage : ContentPage
    {
        ClassList classList;
        int luckyNumber;
        public StudentsPage(ClassList list, int lucky)
        {
            InitializeComponent();

            classList = list;
            luckyNumber = lucky;

            BindingContext = classList;

            ClassLabel.Text = $"Klasa: {classList.ClassName}";
        }

        private async void AddStudent_Clicked(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync(
                "Nowy uczeń",
                "Podaj imię i nazwisko:"
            );

            if (string.IsNullOrWhiteSpace(name))
                return;

            int nextNumber = classList.Students.Count + 1;

            classList.Students.Add(new Student
            {
                Number = nextNumber,
                Name = name
            });

            classList.Save();

            StudentsCollectionView.ItemsSource = null;
            StudentsCollectionView.ItemsSource = classList.Students;
        }
        private void DrawStudent_Clicked(object sender, EventArgs e)
        {
            var student = classList.DrawStudent(luckyNumber);

            if (student == null)
            {
                ResultLabel.Text = "Brak osób do przepytania (szczęśliwy numerek lub brak)";
                return;
            }

            ResultLabel.Text = $"Wylosowano: {student.Name}";
        }
        private async void EditStudent_Clicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var student = (Student)button.BindingContext;

            string newName = await DisplayPromptAsync(
                "Edytuj ucznia",
                "Nowa nazwa:",
                initialValue: student.Name);

            if (string.IsNullOrWhiteSpace(newName))
                return;

            student.Name = newName;
            classList.Save();

            StudentsCollectionView.ItemsSource = null;
            StudentsCollectionView.ItemsSource = classList.Students;
        }

        private void DeleteStudent_Clicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var student = (Student)button.BindingContext;

            classList.Students.Remove(student);

            for (int i = 0; i < classList.Students.Count; i++)
            {
                classList.Students[i].Number = i + 1;
            }

            classList.Save();

            StudentsCollectionView.ItemsSource = null;
            StudentsCollectionView.ItemsSource = classList.Students;
        }
    }
}