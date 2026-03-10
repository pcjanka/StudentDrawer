using DrawingANumber.Models;

namespace DrawingANumber.Views
{
    public partial class ClassesPage : ContentPage
    {
        AllClasses classes;

        public ClassesPage()
        {
            InitializeComponent();
            classes = new AllClasses();
            BindingContext = classes;
        }

        private async void AddClass_Clicked(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync(
                "Nowa klasa",
                "Podaj nazwę klasy:"
            );

            if (string.IsNullOrWhiteSpace(name))
                return;

            classes.AddClass(name);
        }

        private async void Class_Selected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0)
                return;

            var selected = (ClassList)e.CurrentSelection[0];

            await Navigation.PushAsync(new StudentsPage(selected, classes.LuckyNumber));
        }

        private async void Lucky_Clicked(object sender, EventArgs e)
        {
            var number = classes.DrawLuckyNumber();

            if (number == null)
            {
                LuckyNumberLabel.Text = "Brak uczniów w klasach.";
                return;
            }

            LuckyNumberLabel.Text = $"Szczęśliwy numerek: {number}";
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            ClassesCollection.SelectedItem = null;
        }
    }
}
