using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MySqlConnector;

namespace MyWpfApp
{
    public partial class ResultatUserControl : UserControl
    {
        private bool _isInitializing = true;

        public ResultatUserControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _isInitializing = true;
            ChargerAnneeEtNiveaux();
            _isInitializing = false;
            ChargerListeEtudiants();
        }

        private void ChargerAnneeEtNiveaux()
        {
            try
            {
                using var conn = DbConnect.GetConnection();
                conn.Open();

                // Load Academic Years
                string sqlAnnee = "SELECT DISTINCT annee FROM appartenir ORDER BY annee DESC";
                using var cmdAnnee = new MySqlCommand(sqlAnnee, conn);
                using var drAnnee = cmdAnnee.ExecuteReader();
                CmbAnnee.Items.Clear();
                CmbAnnee.Items.Add("Toutes");
                while (drAnnee.Read())
                {
                    CmbAnnee.Items.Add(drAnnee["annee"].ToString());
                }
                CmbAnnee.SelectedIndex = 0;
                drAnnee.Close();

                // Load Levels
                string sqlNiveau = "SELECT code_niveau, libelle FROM NIVEAU";
                MySqlDataAdapter daNiveau = new MySqlDataAdapter(sqlNiveau, conn);
                DataTable dtNiveau = new DataTable();
                daNiveau.Fill(dtNiveau);

                DataRow row = dtNiveau.NewRow();
                row["code_niveau"] = "ALL";
                row["libelle"] = "Tous les niveaux";
                dtNiveau.Rows.InsertAt(row, 0);

                CmbNiveau.ItemsSource = dtNiveau.DefaultView;
                CmbNiveau.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de chargement des filtres : " + ex.Message);
            }
        }

        private void ChargerListeEtudiants()
        {
            if (_isInitializing) return;

            try
            {
                using var conn = DbConnect.GetConnection();
                string sql = @"SELECT DISTINCT e.matricule, CONCAT(e.matricule, ' - ', e.nom, ' ', e.prenom) as info_complet 
                               FROM ETUDIANT e
                               JOIN appartenir a ON e.matricule = a.matricule
                               WHERE 1=1";

                if (CmbAnnee.SelectedIndex > 0 && CmbAnnee.SelectedItem != null)
                {
                    sql += " AND a.annee = " + CmbAnnee.SelectedItem.ToString();
                }

                if (CmbNiveau.SelectedValue != null && CmbNiveau.SelectedValue.ToString() != "ALL")
                {
                    sql += $" AND a.code_niveau = '{CmbNiveau.SelectedValue}'";
                }

                sql += " ORDER BY e.nom, e.prenom";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                CmbEtudiant.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement étudiants : " + ex.Message);
            }
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ChargerListeEtudiants();
        }

