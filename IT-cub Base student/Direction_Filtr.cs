using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IT_cub_Base_student
{
    public partial class Direction_Filtr : Form
    {
        private DataTable dtStudents = new DataTable();
        private DataTable dtDirections = new DataTable();

        public Direction_Filtr()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return Properties.Settings.Default.Student_databaseConnectionString;
        }

        private void Direction_Filtr_Load_1(object sender, EventArgs e)
        {
            try
            {
                string connString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connString))
                {
                    connection.Open();

                    SqlDataAdapter daStudents = new SqlDataAdapter("SELECT StudentID, StudentFIO FROM dbo.Student", connection);
                    daStudents.Fill(dtStudents);

                    SqlDataAdapter daDirs = new SqlDataAdapter("SELECT * FROM dbo.All_Directions", connection);
                    daDirs.Fill(dtDirections);

                    LoadStudentsToComboBox(connection, comboBox1);
                    LoadUniqueValues(connection, "Beginning_of_the_course", comboBox2);
                    LoadUniqueValues(connection, "End_of_the_course", comboBox3);
                    LoadDirectionsToComboBox(connection, comboBox4);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критическая ошибка загрузки списков:\n\n{ex.Message}", "Отладка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudentsToComboBox(SqlConnection connection, System.Windows.Forms.ComboBox comboBox)
        {
            if (comboBox == null) return;

            string query = "SELECT DISTINCT s.StudentID, s.StudentFIO FROM dbo.Direction d JOIN dbo.Student s ON d.StudentID = s.StudentID ORDER BY s.StudentFIO ASC";
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            DataRow dr = dt.NewRow();
            dr["StudentFIO"] = "";
            dr["StudentID"] = DBNull.Value;
            dt.Rows.InsertAt(dr, 0);

            comboBox.DataSource = dt;
            comboBox.DisplayMember = "StudentFIO";
            comboBox.ValueMember = "StudentID";
        }

        private void LoadDirectionsToComboBox(SqlConnection connection, System.Windows.Forms.ComboBox comboBox)
        {
            if (comboBox == null) return;

            string textColName = "AllDirectionID";
            if (dtDirections.Columns.Count > 1)
            {
                foreach (DataColumn col in dtDirections.Columns)
                {
                    if (col.DataType == typeof(string)) { textColName = col.ColumnName; break; }
                }
            }

            string query = $"SELECT DISTINCT ad.AllDirectionID, ad.[{textColName}] FROM dbo.Direction d JOIN dbo.All_Directions ad ON d.AllDirectionID = ad.AllDirectionID ORDER BY ad.[{textColName}] ASC";
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            DataRow dr = dt.NewRow();
            dr[textColName] = "";
            dr["AllDirectionID"] = DBNull.Value;
            dt.Rows.InsertAt(dr, 0);

            comboBox.DataSource = dt;
            comboBox.DisplayMember = textColName;
            comboBox.ValueMember = "AllDirectionID";
        }

        private void LoadUniqueValues(SqlConnection connection, string columnName, System.Windows.Forms.ComboBox comboBox)
        {
            if (comboBox == null) return;

            string query = $"SELECT DISTINCT [{columnName}] FROM dbo.Direction WHERE [{columnName}] IS NOT NULL ORDER BY [{columnName}] ASC";

            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                comboBox.Items.Clear();
                comboBox.Items.Add("");
                while (reader.Read())
                {
                    if (reader[columnName] is DateTime dateVal)
                        comboBox.Items.Add(dateVal.ToShortDateString());
                    else
                        comboBox.Items.Add(reader[columnName].ToString());
                }
            }
        }

        private void Conclusion_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM dbo.Direction WHERE 1=1";
            SqlCommand command = new SqlCommand();

            if (comboBox1 != null && comboBox1.SelectedValue != null && comboBox1.SelectedValue != DBNull.Value && !string.IsNullOrEmpty(comboBox1.Text))
            {
                query += " AND StudentID = @StudentID";
                command.Parameters.AddWithValue("@StudentID", comboBox1.SelectedValue);
            }

            if (comboBox2 != null && !string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                query += " AND CONVERT(varchar, Beginning_of_the_course, 104) = @StartDate";
                command.Parameters.AddWithValue("@StartDate", comboBox2.Text);
            }

            if (comboBox3 != null && !string.IsNullOrWhiteSpace(comboBox3.Text))
            {
                query += " AND CONVERT(varchar, End_of_the_course, 104) = @EndDate";
                command.Parameters.AddWithValue("@EndDate", comboBox3.Text);
            }

            if (comboBox4 != null && comboBox4.SelectedValue != null && comboBox4.SelectedValue != DBNull.Value && !string.IsNullOrEmpty(comboBox4.Text))
            {
                query += " AND AllDirectionID = @AllDirectionID";
                command.Parameters.AddWithValue("@AllDirectionID", comboBox4.SelectedValue);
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

                    SetupComboBoxColumns();
                    RenameColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения фильтра: {ex.Message}", "Ошибка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupComboBoxColumns()
        {
            if (dataGridView1.Columns.Contains("StudentID"))
            {
                int idx = dataGridView1.Columns["StudentID"].Index;
                dataGridView1.Columns.RemoveAt(idx);

                DataGridViewComboBoxColumn studentCol = new DataGridViewComboBoxColumn();
                studentCol.Name = "StudentID";
                studentCol.DataPropertyName = "StudentID";
                studentCol.HeaderText = "ФИО Студента";
                studentCol.DataSource = dtStudents;
                studentCol.ValueMember = "StudentID";
                studentCol.DisplayMember = "StudentFIO";
                studentCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;

                dataGridView1.Columns.Insert(idx, studentCol);
            }

            if (dataGridView1.Columns.Contains("AllDirectionID"))
            {
                int idx = dataGridView1.Columns["AllDirectionID"].Index;
                dataGridView1.Columns.RemoveAt(idx);

                DataGridViewComboBoxColumn dirCol = new DataGridViewComboBoxColumn();
                dirCol.Name = "AllDirectionID";
                dirCol.DataPropertyName = "AllDirectionID";
                dirCol.HeaderText = "Выбранное направление";
                dirCol.DataSource = dtDirections;
                dirCol.ValueMember = "AllDirectionID";

                string textColName = "AllDirectionID";
                foreach (DataColumn col in dtDirections.Columns)
                {
                    if (col.DataType == typeof(string)) { textColName = col.ColumnName; break; }
                }
                dirCol.DisplayMember = textColName;
                dirCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;

                dataGridView1.Columns.Insert(idx, dirCol);
            }
        }

        private void RenameColumns()
        {
            if (dataGridView1.Columns.Count == 0) return;

            if (dataGridView1.Columns.Contains("DirectionID"))
                dataGridView1.Columns["DirectionID"].HeaderText = "ID Выбранного направления";

            if (dataGridView1.Columns.Contains("Course_duration"))
                dataGridView1.Columns["Course_duration"].HeaderText = "Длительность курса"; if (dataGridView1.Columns.Contains("Beginning_of_the_course")) dataGridView1.Columns["Beginning_of_the_course"].HeaderText = "Дата начала курса"; if (dataGridView1.Columns.Contains("End_of_the_course")) dataGridView1.Columns["End_of_the_course"].HeaderText = "Дата окончания курса";
        }
        private void Back_Click(object sender, EventArgs e) 
        { 
            Direction directionForm = new Direction(); 
            directionForm.Show(); 
            this.Close(); }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Книга Excel (*.csv)|*.csv";
                sfd.FileName = "Отфильтрованные_направления_IT_куб.csv";
                sfd.Title = "Выгрузка результатов фильтра направлений в Excel";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string baseQuery = @"
                    SELECT 
                        d.DirectionID,
                        s.StudentFIO,
                        ad.DirectionType,
                        ad.Name_Direction,
                        d.Course_duration,
                        d.Beginning_of_the_course,
                        d.End_of_the_course
                    FROM Direction d
                    LEFT JOIN Student s ON d.StudentID = s.StudentID
                    LEFT JOIN All_Directions ad ON d.AllDirectionID = ad.AllDirectionID
                    WHERE 1=1";

                        using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand())
                        {

                            if (!string.IsNullOrWhiteSpace(comboBox1.Text))
                            {
                                baseQuery += " AND s.StudentFIO LIKE @student";
                                cmd.Parameters.AddWithValue("@student", "%" + comboBox1.Text.Trim() + "%");
                            }

                            if (!string.IsNullOrWhiteSpace(comboBox2.Text))
                            {
                                baseQuery += " AND d.Beginning_of_the_course = @start";
                                cmd.Parameters.AddWithValue("@start", comboBox2.Text.Trim());
                            }

                            if (!string.IsNullOrWhiteSpace(comboBox3.Text))
                            {
                                baseQuery += " AND d.End_of_the_course = @end";
                                cmd.Parameters.AddWithValue("@end", comboBox3.Text.Trim());
                            }

                            if (!string.IsNullOrWhiteSpace(comboBox4.Text))
                            {
                                baseQuery += " AND d.Course_duration LIKE @duration";
                                cmd.Parameters.AddWithValue("@duration", "%" + comboBox4.Text.Trim() + "%");
                            }

                            string connectionString = this.directionTableAdapter1.Connection.ConnectionString;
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

                                    sb.AppendLine("ID Записи;ФИО Студента;Направление;Программа обучения;Продолжительность;Дата начала;Дата окончания");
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

                                    MessageBox.Show($"Данные успешно отфильтрованы и выгружены! Записей: {dt.Rows.Count}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте фильтра направлений: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}