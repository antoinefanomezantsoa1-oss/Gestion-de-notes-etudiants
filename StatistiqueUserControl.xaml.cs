using System;
using System.Windows;
using System.Windows.Controls;

namespace MyWpfApp
{
    public partial class StatistiqueUserControl : UserControl
    {
        private StatistiqueRepository repository;

        public StatistiqueUserControl()
        {
            InitializeComponent();
            repository = new StatistiqueRepository();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadStats();
        }

        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                string niveau = (CmbNiveau.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Tous";

                if (!int.TryParse(CmbAnnee.Text.Trim(), out int selectedAnnee))
                {
                    selectedAnnee = 2026;
                    CmbAnnee.Text = "2026";
                }

                var summary = repository.GetSummary(niveau, selectedAnnee);
                LblInscritsVal.Text = summary.TotalInscrits.ToString();
                LblMoyenneVal.Text = $"{summary.MoyenneGenerale:F2} / 20";

                DgvMatiereStats.ItemsSource = repository.GetMatiereStats(niveau, selectedAnnee);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}