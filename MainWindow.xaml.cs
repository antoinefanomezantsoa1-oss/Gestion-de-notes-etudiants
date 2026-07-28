using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MyWpfApp
{
    public partial class MainWindow : Window
    {
        private readonly Brush activeBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E293B"));
        private readonly Brush activeFg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38BDF8"));
        private readonly Brush inactiveFg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8"));

        public MainWindow()
        {
            InitializeComponent();
            // Default view when the application opens
            NavigateToEtudiants();
        }

        private void BtnEtudiants_Click(object sender, RoutedEventArgs e) => NavigateToEtudiants();
        private void BtnMatieres_Click(object sender, RoutedEventArgs e) => NavigateToMatieres();
        private void BtnNotes_Click(object sender, RoutedEventArgs e) => NavigateToNotes();
        private void BtnStats_Click(object sender, RoutedEventArgs e) => NavigateToStats();

        private void NavigateToEtudiants()
        {
            MainContent.Content = new EtudiantUserControl();
            SetActiveButton(BtnEtudiants);
        }

        private void NavigateToMatieres()
        {
            MainContent.Content = new MatiereUserControl();
            SetActiveButton(BtnMatieres);
        }

        private void NavigateToNotes()
        {
            MainContent.Content = new NoteUserControl();
            SetActiveButton(BtnNotes);
        }

        private void NavigateToStats()
        {
            MainContent.Content = new StatistiqueUserControl();
            SetActiveButton(BtnStats);
        }

        private void SetActiveButton(Button activeBtn)
        {
            // Reset all buttons to inactive visual state
            BtnEtudiants.Background = Brushes.Transparent;
            BtnEtudiants.Foreground = inactiveFg;
            BtnEtudiants.FontWeight = FontWeights.Medium;

            BtnMatieres.Background = Brushes.Transparent;
            BtnMatieres.Foreground = inactiveFg;
            BtnMatieres.FontWeight = FontWeights.Medium;

            BtnNotes.Background = Brushes.Transparent;
            BtnNotes.Foreground = inactiveFg;
            BtnNotes.FontWeight = FontWeights.Medium;

            BtnStats.Background = Brushes.Transparent;
            BtnStats.Foreground = inactiveFg;
            BtnStats.FontWeight = FontWeights.Medium;

            // Highlight the clicked active button
            activeBtn.Background = activeBg;
            activeBtn.Foreground = activeFg;
            activeBtn.FontWeight = FontWeights.SemiBold;
        }
    }
}