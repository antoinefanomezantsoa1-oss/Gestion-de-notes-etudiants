using System;
using System.Data;
using System.Windows;
using Microsoft.Win32;
using MySqlConnector;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MyWpfApp
{
    public partial class ReleveWindow : Window
    {
        private readonly string matricule;
        private readonly string nom;
        private readonly string prenom;
        private readonly string niveau;
        private readonly string annee;

        private DataTable? dtReleve;
        private double totalPoints = 0;
        private double moyenne = 0;

        public ReleveWindow(string matricule, string nom, string prenom, string niveau, string annee)
        {
            InitializeComponent();
            QuestPDF.Settings.License = LicenseType.Community;

            this.matricule = matricule;
            this.nom = nom;
            this.prenom = prenom;
            this.niveau = niveau;
            this.annee = annee;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtNom.Text = $"Nom : {nom}";
            txtPrenom.Text = $"Prénom : {prenom}";
            txtMatricule.Text = $"Matricule : {matricule}";
            txtNiveau.Text = $"Classe : {niveau}";
            txtAnnee.Text = $"Année Scolaire : {annee}";

            ChargerReleve(matricule, annee);
        }

        private void ChargerReleve(string mat, string targetAnnee)
        {
            using var connection = DbConnect.GetConnection();
            connection.Open();

            // Adapted query filtering by ev.annee[cite: 4]
            string query = @"
                SELECT m.libelle AS Matiere,
                       m.coeff AS Coefficient,
                       ev.note * m.coeff AS Note,
                       s.id_semestre AS Semestre
                FROM evaluer ev
                JOIN MATIERE m ON ev.code_matiere = m.code_matiere
                JOIN SEMESTRE s ON m.id_semestre = s.id_semestre
                WHERE ev.matricule = @matricule AND ev.annee = @annee
                ORDER BY s.id_semestre, m.libelle";

            using var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@matricule", mat);
            cmd.Parameters.AddWithValue("@annee", targetAnnee);

            using var adapter = new MySqlDataAdapter(cmd);
            dtReleve = new DataTable();
            adapter.Fill(dtReleve);

            dtReleve.Columns.Add("Bareme", typeof(string));
            foreach (DataRow row in dtReleve.Rows)
            {
                if (int.TryParse(row["Coefficient"]?.ToString(), out int coeff))
                    row["Bareme"] = $"/{coeff * 20}";
                else
                    row["Bareme"] = "/20";
            }

            dgReleve.ItemsSource = dtReleve.DefaultView;

            totalPoints = 0;
            double sommeCoeff = 0;

            foreach (DataRow row in dtReleve.Rows)
            {
                if (double.TryParse(row["Note"]?.ToString(), out double note) &&
                    double.TryParse(row["Coefficient"]?.ToString(), out double coeff))
                {
                    totalPoints += note;
                    sommeCoeff += coeff;
                }
            }

            moyenne = sommeCoeff > 0 ? (totalPoints / sommeCoeff) : 0;
            txtTotal.Text = $"Total : {totalPoints:F2} pts";
            txtMoyenne.Text = sommeCoeff > 0 ? $"Moyenne : {moyenne:F2} / 20" : "N/A";
        }

        private void BtnDownload_Click(object sender, RoutedEventArgs e)
        {
            if (dtReleve == null || dtReleve.Rows.Count == 0) return;

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Fichier PDF (*.pdf)|*.pdf",
                FileName = $"Releve_{nom}_{prenom}_{annee}.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                GenererPDF(saveFileDialog.FileName);
                MessageBox.Show("Le relevé de notes a été téléchargé avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void GenererPDF(string filePath)
        {
            if (dtReleve == null) return;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("RÉPUBLIQUE DE MADAGASCAR").Bold().FontSize(12).AlignCenter();
                        col.Item().Text("MINISTÈRE DE L'ENSEIGNEMENT SUPÉRIEUR").FontSize(9).AlignCenter();
                        col.Item().PaddingBottom(15).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        col.Item().Text("RELEVÉ DE NOTES").Bold().FontSize(20).FontColor("#2563EB").AlignCenter();
                        col.Item().PaddingBottom(15);
                    });

                    page.Content().Column(col =>
                    {
                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Nom : {nom}").Bold();
                                c.Item().Text($"Prénom : {prenom}");
                                c.Item().Text($"Matricule : {matricule}").FontSize(10).FontColor(Colors.Grey.Darken1);
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().AlignRight().Text($"Classe : {niveau}").Bold();
                                c.Item().AlignRight().Text($"Année Scolaire : {annee}");
                            });
                        });

                        col.Item().PaddingBottom(20);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#2563EB").Padding(5).Text("Semestre").Bold().FontColor(Colors.White);
                                header.Cell().Background("#2563EB").Padding(5).Text("Matière").Bold().FontColor(Colors.White);
                                header.Cell().Background("#2563EB").Padding(5).Text("Coeff").Bold().FontColor(Colors.White);
                                header.Cell().Background("#2563EB").Padding(5).Text("Note").Bold().FontColor(Colors.White);
                                header.Cell().Background("#2563EB").Padding(5).Text("Barème").Bold().FontColor(Colors.White);
                            });

                            foreach (DataRow row in dtReleve.Rows)
                            {
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(row["Semestre"]?.ToString() ?? "");
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(row["Matiere"]?.ToString() ?? "");
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(row["Coefficient"]?.ToString() ?? "");
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(row["Note"] != DBNull.Value ? Convert.ToDouble(row["Note"]).ToString("F2") : "N/A");
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(row["Bareme"]?.ToString() ?? "");
                            }
                        });

                        col.Item().PaddingBottom(20);

                        col.Item().AlignRight().Column(synth =>
                        {
                            synth.Item().Text($"Total : {totalPoints:F2} ").Bold();
                            synth.Item().Text($"Moyenne : {moyenne:F2} / 20").Bold().FontSize(14).FontColor("#2563EB");
                        });
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().PaddingTop(20).Row(row =>
                        {
                            row.RelativeItem().Text($"Fait le : {DateTime.Now:dd/MM/yyyy}");
                            row.RelativeItem().AlignRight().Column(sig =>
                            {
                                sig.Item().Text("Le Chef d'Établissement").Bold();
                                sig.Item().PaddingTop(40).Text("(Signature & Tampon)").FontSize(9).Italic().FontColor(Colors.Grey.Darken1);
                            });
                        });
                    });
                });
            }).GeneratePdf(filePath);
        }
    }
}