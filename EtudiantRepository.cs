using System;
using System.Collections.Generic;
using MySqlConnector;
 
namespace MyWpfApp
{

    public class Etudiant
    {
        public string Matricule { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string CodeNiveau { get; set; } = string.Empty;
        public string Statut { get; set; } = string.Empty; // Calculated automatically: "Passant" or "Redoublant"
    }
 

    public class EtudiantRepository
    {
        /// <summary>
        /// Fetches student enrollment for a specific academic year and automatically computes Passant / Redoublant status.
        /// </summary>
        public List<Etudiant> GetByAnnee(int selectedAnnee)
        {
            var list = new List<Etudiant>();
 
            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                
                // Subquery checks if the student was registered in the same level during any year prior to selectedAnnee
                string sql = @"
                    SELECT 
                        e.matricule, 
                        e.nom, 
                        e.prenom, 
                        e.adresse,
                        IFNULL(a.code_niveau, '') AS code_niveau,
                        CASE 
                            WHEN EXISTS (
                                SELECT 1 FROM appartenir prev 
                                WHERE prev.matricule = e.matricule 
                                  AND prev.code_niveau = a.code_niveau 
                                  AND prev.annee < a.annee
                            ) THEN 'Redoublant'
                            ELSE 'Passant'
                        END AS statut
                    FROM etudiant e
                    INNER JOIN appartenir a ON e.matricule = a.matricule
                    WHERE a.annee = @selectedAnnee";
 
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@selectedAnnee", selectedAnnee);
 
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Etudiant
                            {
                                Matricule = reader.GetString("matricule"),
                                Nom = reader.GetString("nom"),
                                Prenom = reader.GetString("prenom"),
                                Adresse = reader.IsDBNull(reader.GetOrdinal("adresse")) ? "" : reader.GetString("adresse"),
                                CodeNiveau = reader.GetString("code_niveau"),
                                Statut = reader.GetString("statut")
                            });
                        }
                    }
                }
            }
            return list;
        }
 
        /// <summary>
        /// Inserts or updates both student personal details and enrollment for the target year using a database transaction.
        /// </summary>
        public bool AddOrEnroll(Etudiant etudiant, int annee)
        {
            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert or update student personal info
                        string sqlEtudiant = @"
                            INSERT INTO etudiant (matricule, nom, prenom, adresse) 
                            VALUES (@mat, @nom, @prenom, @adresse)
                            ON DUPLICATE KEY UPDATE nom = @nom, prenom = @prenom, adresse = @adresse";
 
                        using (var cmd1 = new MySqlCommand(sqlEtudiant, conn, transaction))
                        {
                            cmd1.Parameters.AddWithValue("@mat", etudiant.Matricule);
                            cmd1.Parameters.AddWithValue("@nom", etudiant.Nom);
                            cmd1.Parameters.AddWithValue("@prenom", etudiant.Prenom);
                            cmd1.Parameters.AddWithValue("@adresse", etudiant.Adresse);
                            cmd1.ExecuteNonQuery();
                        }
 
                        // 2. Insert or update enrollment entry in `appartenir`
                        string sqlAppartenir = @"
                            INSERT INTO appartenir (matricule, annee, code_niveau) 
                            VALUES (@mat, @annee, @niveau)
                            ON DUPLICATE KEY UPDATE code_niveau = @niveau";
 
                        using (var cmd2 = new MySqlCommand(sqlAppartenir, conn, transaction))
                        {
                            cmd2.Parameters.AddWithValue("@mat", etudiant.Matricule);
                            cmd2.Parameters.AddWithValue("@annee", annee);
                            cmd2.Parameters.AddWithValue("@niveau", etudiant.CodeNiveau);
                            cmd2.ExecuteNonQuery();
                        }
 
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
 
        /// <summary>
        /// Removes enrollment for a student for the selected academic year.
        /// </summary>
        public bool DeleteEnrollment(string matricule, int annee)
        {
            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM appartenir WHERE matricule = @mat AND annee = @annee";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mat", matricule);
                    cmd.Parameters.AddWithValue("@annee", annee);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        /// <summary>
        /// Fetches all students registered in the database for dropdown population.
        /// </summary>
        public List<Etudiant> GetAll()
        {
            var list = new List<Etudiant>();

            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = "SELECT matricule, nom, prenom, adresse FROM etudiant ORDER BY nom ASC, prenom ASC";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Etudiant
                        {
                            Matricule = reader.GetString("matricule"),
                            Nom = reader.GetString("nom"),
                            Prenom = reader.GetString("prenom"),
                            Adresse = reader.IsDBNull(reader.GetOrdinal("adresse")) ? "" : reader.GetString("adresse")
                        });
                    }
                }
            }

            return list;
        }
    }
}
