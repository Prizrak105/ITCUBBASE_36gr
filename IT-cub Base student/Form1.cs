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
    }
}
