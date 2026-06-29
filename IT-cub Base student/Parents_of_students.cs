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
    public partial class Parents_of_students : Form
    {
        public Parents_of_students()
        {
            InitializeComponent();
        }

        private void Parents_of_students_Load(object sender, EventArgs e)
        {
            try
            {
                this.studentTableAdapter1.Fill(this.student_databaseDataSet.Student);
                this.parents_of_studentsTableAdapter.Fill(this.student_databaseDataSet.Parents_of_students);

                DataGridViewComboBoxColumn studentColumn = new DataGridViewComboBoxColumn();

                studentColumn.Name = "StudentID";
                studentColumn.HeaderText = "Ученик";

                studentColumn.DataSource = this.student_databaseDataSet.Student;
                studentColumn.DisplayMember = "StudentFIO";                     
                studentColumn.ValueMember = "StudentID";                         
                studentColumn.DataPropertyName = "StudentID";                    

                studentColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;

                if (dataGridView1.Columns.Count > 1)
                {
                    dataGridView1.Columns.RemoveAt(1);
                    dataGridView1.Columns.Insert(1, studentColumn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации или загрузке данных: {ex.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            parentsofstudentsBindingSource.AddNew();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (parentsofstudentsBindingSource.Current != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись родителей?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    parentsofstudentsBindingSource.RemoveCurrent();
                }
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.parentsofstudentsBindingSource.EndEdit();
                this.parents_of_studentsTableAdapter.Update(this.student_databaseDataSet.Parents_of_students);
                MessageBox.Show("Данные успешно сохранены на сервере!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filtr_Click(object sender, EventArgs e)
        {
            Parents_of_students_Filtr filterForm = new Parents_of_students_Filtr();
            filterForm.Show();
            this.Close();
        }

        private void Student_Click(object sender, EventArgs e)
        {
            Student studentsForm = new Student();
            studentsForm.Show();
            this.Close();
        }

        private void Direction_Click(object sender, EventArgs e)
        {
            Direction selectedForm = new Direction();
            selectedForm.Show();
            this.Close();
        }

        private void All_Directions_Click(object sender, EventArgs e)
        {
            All_Directions allForm = new All_Directions();
            allForm.Show();
            this.Close();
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
                sfd.FileName = "Список_родителей_IT_куб.csv";
                sfd.Title = "Сохранение данных родителей в Excel";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();

                        List<string> headers = new List<string>();
                        foreach (DataGridViewColumn col in dataGridView1.Columns)
                        {
                            if (col.Visible)
                            {
                                headers.Add(col.HeaderText.Replace(";", " "));
                            }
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

                        MessageBox.Show("Данные родителей успешно сохранены для Excel!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось выгрузить файл: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
