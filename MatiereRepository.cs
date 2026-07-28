using System;
using System.Collections.Generic;
using MySqlConnector;

namespace MyWpfApp
{
    // Simple class representing a Matière object
    public class Matiere
    {
        public string CodeMatiere { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public int Coeff { get; set; }
        public string IdSemestre { get; set; } = string.Empty;
    }

    public class MatiereRepository
    {
        // 1. READ ALL (GetAll)
        public List<Matiere> GetAll()
        {
            List<Matiere> matieres = new List<Matiere>();

            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = "SELECT code_matiere, libelle, coeff, id_semestre FROM MATIERE";
                
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        matieres.Add(new Matiere
                        {
                            CodeMatiere = reader.GetString("code_matiere"),
                            Libelle = reader.GetString("libelle") ?? "",
                            Coeff = reader.GetInt32("coeff"),
                            IdSemestre = reader.IsDBNull(reader.GetOrdinal("id_semestre")) 
                                         ? string.Empty 
                                         : reader.GetString("id_semestre")
                        });
                    }
                }
            }
            return matieres;
        }

        // 2. CREATE (Add)
        public bool Add(Matiere m)
        {
            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO MATIERE (code_matiere, libelle, coeff, id_semestre) " +
                             "VALUES (@code, @libelle, @coeff, @semestre)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@code", m.CodeMatiere);
                    cmd.Parameters.AddWithValue("@libelle", m.Libelle);
                    cmd.Parameters.AddWithValue("@coeff", m.Coeff);
                    cmd.Parameters.AddWithValue("@semestre", string.IsNullOrEmpty(m.IdSemestre) ? DBNull.Value : m.IdSemestre);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 3. UPDATE
        public bool Update(Matiere m)
        {
            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE MATIERE SET libelle = @libelle, coeff = @coeff, id_semestre = @semestre " +
                             "WHERE code_matiere = @code";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@code", m.CodeMatiere);
                    cmd.Parameters.AddWithValue("@libelle", m.Libelle);
                    cmd.Parameters.AddWithValue("@coeff", m.Coeff);
                    cmd.Parameters.AddWithValue("@semestre", string.IsNullOrEmpty(m.IdSemestre) ? DBNull.Value : m.IdSemestre);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 4. DELETE
        public bool Delete(string codeMatiere)
        {
            using (var conn = DbConnect.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM MATIERE WHERE code_matiere = @code";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@code", codeMatiere);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}