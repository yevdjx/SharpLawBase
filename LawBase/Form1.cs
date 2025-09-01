using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LawBase
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server=.\\SQLEXPRESS;Database=lawss;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void LoadArticles(int lawId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Запрос получает все статьи для выбранного закона через связь с главами
                string query = @"SELECT s.id, s.номер + ' - ' + s.название AS article_display 
                               FROM Статья s
                               JOIN Глава g ON s.глава_id = g.id
                               WHERE g.закон_id = @lawId
                               ORDER BY s.номер";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@lawId", lawId);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    listBoxArticles.Items.Clear();
                    while (reader.Read())
                    {
                        listBoxArticles.Items.Add(new ArticleItem(
                            Convert.ToInt32(reader["id"]),
                            reader["article_display"].ToString()
                        ));
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке статей: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CountParagraphs(int articleId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) AS paragraph_count FROM Пункт WHERE статья_id = @articleId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@articleId", articleId);

                try
                {
                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    textBoxParagraphCount.Text = count.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при подсчете пунктов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            comboBoxLaws.Items.Clear();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT id, номер + ' - ' + название AS law_display FROM Закон ORDER BY номер";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        comboBoxLaws.Items.Add(new LawItem(
                            Convert.ToInt32(reader["id"]),
                            reader["law_display"].ToString()
                        ));
                    }
                    reader.Close();

                    if (comboBoxLaws.Items.Count > 0)
                    {
                        comboBoxLaws.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке законов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void comboBoxLaws_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            listBoxArticles.Items.Clear();
            textBoxParagraphCount.Clear();

            if (comboBoxLaws.SelectedItem is LawItem selectedLaw)
            {
                LoadArticles(selectedLaw.Id);
            }
        }

        private void listBoxArticles_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            textBoxParagraphCount.Clear();

            if (listBoxArticles.SelectedItem is ArticleItem selectedArticle)
            {
                CountParagraphs(selectedArticle.Id);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
