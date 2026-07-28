using System;
using System.Collections.Generic;
using MySqlConnector;

namespace MyWpfApp
{
    public class Evaluer
    {
        public string Matricule { get; set; } = string.Empty;
        public string CodeMatiere { get; set; } = string.Empty;
        public int Annee { get; set; }
        public double Note { get; set; }
    }

    public class EvaluerRepository
    {
        /// <summary>
        /// Fetches all grades/evaluations recorded in the database.
        /// </summary>
        public List<Evaluer> GetAll()
        {
            var list = new List<Evaluer>();

            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = "SELECT matricule, code_matiere, annee, note FROM evaluer ORDER BY annee DESC, matricule ASC";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Evaluer
                        {
                            Matricule = reader.GetString("matricule"),
                            CodeMatiere = reader.GetString("code_matiere"),
                            Annee = reader.GetInt32("annee"),
                            Note = reader.GetDouble("note")
                        });
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// Inserts or updates a grade record in the `evaluer` table.
        /// </summary>
        public bool SaveOrUpdate(string matricule, string codeMatiere, int annee, double note)
        {
            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO evaluer (matricule, code_matiere, annee, note) 
                    VALUES (@mat, @code, @annee, @note)
                    ON DUPLICATE KEY UPDATE note = @note";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mat", matricule);
                    cmd.Parameters.AddWithValue("@code", codeMatiere);
                    cmd.Parameters.AddWithValue("@annee", annee);
                    cmd.Parameters.AddWithValue("@note", note);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Deletes a specific grade entry based on matricule, code matiere, and year.
        /// </summary>
        public bool Delete(string matricule, string codeMatiere, int annee)
        {
            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM evaluer WHERE matricule = @mat AND code_matiere = @code AND annee = @annee";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mat", matricule);
                    cmd.Parameters.AddWithValue("@code", codeMatiere);
                    cmd.Parameters.AddWithValue("@annee", annee);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}