namespace AnimalMatchingGame
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void PlayAgainButton_Clicked(object sender, EventArgs e)
        {
            AnimalButtons.IsVisible = true;
            PlayAgainButton.IsVisible = false;

            List<string> animalEmoji = ["🐵", "🐵", "🐷", "🐷", "🐻", "🐻", "🐰", "🐰", "🦒", "🦒", "🐸", "🐸", "🐔", "🐔", "🦄", "🦄"];

            foreach (var button in AnimalButtons.Children.OfType<Button>())
            {
                // each button that enters the loop is given a random number between 0 and the amount of characters in List animalEmoji
                int index = Random.Shared.Next(animalEmoji.Count);
                string selectedEmoji = animalEmoji[index];
                button.Text = selectedEmoji;
                animalEmoji.RemoveAt(index);
            }
        }

        private void Button_Clicked(object sender, EventArgs e)
        {

        }
    }
}
