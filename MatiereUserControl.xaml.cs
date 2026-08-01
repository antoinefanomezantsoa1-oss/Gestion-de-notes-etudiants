using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MyWpfApp
{
    public partial class MatiereUserControl : UserControl
    {
        private readonly MatiereRepository _repository = new MatiereRepository();
        private bool _isEditMode = false;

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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string code = TxtCode.Text.Trim();
                string libelle = TxtLibelle.Text.Trim();

                if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(libelle))
                {
                    MessageBox.Show("Le code et le libellé sont obligatoires.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int.TryParse(TxtCoeff.Text.Trim(), out int coeff);

                var matiere = new Matiere
                {
                    CodeMatiere = code,
                    Libelle = libelle,
                    Coeff = coeff,
                    IdSemestre = TxtSemestre.Text.Trim()
                };

                if (_isEditMode)
                {
                    _repository.Update(matiere);
                    MessageBox.Show("Matière modifiée avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _repository.Add(matiere);
                    MessageBox.Show("Matière ajoutée avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgvMatieres.SelectedItem is Matiere selected)
            {
                if (MessageBox.Show($"Voulez-vous vraiment supprimer la matière '{selected.Libelle}' ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _repository.Delete(selected.CodeMatiere);
                    LoadData();
                    ClearForm();
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une matière dans le tableau à supprimer.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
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
                TxtSemestre.Text = selected.IdSemestre ?? "";

                // Lock Primary Key in edit mode to prevent key conflicts
                TxtCode.IsReadOnly = true;
                _isEditMode = true;

                BtnSave.Content = "💾 Enregistrer les modifications";
                BtnSave.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B"));
            }
        }

        private void ClearForm()
        {
            TxtCode.Clear();
            TxtLibelle.Clear();
            TxtCoeff.Clear();
            TxtSemestre.Clear();

            TxtCode.IsReadOnly = false;
            _isEditMode = false;

            BtnSave.Content = "➕ Ajouter la matière";
            BtnSave.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2563EB"));

            DgvMatieres.UnselectAll();
        }
    }
}