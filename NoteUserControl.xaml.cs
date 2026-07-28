using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MyWpfApp
{
    public partial class NoteUserControl : UserControl
    {
        private readonly MatiereRepository _matiereRepo = new MatiereRepository();
        private readonly EvaluerRepository _evaluerRepo = new EvaluerRepository();
        
        // Local list storing all matieres to allow fast filtering by semester
        private List<Matiere> _allMatieres = new List<Matiere>();

        public NoteUserControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDropdowns();
            LoadData();
        }

        private void LoadDropdowns()
        {
            try
            {
                CmbNiveau.ItemsSource = new List<string> { "L1", "L2", "L3", "M1", "M2" };

                // Store full list from database
                _allMatieres = _matiereRepo.GetAll() ?? new List<Matiere>();
                
                CmbMatiere.DisplayMemberPath = "Libelle";
                CmbMatiere.SelectedValuePath = "CodeMatiere";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                if (DgvEvaluer != null)
                {
                    DgvEvaluer.ItemsSource = _evaluerRepo.GetAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbNiveau_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbNiveau.SelectedItem is string selectedNiveau)
            {
                switch (selectedNiveau)
                {
                    case "L1": CmbSemestre.ItemsSource = new List<string> { "S1", "S2" }; break;
                    case "L2": CmbSemestre.ItemsSource = new List<string> { "S3", "S4" }; break;
                    case "L3": CmbSemestre.ItemsSource = new List<string> { "S5", "S6" }; break;
                    case "M1": CmbSemestre.ItemsSource = new List<string> { "S7", "S8" }; break;
                    case "M2": CmbSemestre.ItemsSource = new List<string> { "S9", "S10" }; break;
                    default: CmbSemestre.ItemsSource = null; break;
                }

                if (CmbSemestre.Items.Count > 0) CmbSemestre.SelectedIndex = 0;
            }
        }

        // Filters Matières using IdSemestre
        private void CmbSemestre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbSemestre.SelectedItem is string selectedSemestre)
            {
                var filtered = _allMatieres
                    .Where(m => string.Equals(m.IdSemestre, selectedSemestre, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                CmbMatiere.ItemsSource = filtered;
            }
            else
            {
                CmbMatiere.ItemsSource = null;
            }
        }

        private void DgvEvaluer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgvEvaluer.SelectedItem is Evaluer selected)
            {
                TxtMatricule.Text = selected.Matricule;
                CmbMatiere.SelectedValue = selected.CodeMatiere;
                TxtAnnee.Text = selected.Annee.ToString();
                TxtNote.Text = selected.Note.ToString();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string matricule = TxtMatricule.Text.Trim();
                if (string.IsNullOrEmpty(matricule) || CmbMatiere.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez saisir le matricule et choisir une matière.", "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string codeMatiere = CmbMatiere.SelectedValue.ToString() ?? "";
                int.TryParse(TxtAnnee.Text.Trim(), out int annee);
                double.TryParse(TxtNote.Text.Trim(), out double note);

                _evaluerRepo.SaveOrUpdate(matricule, codeMatiere, annee, note);

                MessageBox.Show("Enregistré avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);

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
            if (DgvEvaluer?.SelectedItem is Evaluer selected)
            {
                if (MessageBox.Show("Voulez-vous supprimer cette note ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _evaluerRepo.Delete(selected.Matricule, selected.CodeMatiere, selected.Annee);
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void ClearForm()
        {
            CmbNiveau.SelectedIndex = -1;
            CmbSemestre.ItemsSource = null;
            CmbMatiere.ItemsSource = null;
            TxtMatricule.Clear();
            TxtAnnee.Clear();
            TxtNote.Clear();
            if (DgvEvaluer != null) DgvEvaluer.UnselectAll();
        }
    }
}