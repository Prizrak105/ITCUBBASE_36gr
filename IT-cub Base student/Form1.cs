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
    public partial class Student : Form
    {
        public Student()
        {
            InitializeComponent();
        }

        private void Student_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "student_databaseDataSet.Student". При необходимости она может быть перемещена или удалена.
            this.studentTableAdapter.Fill(this.student_databaseDataSet.Student);

        }

        private void Parents_of_students_Click(object sender, EventArgs e)
        {
            Parents_of_students parentsForm = new Parents_of_students();
            parentsForm.Show();
            this.Hide();
        }

        private void Direction_Click(object sender, EventArgs e)
        {
            Direction selectedForm = new Direction();
            selectedForm.Show();
            this.Hide();
        }

        private void All_Directions_Click(object sender, EventArgs e)
        {
            All_Directions allDirectionsForm = new All_Directions();
            allDirectionsForm.Show();
            this.Hide();
        }

        private void Filtr_Click(object sender, EventArgs e)
        {
            Student_Filtr filterForm = new Student_Filtr();
            filterForm.Show();
            this.Hide();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            studentBindingSource.AddNew();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (studentBindingSource.Current != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    studentBindingSource.RemoveCurrent();
                }
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.studentBindingSource.EndEdit();
                this.studentTableAdapter.Update(this.student_databaseDataSet.Student);
                MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                sfd.FileName = "Список_обучающихся_IT_куб.csv";
                sfd.Title = "Сохранение данных в Excel";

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

                        MessageBox.Show("Список студентов успешно сохранен для Excel!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