        private void CmbEtudiant_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbEtudiant.SelectedValue != null)
            {
                TxtMatricule.Text = CmbEtudiant.SelectedValue.ToString();
            }
        }

        private void BtnRechercher_Click(object sender, RoutedEventArgs e)
        {
            string mat = TxtMatricule.Text.Trim();
            if (string.IsNullOrEmpty(mat))
            {
                MessageBox.Show("Veuillez saisir un matricule ou sélectionner un étudiant.", "Champ vide", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CalculerEtAfficherResultat(mat);
        }

        private void CalculerEtAfficherResultat(string mat)
        {
            try
            {
                using var conn = DbConnect.GetConnection();
                conn.Open();

                // 1. Fetch Student Info
                string sqlInfo = @"SELECT e.nom, e.prenom, n.libelle as nom_niveau, a.annee, a.code_niveau 
                                  FROM ETUDIANT e 
                                  JOIN appartenir a ON e.matricule = a.matricule 
                                  JOIN NIVEAU n ON a.code_niveau = n.code_niveau 
                                  WHERE e.matricule = @mat";

                if (CmbAnnee.SelectedIndex > 0 && CmbAnnee.SelectedItem != null)
                {
                    sqlInfo += " AND a.annee = @anneeFiltre";
                }

                sqlInfo += " ORDER BY a.annee DESC LIMIT 1";

                MySqlCommand cmd = new MySqlCommand(sqlInfo, conn);
                cmd.Parameters.AddWithValue("@mat", mat);
                if (CmbAnnee.SelectedIndex > 0 && CmbAnnee.SelectedItem != null)
                {
                    cmd.Parameters.AddWithValue("@anneeFiltre", Convert.ToInt32(CmbAnnee.SelectedItem));
                }

                using MySqlDataReader dr = cmd.ExecuteReader();

                if (!dr.Read())
                {
                    MessageBox.Show("Aucun étudiant trouvé avec ce matricule pour les critères choisis.", "Introuvable", MessageBoxButton.OK, MessageBoxImage.Information);
                    BorderResultat.Visibility = Visibility.Collapsed;
                    return;
                }

                LblMatricule.Text = "Matricule : " + mat;
                LblNom.Text = "Nom : " + dr["nom"].ToString();
                LblPrenom.Text = "Prénom : " + dr["prenom"].ToString();
                LblNiveau.Text = "Niveau : " + dr["nom_niveau"].ToString();
                LblAnnee.Text = "Année Académique : " + dr["annee"].ToString();

                string codeNiveau = dr["code_niveau"].ToString()!;
                int annee = Convert.ToInt32(dr["annee"]);
                dr.Close();

                // 2. Count Total Required Subjects vs Evaluated Subjects
                string sqlTotalMat = @"SELECT COUNT(*) FROM MATIERE m
                                       JOIN SEMESTRE s ON m.id_semestre = s.id_semestre
                                       WHERE s.code_niveau = @niv";
                MySqlCommand cmdTotalMat = new MySqlCommand(sqlTotalMat, conn);
                cmdTotalMat.Parameters.AddWithValue("@niv", codeNiveau);
                int totalMatieres = Convert.ToInt32(cmdTotalMat.ExecuteScalar());

                string sqlEvalMat = @"SELECT COUNT(DISTINCT code_matiere) FROM evaluer 
                                      WHERE matricule = @mat AND annee = @an";
                MySqlCommand cmdEvalMat = new MySqlCommand(sqlEvalMat, conn);
                cmdEvalMat.Parameters.AddWithValue("@mat", mat);
                cmdEvalMat.Parameters.AddWithValue("@an", annee);
                int matieresEvaluees = Convert.ToInt32(cmdEvalMat.ExecuteScalar());

                LblStatutNotes.Text = $"Matières évaluées : {matieresEvaluees} / {totalMatieres}";

                // 3. Handle Incomplete Evaluation Case
                bool isIncomplete = matieresEvaluees < totalMatieres;

                if (isIncomplete)
                {
                    BorderWarning.Visibility = Visibility.Visible;
                    LblWarningText.Text = $"⚠️ Note incomplète ({matieresEvaluees}/{totalMatieres} matières requises). Le résultat final ne peut pas être déterminé.";
                    LblMoyenne.Text = "--.--";
                    LblDecision.Text = "INCOMPLET";
                    BorderDecision.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B")); // Amber/Orange
                    BorderResultat.Visibility = Visibility.Visible;
                    return;
                }

                // 4. Calculate GPA & Pass/Fail Decision
                BorderWarning.Visibility = Visibility.Collapsed;

                string sqlMoy = @"SELECT SUM(ev.note * m.coeff) / SUM(m.coeff) as moyenne 
                                 FROM evaluer ev 
                                 JOIN MATIERE m ON ev.code_matiere = m.code_matiere 
                                 WHERE ev.matricule = @mat AND ev.annee = @an";

                MySqlCommand cmdMoy = new MySqlCommand(sqlMoy, conn);
                cmdMoy.Parameters.AddWithValue("@mat", mat);
                cmdMoy.Parameters.AddWithValue("@an", annee);
                object resMoy = cmdMoy.ExecuteScalar();

                double moyenne = (resMoy != DBNull.Value) ? Convert.ToDouble(resMoy) : 0;
                LblMoyenne.Text = moyenne.ToString("N2");

                if (moyenne >= 10.00)
                {
                    LblDecision.Text = "ADMIS";
                    BorderDecision.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981")); // Green
                }
                else
                {
                    LblDecision.Text = "REDOUBLE";
                    BorderDecision.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444")); // Red
                }

                BorderResultat.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du calcul des résultats : " + ex.Message);
            }
        }
    }
}