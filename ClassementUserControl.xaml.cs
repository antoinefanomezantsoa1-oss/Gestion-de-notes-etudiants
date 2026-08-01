using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace MyWpfApp
{
    public partial class ClassementUserControl : UserControl
    {
        public ClassementUserControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ChargerNiveau();
                ChargerAnnees();

                if (CmbAnnee.Items.Count > 0)
                {
                    int maxYear = CmbAnnee.Items.Cast<int>().Max();
                    CmbAnnee.SelectedItem = maxYear;
                    ChargerClassement();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur au chargement : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChargerNiveau()
        {
            CmbNiveau.Items.Clear();
            using var connection = DbConnect.GetConnection();
            connection.Open();

            string query = "SELECT code_niveau FROM NIVEAU";
            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                CmbNiveau.Items.Add(reader.GetString(0));
            }
        }

        private void ChargerAnnees()
        {
            CmbAnnee.Items.Clear();
            using var connection = DbConnect.GetConnection();
            connection.Open();

            string query = "SELECT DISTINCT annee FROM appartenir ORDER BY annee DESC";
            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                CmbAnnee.Items.Add(reader.GetInt32(0));
            }
        }

        private void ChargerClassement()
        {
            if (CmbAnnee.SelectedItem == null) return;

            using var connection = DbConnect.GetConnection();
            connection.Open();

            // SQL Query modified to compute a numeric average cleanly
            string query = @"
                SELECT e.matricule, e.nom, e.prenom,
                       CASE 
                         WHEN COUNT(ev.code_matiere) < (
                             SELECT COUNT(*) 
                             FROM MATIERE m 
                             JOIN SEMESTRE s ON m.id_semestre = s.id_semestre 
                             WHERE s.code_niveau = a.code_niveau
                         )
                         THEN NULL
                         ELSE ROUND(SUM(ev.note * m.coeff) / SUM(m.coeff), 2)
                       END AS calc_moyenne
                FROM ETUDIANT e
                JOIN appartenir a ON e.matricule = a.matricule
                LEFT JOIN evaluer ev ON e.matricule = ev.matricule AND ev.annee = a.annee
                LEFT JOIN MATIERE m ON ev.code_matiere = m.code_matiere
                WHERE a.annee = @annee";

            if (CmbNiveau.SelectedItem != null)
            {
                query += " AND a.code_niveau = @niveau";
            }

            query += @"
                GROUP BY e.matricule, e.nom, e.prenom, a.code_niveau
                ORDER BY calc_moyenne DESC;";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@annee", CmbAnnee.SelectedItem);

            if (CmbNiveau.SelectedItem != null)
            {
                command.Parameters.AddWithValue("@niveau", CmbNiveau.SelectedItem.ToString());
            }

            using MySqlDataAdapter adapter = new(command);
            DataTable dt = new();
            adapter.Fill(dt);

            // Add formatted string column safely in C# to prevent XAML crash
            dt.Columns.Add("moyenne", typeof(string));
            dt.Columns.Add("rang", typeof(int));

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dt.Rows[i]["rang"] = i + 1;

                if (dt.Rows[i]["calc_moyenne"] == DBNull.Value)
                {
                    dt.Rows[i]["moyenne"] = "Note manquante";
                }
                else
                {
                    double moy = Convert.ToDouble(dt.Rows[i]["calc_moyenne"]);
                    dt.Rows[i]["moyenne"] = $"{moy:F2} / 20";
                }
            }

            DgvClassement.ItemsSource = dt.DefaultView;
        }

        private void BtnFiltrer_Click(object sender, RoutedEventArgs e)
        {
            ChargerClassement();
        }

        private void VoirReleve_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null && btn.DataContext is DataRowView row)
            {
                string matricule = btn.Tag.ToString()!;
                string nom = row["nom"].ToString()!;
                string prenom = row["prenom"].ToString()!;
                string niveau = CmbNiveau.SelectedItem?.ToString() ?? ""; 
                string annee = CmbAnnee.SelectedItem?.ToString() ?? "";

                var releveWin = new ReleveWindow(matricule, nom, prenom, niveau, annee);
                releveWin.Owner = Window.GetWindow(this);
                releveWin.ShowDialog();
            }
        }
    }
}