using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IT_cub_Base_student
{
    public partial class Student_Filtr : Form
    {
        public Student_Filtr()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return this.studentTableAdapter.Connection.ConnectionString;
        }
        private void Student_Filtr_Load(object sender, EventArgs e)
        {
            try
            {
                this.studentTableAdapter.Fill(this.student_databaseDataSet.Student);

                string connString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connString))
                {
                    connection.Open();

                    LoadUniqueValues(connection, "StudentFIO", comboBox1);

                    LoadUniqueValues(connection, "Students_age", comboBox2);

                    LoadUniqueValues(connection, "Students_date_of_birth", comboBox3);

                    LoadUniqueValues(connection, "Educational_institution", comboBox4);

                    LoadUniqueValues(connection, "School_class", comboBox5);

                    LoadUniqueValues(connection, "Childs_SNILS", comboBox6);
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

            string query = $"SELECT DISTINCT [{columnName}] FROM dbo.Student WHERE [{columnName}] IS NOT NULL ORDER BY [{columnName}] ASC";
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
            string query = "SELECT * FROM dbo.Student WHERE 1=1";
            SqlCommand command = new SqlCommand();

            if (comboBox1 != null && !string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                query += " AND StudentFIO LIKE @FIO";
                command.Parameters.AddWithValue("@FIO", "%" + comboBox1.Text + "%");
            }

            if (comboBox2 != null && !string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                query += " AND Students_age = @Age";
                command.Parameters.AddWithValue("@Age", comboBox2.Text);
            }

            if (comboBox3 != null && !string.IsNullOrWhiteSpace(comboBox3.Text))
            {
                query += " AND Students_date_of_birth LIKE @Date";
                command.Parameters.AddWithValue("@Date", "%" + comboBox3.Text + "%");
            }

            if (comboBox4 != null && !string.IsNullOrWhiteSpace(comboBox4.Text))
            {
                query += " AND Educational_institution = @School";
                command.Parameters.AddWithValue("@School", comboBox4.Text);
            }

            if (comboBox5 != null && !string.IsNullOrWhiteSpace(comboBox5.Text))
            {
                query += " AND School_class = @Class";
                command.Parameters.AddWithValue("@Class", comboBox5.Text);
            }

            if (comboBox6 != null && !string.IsNullOrWhiteSpace(comboBox6.Text))
            {
                query += " AND Childs_SNILS LIKE @Snils";
                command.Parameters.AddWithValue("@Snils", "%" + comboBox6.Text + "%");
            }

            if (checkBox1 != null && checkBox1.Checked)
            {
                query += " AND Preventive_accounting LIKE @Accounting";
                command.Parameters.AddWithValue("@Accounting", "Да%");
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

            if (dataGridView1.Columns.Contains("StudentID")) dataGridView1.Columns["StudentID"].HeaderText = "ID Студента";
            if (dataGridView1.Columns.Contains("StudentFIO")) dataGridView1.Columns["StudentFIO"].HeaderText = "ФИО Студента";
            if (dataGridView1.Columns.Contains("Students_age")) dataGridView1.Columns["Students_age"].HeaderText = "Возраст";
            if (dataGridView1.Columns.Contains("Students_date_of_birth")) dataGridView1.Columns["Students_date_of_birth"].HeaderText = "Дата рождения";
            if (dataGridView1.Columns.Contains("Educational_institution")) dataGridView1.Columns["Educational_institution"].HeaderText = "Образовательное учреждение";
            if (dataGridView1.Columns.Contains("School_class")) dataGridView1.Columns["School_class"].HeaderText = "Класс";
            if (dataGridView1.Columns.Contains("series_and_number_of_the_childs_document")) dataGridView1.Columns["series_and_number_of_the_childs_document"].HeaderText = "Серия и номер паспорта / свидетельства";
            if (dataGridView1.Columns.Contains("issued_by_whom")) dataGridView1.Columns["issued_by_whom"].HeaderText = "Кем выдан";
            if (dataGridView1.Columns.Contains("Date_of_issue")) dataGridView1.Columns["Date_of_issue"].HeaderText = "Когда выдан";
            if (dataGridView1.Columns.Contains("Childs_SNILS")) dataGridView1.Columns["Childs_SNILS"].HeaderText = "СНИЛС";
            if (dataGridView1.Columns.Contains("Additional_Education_certificate_number")) dataGridView1.Columns["Additional_Education_certificate_number"].HeaderText = "Номер доп. образования";
            if (dataGridView1.Columns.Contains("Preventive_accounting")) dataGridView1.Columns["Preventive_accounting"].HeaderText = "Профилактический учет";
        }

        private void Back_Click(object sender, EventArgs e)
        {
            Student mainForm = new Student();
            mainForm.Show();
            this.Close();
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Книга Excel (*.csv)|*.csv";
                sfd.FileName = "Отфильтрованный_список_IT_куб.csv";
                sfd.Title = "Выгрузка результатов фильтра в Excel";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string baseQuery = "SELECT StudentID, StudentFIO, Students_age, Students_date_of_birth, Educational_institution, School_class, Childs_SNILS, Preventive_accounting FROM Student WHERE 1=1";

                        using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand())
                        {
                            if (!string.IsNullOrWhiteSpace(comboBox1.Text))
                            {
                                baseQuery += " AND StudentFIO LIKE @fio";
                                cmd.Parameters.AddWithValue("@fio", "%" + comboBox1.Text.Trim() + "%");
                            }
                            if (!string.IsNullOrWhiteSpace(comboBox2.Text))
                            {
                                baseQuery += " AND Students_age = @age";
                                cmd.Parameters.AddWithValue("@age", comboBox2.Text.Trim());
                            }
                            if (!string.IsNullOrWhiteSpace(comboBox3.Text))
                            {
                                baseQuery += " AND Students_date_of_birth = @dob";
                                cmd.Parameters.AddWithValue("@dob", comboBox3.Text.Trim());
                            }
                            if (!string.IsNullOrWhiteSpace(comboBox4.Text))
                            {
                                baseQuery += " AND Educational_institution LIKE @school";
                                cmd.Parameters.AddWithValue("@school", "%" + comboBox4.Text.Trim() + "%");
                            }
                            if (!string.IsNullOrWhiteSpace(comboBox5.Text))
                            {
                                baseQuery += " AND School_class = @class";
                                cmd.Parameters.AddWithValue("@class", comboBox5.Text.Trim());
                            }
                            if (!string.IsNullOrWhiteSpace(comboBox6.Text))
                            {
                                baseQuery += " AND Childs_SNILS LIKE @snils";
                                cmd.Parameters.AddWithValue("@snils", "%" + comboBox6.Text.Trim() + "%");
                            }

                            if (checkBox1.Checked)
                            {
                                baseQuery += " AND Preventive_accounting = 'Да'";
                            }

                            string connectionString = this.studentTableAdapter.Connection.ConnectionString;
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
                                        MessageBox.Show("По данным критериям ученики не найдены. Нечего выгружать!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        return;
                                    }

                                    StringBuilder sb = new StringBuilder();

                                    sb.AppendLine("ID Ученика;ФИО Ученика;Возраст;Дата рождения;Образовательное учреждение;Школьный класс;СНИЛС;Проф. учет");

                                    foreach (DataRow row in dt.Rows)
                                    {
                                        List<string> cells = new List<string>();
                                        foreach (var item in row.ItemArray)
                                        {
                                            string value = item != null ? item.ToString() : "";
                                            if (item is DateTime dateTimeValue)
                                            {
                                                value = dateTimeValue.ToString("dd.MM.yyyy");
                                            }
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

                                    MessageBox.Show($"Успешно выгружено записей: {dt.Rows.Count}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте отфильтрованных данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
