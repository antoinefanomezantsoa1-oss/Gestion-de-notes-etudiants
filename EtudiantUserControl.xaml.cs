using System;
using System.Windows;
using System.Windows.Controls;

namespace MyWpfApp
{
    public partial class EtudiantUserControl : UserControl
    {
        private EtudiantRepository repository;

        public EtudiantUserControl()
        {
            InitializeComponent();
            repository = new EtudiantRepository();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadGrid();
        }

        private int GetSelectedAnnee()
        {
            if (int.TryParse(CmbAnneeFilter.Text.Trim(), out int annee))
                return annee;
            return 2026;
        }

        private void LoadGrid()
        {
            try
            {
                DgvEtudiants.ItemsSource = repository.GetByAnnee(GetSelectedAnnee());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbAnneeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadGrid();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtMatricule.Text) || string.IsNullOrWhiteSpace(TxtNom.Text))
            {
                MessageBox.Show("Veuillez saisir au moins le matricule et le nom.");
                return;
            }

            var etudiant = new Etudiant
            {
                Matricule = TxtMatricule.Text.Trim(),
                Nom = TxtNom.Text.Trim(),
                Prenom = TxtPrenom.Text.Trim(),
                Adresse = TxtAdresse.Text.Trim(),
                CodeNiveau = (CmbNiveau.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "L1"
            };

            if (repository.AddOrEnroll(etudiant, GetSelectedAnnee()))
            {
                MessageBox.Show("Étudiant enregistré/inscrit avec succès !");
                LoadGrid();
                ClearForm();
            }
        }

        private void BtnDeleteEnrollment_Click(object sender, RoutedEventArgs e)
        {
            string mat = TxtMatricule.Text.Trim();
            int annee = GetSelectedAnnee();

            if (string.IsNullOrEmpty(mat))
            {
                MessageBox.Show("Sélectionnez un étudiant.");
                return;
            }

            if (MessageBox.Show($"Désinscrire l'étudiant {mat} pour l'année {annee} ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                if (repository.DeleteEnrollment(mat, annee))
                {
                    MessageBox.Show("Inscription supprimée !");
                    LoadGrid();
                    ClearForm();
                }
            }
        }

        private void DgvEtudiants_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgvEtudiants.SelectedItem is Etudiant selected)
            {
                TxtMatricule.Text = selected.Matricule;
                TxtNom.Text = selected.Nom;
                TxtPrenom.Text = selected.Prenom;
                TxtAdresse.Text = selected.Adresse;

                foreach (ComboBoxItem item in CmbNiveau.Items)
                {
                    if (item.Content.ToString() == selected.CodeNiveau)
                    {
                        CmbNiveau.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            TxtMatricule.Clear();
            TxtNom.Clear();
            TxtPrenom.Clear();
            TxtAdresse.Clear();
            DgvEtudiants.SelectedItem = null;
        }
    }
}