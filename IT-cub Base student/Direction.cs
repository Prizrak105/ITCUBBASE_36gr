using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IT_cub_Base_student
{
    public partial class Direction : Form
    {
        public Direction()
        {
            InitializeComponent();
        }

        private void Direction_Load(object sender, EventArgs e)
        {
            try
            {
                this.studentTableAdapter1.Fill(this.student_databaseDataSet.Student);
                this.all_DirectionsTableAdapter1.Fill(this.student_databaseDataSet.All_Directions);
                this.directionTableAdapter.Fill(this.student_databaseDataSet.Direction);

                SetupComboBoxColumns();
                RenameColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupComboBoxColumns()
        {
            string studentColName = dataGridView1.Columns.Contains("StudentID") ? "StudentID" : "studentIDDataGridViewTextBoxColumn";

            if (dataGridView1.Columns.Contains(studentColName))
            {
                int studentIndex = dataGridView1.Columns[studentColName].Index;
                dataGridView1.Columns.RemoveAt(studentIndex);

                DataGridViewComboBoxColumn studentCol = new DataGridViewComboBoxColumn();
                studentCol.Name = "StudentID";
                studentCol.DataPropertyName = "StudentID";
                studentCol.HeaderText = "ФИО Студента";
                studentCol.DataSource = this.student_databaseDataSet.Student;
                studentCol.ValueMember = "StudentID";
                studentCol.DisplayMember = "StudentFIO";
                studentCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                dataGridView1.Columns.Insert(studentIndex, studentCol);
            }

            string dirColName = dataGridView1.Columns.Contains("AllDirectionID") ? "AllDirectionID" : "allDirectionIDDataGridViewTextBoxColumn";

            if (dataGridView1.Columns.Contains(dirColName))
            {
                int dirIndex = dataGridView1.Columns[dirColName].Index;
                dataGridView1.Columns.RemoveAt(dirIndex);

                DataGridViewComboBoxColumn dirCol = new DataGridViewComboBoxColumn();
                dirCol.Name = "AllDirectionID";
                dirCol.DataPropertyName = "AllDirectionID";
                dirCol.HeaderText = "Выбранное направление";
                dirCol.DataSource = this.student_databaseDataSet.All_Directions;
                dirCol.ValueMember = "AllDirectionID";

                dirCol.DisplayMember = "DirectionType";

                dirCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                dataGridView1.Columns.Insert(dirIndex, dirCol);
            }
        }

        private void RenameColumns()
        {
            if (dataGridView1.Columns.Count == 0) return;

            if (dataGridView1.Columns.Contains("DirectionID"))
                dataGridView1.Columns["DirectionID"].HeaderText = "ID Выбранного направления";

            if (dataGridView1.Columns.Contains("Course_duration"))
                dataGridView1.Columns["Course_duration"].HeaderText = "Продолжительность курса";

            if (dataGridView1.Columns.Contains("Beginning_of_the_course"))
                dataGridView1.Columns["Beginning_of_the_course"].HeaderText = "Дата начала курса";

            if (dataGridView1.Columns.Contains("End_of_the_course"))
                dataGridView1.Columns["End_of_the_course"].HeaderText = "Дата окончания курса";
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = this.directionTableAdapter.Connection.ConnectionString;

                string query = @"
            SELECT 
                ad.DirectionType AS [Направление],
                ad.Name_Direction AS [Программа],
                MIN(d.Beginning_of_the_course) AS [Дата_Начала],
                MAX(d.End_of_the_course) AS [Дата_Окончания],
                COUNT(d.StudentID) AS [Количество_Человек]
            FROM Direction d
            INNER JOIN All_Directions ad ON d.AllDirectionID = ad.AllDirectionID
            GROUP BY ad.DirectionType, ad.Name_Direction";

                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, conn))
                    {
                        using (System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dataGridView1.DataSource = null;
                            dataGridView1.Columns.Clear();
                            dataGridView1.AutoGenerateColumns = true;

                            dataGridView1.DataSource = dt;

                            dataGridView1.Columns["Направление"].HeaderText = "Направление";
                            dataGridView1.Columns["Программа"].HeaderText = "Программа обучения";
                            dataGridView1.Columns["Дата_Начала"].HeaderText = "Дата начала курса";
                            dataGridView1.Columns["Дата_Окончания"].HeaderText = "Дата окончания курса";
                            dataGridView1.Columns["Количество_Человек"].HeaderText = "Выбрало человек";

                            dataGridView1.Columns["Дата_Начала"].DefaultCellStyle.Format = "dd.MM.yyyy";
                            dataGridView1.Columns["Дата_Окончания"].DefaultCellStyle.Format = "dd.MM.yyyy";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();

                dataGridView1.DataSource = this.directionBindingSource;

                SetupComboBoxColumns();
                RenameColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при возврате к таблице: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для выгрузки в Excel!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Книга Excel (*.csv)|*.csv";
                sfd.FileName = "Отчет_по_программам_IT_куб.csv";
                sfd.Title = "Сохранение отчета для Excel";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();
                        List<string> headers = new List<string>();

                        foreach (DataGridViewColumn col in dataGridView1.Columns)
                        {
                            if (col.Visible)
                                headers.Add(col.HeaderText.Replace(";", " "));
                        }
                        sb.AppendLine(string.Join(";", headers));

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                List<string> cells = new List<string>();
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    if (cell.OwningColumn.Visible)
                                    {
                                        string cellValue = cell.FormattedValue != null ? cell.FormattedValue.ToString() : "";
                                        cellValue = cellValue.Replace(";", " ").Replace("\r", " ").Replace("\n", " ");
                                        cells.Add(cellValue);
                                    }
                                }
                                sb.AppendLine(string.Join(";", cells));
                            }
                        }

                        byte[] bom = new byte[] { 0xEF, 0xBB, 0xBF };
                        using (var fs = new System.IO.FileStream(sfd.FileName, System.IO.FileMode.Create))
                        {
                            fs.Write(bom, 0, bom.Length);
                            byte[] data = Encoding.UTF8.GetBytes(sb.ToString());
                            fs.Write(data, 0, data.Length);
                        }

                        MessageBox.Show("Данные успешно сохранены для Excel!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось сохранить файл: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void Add_Click(object sender, EventArgs e) 
        { 
            directionBindingSource.AddNew(); 
        }
        private void Delete_Click(object sender, EventArgs e) 
        { 
            if (directionBindingSource.Current != null) 
            { DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранное направление?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question); 
                if (result == DialogResult.Yes) { directionBindingSource.RemoveCurrent(); 
                } 
            } 
        }
        private void Save_Click(object sender, EventArgs e) 
        { 
            try 
            { this.Validate(); 
              this.directionBindingSource.EndEdit(); 
              this.directionTableAdapter.Update(this.student_databaseDataSet.Direction); 
              MessageBox.Show("Данные успешно сохранены на сервере!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            } 
            catch (Exception ex) { MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }
        private void Filtr_Click(object sender, EventArgs e) 
        { 
            Direction_Filtr filterForm = new Direction_Filtr(); 
            filterForm.Show(); 
            this.Close(); 
        }
        private void Student_Click(object sender, EventArgs e) 
        { 
            Student studentsForm = new Student(); 
            studentsForm.Show(); 
            this.Close(); 
        }
        private void Parents_of_students_Click(object sender, EventArgs e) 
        { 
            Parents_of_students parentsForm = new Parents_of_students(); 
            parentsForm.Show(); 
            this.Close(); 
        }
        private void All_Directions_Click(object sender, EventArgs e) 
        { 
            All_Directions allForm = new All_Directions(); 
            allForm.Show(); 
            this.Close(); 
        }
    }
}