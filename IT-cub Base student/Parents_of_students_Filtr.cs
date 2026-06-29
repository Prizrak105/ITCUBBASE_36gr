using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IT_cub_Base_student
{
    public partial class Parents_of_students_Filtr : Form
    {
        private string GetConnectionString()
        {
            return Properties.Settings.Default.Student_databaseConnectionString;
        }

        public Parents_of_students_Filtr()
        {
            InitializeComponent();
        }

        private void Parents_of_students_Filtr_Load(object sender, EventArgs e)
        {
            try
            {
                string connString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connString))
                {
                    connection.Open();

                    LoadUniqueValues(connection, "Father", comboBox1);
                    LoadUniqueValues(connection, "Mother", comboBox2);

                    comboBox3.Items.Clear();
                    string queryFathers = "SELECT DISTINCT [Place_of_work_Father] FROM dbo.parents_of_students WHERE [Place_of_work_Father] IS NOT NULL";
                    using (SqlCommand cmd = new SqlCommand(queryFathers, connection))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string work = reader["Place_of_work_Father"].ToString();
                            if (!comboBox3.Items.Contains(work)) comboBox3.Items.Add(work);
                        }
                    }

                    string queryMothers = "SELECT DISTINCT [Place_of_work_Mother] FROM dbo.parents_of_students WHERE [Place_of_work_Mother] IS NOT NULL";
                    using (SqlCommand cmd = new SqlCommand(queryMothers, connection))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string work = reader["Place_of_work_Mother"].ToString();
                            if (!comboBox3.Items.Contains(work)) comboBox3.Items.Add(work);
                        }
                    }

                    if (comboBox4 != null)
                    {
                        comboBox4.Items.Clear();
                        string queryStudents = "SELECT DISTINCT [StudentFIO] FROM dbo.Student WHERE [StudentFIO] IS NOT NULL ORDER BY [StudentFIO] ASC";
                        using (SqlCommand cmd = new SqlCommand(queryStudents, connection))
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                comboBox4.Items.Add(reader["StudentFIO"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при подготовке фильтров: {ex.Message}", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadUniqueValues(SqlConnection connection, string columnName, System.Windows.Forms.ComboBox comboBox)
        {
            if (comboBox == null) return;

            string query = $"SELECT DISTINCT [{columnName}] FROM dbo.parents_of_students WHERE [{columnName}] IS NOT NULL ORDER BY [{columnName}] ASC";
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                comboBox.Items.Clear();
                while (reader.Read())
                {
                    comboBox.Items.Add(reader[columnName].ToString());
                }
            }
        }

        private void Conclusion_Click(object sender, EventArgs e)
        {
            string query = @"SELECT p.*, s.StudentFIO 
                             FROM dbo.parents_of_students p
                             INNER JOIN dbo.Student s ON p.StudentID = s.StudentID 
                             WHERE 1=1";

            SqlCommand command = new SqlCommand();

            if (comboBox1 != null && !string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                query += " AND p.Father LIKE @Father";
                command.Parameters.AddWithValue("@Father", "%" + comboBox1.Text + "%");
            }

            if (comboBox2 != null && !string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                query += " AND p.Mother LIKE @Mother";
                command.Parameters.AddWithValue("@Mother", "%" + comboBox2.Text + "%");
            }

            if (comboBox3 != null && !string.IsNullOrWhiteSpace(comboBox3.Text))
            {
                query += " AND (p.Place_of_work_Father = @Work OR p.Place_of_work_Mother = @Work)";
                command.Parameters.AddWithValue("@Work", comboBox3.Text);
            }

            if (comboBox4 != null && !string.IsNullOrWhiteSpace(comboBox4.Text))
            {
                query += " AND s.StudentFIO LIKE @StudentFIO";
                command.Parameters.AddWithValue("@StudentFIO", "%" + comboBox4.Text + "%");
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    command.Connection = connection;
                    command.CommandText = query;

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;
                    RenameColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения фильтра: {ex.Message}", "Ошибка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenameColumns()
        {
            if (dataGridView1.Columns.Count == 0) return;

            if (dataGridView1.Columns.Contains("ParentsID"))
                dataGridView1.Columns["ParentsID"].HeaderText = "ID Родителей";

            if (dataGridView1.Columns.Contains("Father"))
                dataGridView1.Columns["Father"].HeaderText = "ФИО Отца";

            if (dataGridView1.Columns.Contains("Place_of_work_Father"))
                dataGridView1.Columns["Place_of_work_Father"].HeaderText = "Место работы отца";

            if (dataGridView1.Columns.Contains("Post_Father"))
                dataGridView1.Columns["Post_Father"].HeaderText = "Должность отца";

            if (dataGridView1.Columns.Contains("Education_level_Father"))
                dataGridView1.Columns["Education_level_Father"].HeaderText = "Образование отца";

            if (dataGridView1.Columns.Contains("Mother"))
                dataGridView1.Columns["Mother"].HeaderText = "ФИО Матери";

            if (dataGridView1.Columns.Contains("Place_of_work_Mother"))
                dataGridView1.Columns["Place_of_work_Mother"].HeaderText = "Место работы матери";

            if (dataGridView1.Columns.Contains("Post_Mother"))
                dataGridView1.Columns["Post_Mother"].HeaderText = "Должность матери";

            if (dataGridView1.Columns.Contains("Education_level_Mother"))
                dataGridView1.Columns["Education_level_Mother"].HeaderText = "Образование матери";

            if (dataGridView1.Columns.Contains("Home_address"))
                dataGridView1.Columns["Home_address"].HeaderText = "Домашний адрес";

            if (dataGridView1.Columns.Contains("Phone_number"))
                dataGridView1.Columns["Phone_number"].HeaderText = "Номер телефона";

            if (dataGridView1.Columns.Contains("StudentID"))
                dataGridView1.Columns["StudentID"].Visible = false;

            if (dataGridView1.Columns.Contains("StudentFIO"))
                dataGridView1.Columns["StudentFIO"].HeaderText = "ФИО Ученика";
        }

        private void Back_Click(object sender, EventArgs e)
        {
            Parents_of_students parentsForm = new Parents_of_students();
            parentsForm.Show();
            this.Close();
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Книга Excel (*.csv)|*.csv";
                sfd.FileName = "Отфильтрованный_список_родителей.csv";
                sfd.Title = "Выгрузка результатов фильтра родителей в Excel";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string baseQuery = @"
                    SELECT 
                        p.ParentsID, 
                        s.StudentFIO, 
                        p.Father, 
                        p.Place_of_work_Father, 
                        p.Post_Father, 
                        p.Mother, 
                        p.Place_of_work_Mother, 
                        p.Post_Mother, 
                        p.Home_address, 
                        p.Phone_number 
                    FROM Parents_of_students p
                    LEFT JOIN Student s ON p.StudentID = s.StudentID
                    WHERE 1=1";

                        using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand())
                        {
                            if (!string.IsNullOrWhiteSpace(comboBox1.Text))
                            {
                                baseQuery += " AND p.Father LIKE @father";
                                cmd.Parameters.AddWithValue("@father", "%" + comboBox1.Text.Trim() + "%");
                            }
                            if (!string.IsNullOrWhiteSpace(comboBox2.Text))
                            {
                                baseQuery += " AND p.Mother LIKE @mother";
                                cmd.Parameters.AddWithValue("@mother", "%" + comboBox2.Text.Trim() + "%");
                            }
                            if (!string.IsNullOrWhiteSpace(comboBox3.Text))
                            {
                                baseQuery += " AND (p.Place_of_work_Father LIKE @work OR p.Place_of_work_Mother LIKE @work)";
                                cmd.Parameters.AddWithValue("@work", "%" + comboBox3.Text.Trim() + "%");
                            }
                            if (!string.IsNullOrWhiteSpace(comboBox4.Text))
                            {
                                baseQuery += " AND s.StudentFIO LIKE @student";
                                cmd.Parameters.AddWithValue("@student", "%" + comboBox4.Text.Trim() + "%");
                            }

                            string connectionString = this.parents_of_studentsTableAdapter1.Connection.ConnectionString;
                            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connectionString))
                            {
                                cmd.Connection = conn;
                                cmd.CommandText = baseQuery;

                                using (System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cmd))
                                {
                                    DataTable dt = new DataTable();
                                    da.Fill(dt);

                                    if (dt.Rows.Count == 0)
                                    {
                                        MessageBox.Show("По данным критериям записи не найдены. Нечего выгружать!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        return;
                                    }
                                    StringBuilder sb = new StringBuilder();
                                    sb.AppendLine("ID Родителей;ФИО Ученика;ФИО Отца;Место работы отца;Должность отца;ФИО Матери;Место работы матери;Должность матери;Домашний адрес;Номер телефона");
                                    foreach (DataRow row in dt.Rows)
                                    {
                                        List<string> cells = new List<string>();
                                        foreach (var item in row.ItemArray)
                                        {
                                            string value = item != null ? item.ToString() : "";
                                            value = value.Replace(";", " ").Replace("\r", " ").Replace("\n", " ");
                                            cells.Add(value);
                                        }
                                        sb.AppendLine(string.Join(";", cells));
                                    }

                                    byte[] bom = new byte[] { 0xEF, 0xBB, 0xBF };
                                    using (var fs = new System.IO.FileStream(sfd.FileName, System.IO.FileMode.Create))
                                    {
                                        fs.Write(bom, 0, bom.Length);
                                        byte[] data = Encoding.UTF8.GetBytes(sb.ToString());
                                        fs.Write(data, 0, data.Length);
                                    }

                                    MessageBox.Show($"Успешно выгружено строк: {dt.Rows.Count}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте данных фильтра: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}

