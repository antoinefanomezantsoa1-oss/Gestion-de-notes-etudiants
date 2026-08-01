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
        public ResultatUserControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            ChargerListeEtudiants();
        }

        private void ChargerListeEtudiants()
        {
            try
            {
                using var conn = DbConnect.GetConnection();
                string sql = "SELECT matricule, CONCAT(matricule, ' - ', nom, ' ', prenom) as info_complet FROM ETUDIANT";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbEtudiant.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnRechercher_Click(object sender, RoutedEventArgs e)
        {
            if (cmbEtudiant.SelectedValue == null) return;
            string mat = cmbEtudiant.SelectedValue.ToString()!;

            try
            {
                using var conn = DbConnect.GetConnection();
                conn.Open();

                string sqlInfo = @"SELECT e.nom, e.prenom, n.libelle, a.annee, a.code_niveau 
                                  FROM ETUDIANT e 
                                  JOIN appartenir a ON e.matricule = a.matricule 
                                  JOIN NIVEAU n ON a.code_niveau = n.code_niveau 
                                  WHERE e.matricule = @mat";

                MySqlCommand cmd = new MySqlCommand(sqlInfo, conn);
                cmd.Parameters.AddWithValue("@mat", mat);
                using MySqlDataReader dr = cmd.ExecuteReader();

                string codeNiveauSelectionne = "";
                int anneeSelectionnee = 0;

                if (dr.Read())
                {
                    lblMatricule.Text = "Matricule : " + mat;
                    lblNom.Text = "Nom : " + dr["nom"].ToString();
                    lblPrenom.Text = "Prénom : " + dr["prenom"].ToString();
                    lblNiveau.Text = "Niveau : " + dr["libelle"].ToString();
                    lblAnnee.Text = "Année : " + dr["annee"].ToString();
                    codeNiveauSelectionne = dr["code_niveau"].ToString()!;
                    anneeSelectionnee = Convert.ToInt32(dr["annee"]);
                }
                dr.Close();

                // Adapted query filtering by ev.annee[cite: 6]
                string sqlMoy = @"SELECT SUM(ev.note * m.coeff) / SUM(m.coeff) as moyenne 
                                 FROM evaluer ev 
                                 JOIN MATIERE m ON ev.code_matiere = m.code_matiere 
                                 WHERE ev.matricule = @mat AND ev.annee = @annee";

                MySqlCommand cmdMoy = new MySqlCommand(sqlMoy, conn);
                cmdMoy.Parameters.AddWithValue("@mat", mat);
                cmdMoy.Parameters.AddWithValue("@annee", anneeSelectionnee);
                object resMoy = cmdMoy.ExecuteScalar();
                double moyenne = (resMoy != DBNull.Value) ? Convert.ToDouble(resMoy) : 0;

                lblMoyenne.Text = moyenne.ToString("N2");

                if (moyenne >= 10)
                {
                    lblDecision.Text = "ADMIS";
                    borderDecision.Background = Brushes.Green;
                }
                else
                {
                    lblDecision.Text = "REDOUBLE";
                    borderDecision.Background = Brushes.Red;
                }

                string sqlRang = @"
                    SELECT COUNT(*) + 1 as rang FROM (
                        SELECT ev.matricule, SUM(ev.note * m.coeff) / SUM(m.coeff) as moy_etud
                        FROM evaluer ev
                        JOIN MATIERE m ON ev.code_matiere = m.code_matiere
                        JOIN appartenir a ON ev.matricule = a.matricule AND ev.annee = a.annee
                        WHERE a.code_niveau = @niv AND a.annee = @an
                        GROUP BY ev.matricule
                    ) as moyennes_classe WHERE moy_etud > @maMoyenne";

                MySqlCommand cmdRang = new MySqlCommand(sqlRang, conn);
                cmdRang.Parameters.AddWithValue("@niv", codeNiveauSelectionne);
                cmdRang.Parameters.AddWithValue("@an", anneeSelectionnee);
                cmdRang.Parameters.AddWithValue("@maMoyenne", moyenne);
                int rang = Convert.ToInt32(cmdRang.ExecuteScalar());

                string sqlTotal = "SELECT COUNT(*) FROM appartenir WHERE code_niveau=@niv AND annee=@an";
                MySqlCommand cmdTotal = new MySqlCommand(sqlTotal, conn);
                cmdTotal.Parameters.AddWithValue("@niv", codeNiveauSelectionne);
                cmdTotal.Parameters.AddWithValue("@an", anneeSelectionnee);
                int total = Convert.ToInt32(cmdTotal.ExecuteScalar());

                lblClassement.Text = $"Classement : {rang}er / {total} étudiants";
                if (rang > 1) lblClassement.Text = $"Classement : {rang}ème / {total} étudiants";

                borderResultat.Visibility = Visibility.Visible;
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message); }
        }
    }
}