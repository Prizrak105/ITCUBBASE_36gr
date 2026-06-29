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

namespace IT_cub_Base_student
{
    public partial class All_Directions : Form
    {
        public All_Directions()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return Properties.Settings.Default.Student_databaseConnectionString;
        }

        private void All_Directions_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    string query = "SELECT AllDirectionID, Name_Direction, Type_Direction, DirectionType FROM dbo.All_Directions";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    this.student_databaseDataSet.All_Directions.Clear();
                    adapter.Fill(this.student_databaseDataSet.All_Directions);
                }

                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.DataPropertyName == "Type_Direction" || col.Name.Contains("Type_Direction"))
                    {
                        col.HeaderText = "Тип направления (Уровень)";
                    }
                }

                string badColumnName = "";
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.HeaderText == "Направления" && col.DataPropertyName != "DirectionType")
                    {
                        badColumnName = col.Name;
                        break;
                    }
                }

                if (!string.IsNullOrEmpty(badColumnName))
                {
                    dataGridView1.Columns.Remove(badColumnName);
                }

                if (!dataGridView1.Columns.Contains("DirectionType"))
                {
                    DataGridViewTextBoxColumn textCol = new DataGridViewTextBoxColumn();
                    textCol.Name = "DirectionType";
                    textCol.DataPropertyName = "DirectionType";
                    textCol.HeaderText = "Направления";

                    dataGridView1.Columns.Insert(1, textCol);
                }

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления интерфейса таблицы: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            allDirectionsBindingSource.AddNew();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (allDirectionsBindingSource.Current != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранное направление?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    allDirectionsBindingSource.RemoveCurrent();
                }
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.allDirectionsBindingSource.EndEdit();

                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    string query = "SELECT AllDirectionID, Name_Direction, Type_Direction, DirectionType FROM dbo.All_Directions";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    adapter.Update(this.student_databaseDataSet.All_Directions);
                }

                MessageBox.Show("Данные всех направлений успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void Direction_Click(object sender, EventArgs e)
        {
            Direction selectedForm = new Direction();
            selectedForm.Show();
            this.Close();
        }
    }
}
