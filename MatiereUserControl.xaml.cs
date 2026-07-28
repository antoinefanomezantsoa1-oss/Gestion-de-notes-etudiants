using System;
using System.Windows;
using System.Windows.Controls;

namespace MyWpfApp
{
    public partial class MatiereUserControl : UserControl
    {
        private readonly MatiereRepository _repository = new MatiereRepository();

        public MatiereUserControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DgvMatieres.ItemsSource = _repository.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgvMatieres.SelectedItem is Matiere selected)
            {
                if (MessageBox.Show("Voulez-vous supprimer cette matière ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _repository.Delete(selected.CodeMatiere);
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void DgvMatieres_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgvMatieres.SelectedItem is Matiere selected)
            {
                TxtCode.Text = selected.CodeMatiere;
                TxtLibelle.Text = selected.Libelle;
                TxtCoeff.Text = selected.Coeff.ToString();
                TxtSemestre.Text = selected.IdSemestre ?? ""; // Populates semester in form on row click
            }
        }

        private void SaveData()
        {
            try
            {
                int.TryParse(TxtCoeff.Text.Trim(), out int coeff);

                var matiere = new Matiere
                {
                    CodeMatiere = TxtCode.Text.Trim(),
                    Libelle = TxtLibelle.Text.Trim(),
                    Coeff = coeff,
                    IdSemestre = TxtSemestre.Text.Trim() // Saves semester back to database
                };

                _repository.Add(matiere);
                MessageBox.Show("Opération réussie !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            TxtCode.Clear();
            TxtLibelle.Clear();
            TxtCoeff.Clear();
            TxtSemestre.Clear();
            DgvMatieres.UnselectAll();
        }
    }
}