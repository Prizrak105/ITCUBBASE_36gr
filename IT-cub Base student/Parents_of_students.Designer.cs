namespace IT_cub_Base_student
{
    partial class Parents_of_students
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Filtr = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.parentsIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StudentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fatherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.placeofworkFatherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.postFatherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.educationlevelFatherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.motherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.placeofworkMotherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.postMotherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.educationlevelMotherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.homeaddressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phonenumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.parentsofstudentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.student_databaseDataSet = new IT_cub_Base_student.Student_databaseDataSet();
            this.All_Directions = new System.Windows.Forms.Button();
            this.Direction = new System.Windows.Forms.Button();
            this.Student = new System.Windows.Forms.Button();
            this.Save = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.Add = new System.Windows.Forms.Button();
            this.parents_of_studentsTableAdapter = new IT_cub_Base_student.Student_databaseDataSetTableAdapters.Parents_of_studentsTableAdapter();
            this.studentTableAdapter1 = new IT_cub_Base_student.Student_databaseDataSetTableAdapters.StudentTableAdapter();
            this.btnExportToExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.parentsofstudentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // Filtr
            // 
            this.Filtr.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Filtr.Location = new System.Drawing.Point(708, 13);
            this.Filtr.Name = "Filtr";
            this.Filtr.Size = new System.Drawing.Size(226, 74);
            this.Filtr.TabIndex = 15;
            this.Filtr.Text = "Фильтр";
            this.Filtr.UseVisualStyleBackColor = true;
            this.Filtr.Click += new System.EventHandler(this.Filtr_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.parentsIDDataGridViewTextBoxColumn,
            this.StudentID,
            this.fatherDataGridViewTextBoxColumn,
            this.placeofworkFatherDataGridViewTextBoxColumn,
            this.postFatherDataGridViewTextBoxColumn,
            this.educationlevelFatherDataGridViewTextBoxColumn,
            this.motherDataGridViewTextBoxColumn,
            this.placeofworkMotherDataGridViewTextBoxColumn,
            this.postMotherDataGridViewTextBoxColumn,
            this.educationlevelMotherDataGridViewTextBoxColumn,
            this.homeaddressDataGridViewTextBoxColumn,
            this.phonenumberDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.parentsofstudentsBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 93);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1101, 458);
            this.dataGridView1.TabIndex = 14;
            // 
            // parentsIDDataGridViewTextBoxColumn
            // 
            this.parentsIDDataGridViewTextBoxColumn.DataPropertyName = "ParentsID";
            this.parentsIDDataGridViewTextBoxColumn.FillWeight = 143.2292F;
            this.parentsIDDataGridViewTextBoxColumn.HeaderText = "ID Родителей";
            this.parentsIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.parentsIDDataGridViewTextBoxColumn.Name = "parentsIDDataGridViewTextBoxColumn";
            // 
            // StudentID
            // 
            this.StudentID.DataPropertyName = "StudentID";
            this.StudentID.HeaderText = "Ученик";
            this.StudentID.MinimumWidth = 6;
            this.StudentID.Name = "StudentID";
            // 
            // fatherDataGridViewTextBoxColumn
            // 
            this.fatherDataGridViewTextBoxColumn.DataPropertyName = "Father";
            this.fatherDataGridViewTextBoxColumn.FillWeight = 130.7849F;
            this.fatherDataGridViewTextBoxColumn.HeaderText = "Отец";
            this.fatherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.fatherDataGridViewTextBoxColumn.Name = "fatherDataGridViewTextBoxColumn";
            // 
            // placeofworkFatherDataGridViewTextBoxColumn
            // 
            this.placeofworkFatherDataGridViewTextBoxColumn.DataPropertyName = "Place_of_work_Father";
            this.placeofworkFatherDataGridViewTextBoxColumn.FillWeight = 119.9608F;
            this.placeofworkFatherDataGridViewTextBoxColumn.HeaderText = "Место работы отца";
            this.placeofworkFatherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.placeofworkFatherDataGridViewTextBoxColumn.Name = "placeofworkFatherDataGridViewTextBoxColumn";
            // 
            // postFatherDataGridViewTextBoxColumn
            // 
            this.postFatherDataGridViewTextBoxColumn.DataPropertyName = "Post_Father";
            this.postFatherDataGridViewTextBoxColumn.FillWeight = 110.5462F;
            this.postFatherDataGridViewTextBoxColumn.HeaderText = "Должность отца";
            this.postFatherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.postFatherDataGridViewTextBoxColumn.Name = "postFatherDataGridViewTextBoxColumn";
            // 
            // educationlevelFatherDataGridViewTextBoxColumn
            // 
            this.educationlevelFatherDataGridViewTextBoxColumn.DataPropertyName = "Education_level_Father";
            this.educationlevelFatherDataGridViewTextBoxColumn.FillWeight = 102.3575F;
            this.educationlevelFatherDataGridViewTextBoxColumn.HeaderText = "Уровень образования отца";
            this.educationlevelFatherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.educationlevelFatherDataGridViewTextBoxColumn.Name = "educationlevelFatherDataGridViewTextBoxColumn";
            // 
            // motherDataGridViewTextBoxColumn
            // 
            this.motherDataGridViewTextBoxColumn.DataPropertyName = "Mother";
            this.motherDataGridViewTextBoxColumn.FillWeight = 95.23498F;
            this.motherDataGridViewTextBoxColumn.HeaderText = "Мать";
            this.motherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.motherDataGridViewTextBoxColumn.Name = "motherDataGridViewTextBoxColumn";
            // 
            // placeofworkMotherDataGridViewTextBoxColumn
            // 
            this.placeofworkMotherDataGridViewTextBoxColumn.DataPropertyName = "Place_of_work_Mother";
            this.placeofworkMotherDataGridViewTextBoxColumn.FillWeight = 89.0399F;
            this.placeofworkMotherDataGridViewTextBoxColumn.HeaderText = "Место работы матери";
            this.placeofworkMotherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.placeofworkMotherDataGridViewTextBoxColumn.Name = "placeofworkMotherDataGridViewTextBoxColumn";
            // 
            // postMotherDataGridViewTextBoxColumn
            // 
            this.postMotherDataGridViewTextBoxColumn.DataPropertyName = "Post_Mother";
            this.postMotherDataGridViewTextBoxColumn.FillWeight = 83.65146F;
            this.postMotherDataGridViewTextBoxColumn.HeaderText = "Должность матери";
            this.postMotherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.postMotherDataGridViewTextBoxColumn.Name = "postMotherDataGridViewTextBoxColumn";
            // 
            // educationlevelMotherDataGridViewTextBoxColumn
            // 
            this.educationlevelMotherDataGridViewTextBoxColumn.DataPropertyName = "Education_level_Mother";
            this.educationlevelMotherDataGridViewTextBoxColumn.FillWeight = 78.96462F;
            this.educationlevelMotherDataGridViewTextBoxColumn.HeaderText = "Уровень образования отца";
            this.educationlevelMotherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.educationlevelMotherDataGridViewTextBoxColumn.Name = "educationlevelMotherDataGridViewTextBoxColumn";
            // 
            // homeaddressDataGridViewTextBoxColumn
            // 
            this.homeaddressDataGridViewTextBoxColumn.DataPropertyName = "Home_address";
            this.homeaddressDataGridViewTextBoxColumn.FillWeight = 74.88807F;
            this.homeaddressDataGridViewTextBoxColumn.HeaderText = "Домашний адрес";
            this.homeaddressDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.homeaddressDataGridViewTextBoxColumn.Name = "homeaddressDataGridViewTextBoxColumn";
            // 
            // phonenumberDataGridViewTextBoxColumn
            // 
            this.phonenumberDataGridViewTextBoxColumn.DataPropertyName = "Phone_number";
            this.phonenumberDataGridViewTextBoxColumn.FillWeight = 71.34232F;
            this.phonenumberDataGridViewTextBoxColumn.HeaderText = "Номер телефона";
            this.phonenumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.phonenumberDataGridViewTextBoxColumn.Name = "phonenumberDataGridViewTextBoxColumn";
            // 
            // parentsofstudentsBindingSource
            // 
            this.parentsofstudentsBindingSource.DataMember = "Parents_of_students";
            this.parentsofstudentsBindingSource.DataSource = this.student_databaseDataSet;
            // 
            // student_databaseDataSet
            // 
            this.student_databaseDataSet.DataSetName = "Student_databaseDataSet";
            this.student_databaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // All_Directions
            // 
            this.All_Directions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.All_Directions.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.All_Directions.Location = new System.Drawing.Point(780, 558);
            this.All_Directions.Name = "All_Directions";
            this.All_Directions.Size = new System.Drawing.Size(334, 74);
            this.All_Directions.TabIndex = 13;
            this.All_Directions.Text = "Перейти на таблицу всех направлений";
            this.All_Directions.UseVisualStyleBackColor = true;
            this.All_Directions.Click += new System.EventHandler(this.All_Directions_Click);
            // 
            // Direction
            // 
            this.Direction.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.Direction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Direction.Location = new System.Drawing.Point(396, 558);
            this.Direction.Name = "Direction";
            this.Direction.Size = new System.Drawing.Size(334, 74);
            this.Direction.TabIndex = 12;
            this.Direction.Text = "Перейти на таблицу выбранных направлений";
            this.Direction.UseVisualStyleBackColor = true;
            this.Direction.Click += new System.EventHandler(this.Direction_Click);
            // 
            // Student
            // 
            this.Student.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Student.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Student.Location = new System.Drawing.Point(12, 558);
            this.Student.Name = "Student";
            this.Student.Size = new System.Drawing.Size(334, 74);
            this.Student.TabIndex = 11;
            this.Student.Text = "Перейти на таблицу студентов";
            this.Student.UseVisualStyleBackColor = true;
            this.Student.Click += new System.EventHandler(this.Student_Click);
            // 
            // Save
            // 
            this.Save.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Save.Location = new System.Drawing.Point(476, 13);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(226, 74);
            this.Save.TabIndex = 10;
            this.Save.Text = "Сохранить ";
            this.Save.UseVisualStyleBackColor = true;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // Delete
            // 
            this.Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Delete.Location = new System.Drawing.Point(244, 13);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(226, 74);
            this.Delete.TabIndex = 9;
            this.Delete.Text = "Удалить строку";
            this.Delete.UseVisualStyleBackColor = true;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // Add
            // 
            this.Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Add.Location = new System.Drawing.Point(12, 13);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(226, 74);
            this.Add.TabIndex = 8;
            this.Add.Text = "Добавить новую строку";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // parents_of_studentsTableAdapter
            // 
            this.parents_of_studentsTableAdapter.ClearBeforeFill = true;
            // 
            // studentTableAdapter1
            // 
            this.studentTableAdapter1.ClearBeforeFill = true;
            // 
            // btnExportToExcel
            // 
            this.btnExportToExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExportToExcel.Location = new System.Drawing.Point(941, 12);
            this.btnExportToExcel.Name = "btnExportToExcel";
            this.btnExportToExcel.Size = new System.Drawing.Size(226, 74);
            this.btnExportToExcel.TabIndex = 16;
            this.btnExportToExcel.Text = "Вывод в Excel ";
            this.btnExportToExcel.UseVisualStyleBackColor = true;
            this.btnExportToExcel.Click += new System.EventHandler(this.btnExportToExcel_Click);
            // 
            // Parents_of_students
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1133, 649);
            this.Controls.Add(this.btnExportToExcel);
            this.Controls.Add(this.Filtr);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.All_Directions);
            this.Controls.Add(this.Direction);
            this.Controls.Add(this.Student);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Add);
            this.Name = "Parents_of_students";
            this.Text = "Таблица родителей";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Parents_of_students_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.parentsofstudentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Filtr;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button All_Directions;
        private System.Windows.Forms.Button Direction;
        private System.Windows.Forms.Button Student;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.Button Add;
        private Student_databaseDataSet student_databaseDataSet;
        private System.Windows.Forms.BindingSource parentsofstudentsBindingSource;
        private Student_databaseDataSetTableAdapters.Parents_of_studentsTableAdapter parents_of_studentsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn parentsIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StudentID;
        private System.Windows.Forms.DataGridViewTextBoxColumn fatherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn placeofworkFatherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn postFatherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn educationlevelFatherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn motherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn placeofworkMotherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn postMotherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn educationlevelMotherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn homeaddressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phonenumberDataGridViewTextBoxColumn;
        private Student_databaseDataSetTableAdapters.StudentTableAdapter studentTableAdapter1;
        private System.Windows.Forms.Button btnExportToExcel;
    }
}