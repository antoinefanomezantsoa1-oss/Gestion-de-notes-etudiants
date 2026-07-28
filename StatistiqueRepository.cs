using System;
using System.Collections.Generic;
using MySqlConnector;

namespace MyWpfApp
{
    public class MatiereStat
    {
        public string CodeMatiere { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public double Moyenne { get; set; }
        public double NoteMin { get; set; }
        public double NoteMax { get; set; }
        public double TauxReussite { get; set; }
    }

    public class StatistiqueRepository
    {
        public struct SummaryResult
        {
            public int TotalInscrits { get; set; }
            public double MoyenneGenerale { get; set; }
        }

        public SummaryResult GetSummary(string codeNiveau, int annee)
        {
            var res = new SummaryResult();

            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();

                bool filterNiveau = !string.IsNullOrWhiteSpace(codeNiveau) && !codeNiveau.Equals("Tous", StringComparison.OrdinalIgnoreCase);

                // 1. Total Inscrits for the selected year
                string sqlInscrits = "SELECT COUNT(DISTINCT matricule) FROM appartenir WHERE annee = @annee";
                if (filterNiveau) sqlInscrits += " AND code_niveau = @niveau";

                using (var cmd = new MySqlCommand(sqlInscrits, conn))
                {
                    cmd.Parameters.AddWithValue("@annee", annee);
                    if (filterNiveau) cmd.Parameters.AddWithValue("@niveau", codeNiveau);
                    res.TotalInscrits = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                }

                // 2. Moyenne Générale for the selected year
                string sqlMoyenne = @"
                    SELECT IFNULL(AVG(ev.note), 0.0)
                    FROM evaluer ev
                    INNER JOIN appartenir a ON ev.matricule = a.matricule AND ev.annee = a.annee
                    WHERE a.annee = @annee";

                if (filterNiveau) sqlMoyenne += " AND a.code_niveau = @niveau";

                using (var cmd = new MySqlCommand(sqlMoyenne, conn))
                {
                    cmd.Parameters.AddWithValue("@annee", annee);
                    if (filterNiveau) cmd.Parameters.AddWithValue("@niveau", codeNiveau);
                    res.MoyenneGenerale = Math.Round(Convert.ToDouble(cmd.ExecuteScalar() ?? 0.0), 2);
                }
            }

            return res;
        }

        public List<MatiereStat> GetMatiereStats(string codeNiveau, int annee)
        {
            var list = new List<MatiereStat>();

            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();

                bool filterNiveau = !string.IsNullOrWhiteSpace(codeNiveau) && !codeNiveau.Equals("Tous", StringComparison.OrdinalIgnoreCase);

                string sql = @"
                    SELECT 
                        m.code_matiere,
                        m.libelle,
                        IFNULL(AVG(ev.note), 0.0) AS moyenne,
                        IFNULL(MIN(ev.note), 0.0) AS note_min,
                        IFNULL(MAX(ev.note), 0.0) AS note_max,
                        IFNULL(SUM(CASE WHEN ev.note >= 10 THEN 1 ELSE 0 END) * 100.0 / NULLIF(COUNT(ev.note), 0), 0.0) AS taux_reussite
                    FROM matiere m
                    INNER JOIN evaluer ev ON m.code_matiere = ev.code_matiere
                    INNER JOIN appartenir a ON ev.matricule = a.matricule AND ev.annee = a.annee
                    WHERE a.annee = @annee";

                if (filterNiveau) sql += " AND a.code_niveau = @niveau";

                sql += " GROUP BY m.code_matiere, m.libelle";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@annee", annee);
                    if (filterNiveau) cmd.Parameters.AddWithValue("@niveau", codeNiveau);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new MatiereStat
                            {
                                CodeMatiere = reader.GetString("code_matiere"),
                                Libelle = reader.GetString("libelle"),
                                Moyenne = Math.Round(Convert.ToDouble(reader.GetDecimal("moyenne")), 2),
                                NoteMin = Math.Round(Convert.ToDouble(reader.GetDecimal("note_min")), 2),
                                NoteMax = Math.Round(Convert.ToDouble(reader.GetDecimal("note_max")), 2),
                                TauxReussite = Math.Round(Convert.ToDouble(reader.GetDecimal("taux_reussite")), 1)
                            });
                        }
                    }
                }
            }

            return list;
        }
    }
}