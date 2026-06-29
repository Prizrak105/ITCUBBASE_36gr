using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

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
    }
}
