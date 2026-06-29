namespace IT_cub_Base_student
{
    partial class Direction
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
            this.directionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.student_databaseDataSet = new IT_cub_Base_student.Student_databaseDataSet();
            this.All_Directions = new System.Windows.Forms.Button();
            this.Parents_of_students = new System.Windows.Forms.Button();
            this.Student = new System.Windows.Forms.Button();
            this.Save = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.Add = new System.Windows.Forms.Button();
            this.directionTableAdapter = new IT_cub_Base_student.Student_databaseDataSetTableAdapters.DirectionTableAdapter();
            this.student_databaseDataSet1 = new IT_cub_Base_student.Student_databaseDataSet();
            this.all_DirectionsTableAdapter1 = new IT_cub_Base_student.Student_databaseDataSetTableAdapters.All_DirectionsTableAdapter();
            this.studentTableAdapter1 = new IT_cub_Base_student.Student_databaseDataSetTableAdapters.StudentTableAdapter();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExportToExcel = new System.Windows.Forms.Button();
            this.directionIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coursedurationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.beginningofthecourseDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endofthecourseDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.allDirectionIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.directionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // Filtr
            // 
            this.Filtr.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Filtr.Location = new System.Drawing.Point(808, 13);
            this.Filtr.Name = "Filtr";
            this.Filtr.Size = new System.Drawing.Size(259, 113);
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
            this.directionIDDataGridViewTextBoxColumn,
            this.studentIDDataGridViewTextBoxColumn,
            this.coursedurationDataGridViewTextBoxColumn,
            this.beginningofthecourseDataGridViewTextBoxColumn,
            this.endofthecourseDataGridViewTextBoxColumn,
            this.allDirectionIDDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.directionBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(13, 132);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1818, 509);
            this.dataGridView1.TabIndex = 14;
            // 
            // directionBindingSource
            // 
            this.directionBindingSource.DataMember = "Direction";
            this.directionBindingSource.DataSource = this.student_databaseDataSet;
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
            this.All_Directions.Location = new System.Drawing.Point(1497, 646);
            this.All_Directions.Name = "All_Directions";
            this.All_Directions.Size = new System.Drawing.Size(334, 74);
            this.All_Directions.TabIndex = 13;
            this.All_Directions.Text = "Перейти на таблицу всех направлений";
            this.All_Directions.UseVisualStyleBackColor = true;
            this.All_Directions.Click += new System.EventHandler(this.All_Directions_Click);
            // 
            // Parents_of_students
            // 
            this.Parents_of_students.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.Parents_of_students.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Parents_of_students.Location = new System.Drawing.Point(762, 646);
            this.Parents_of_students.Name = "Parents_of_students";
            this.Parents_of_students.Size = new System.Drawing.Size(334, 74);
            this.Parents_of_students.TabIndex = 12;
            this.Parents_of_students.Text = "Перейти на таблицу родителей";
            this.Parents_of_students.UseVisualStyleBackColor = true;
            this.Parents_of_students.Click += new System.EventHandler(this.Parents_of_students_Click);
            // 
            // Student
            // 
            this.Student.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Student.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Student.Location = new System.Drawing.Point(12, 646);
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
            this.Save.Location = new System.Drawing.Point(543, 13);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(259, 112);
            this.Save.TabIndex = 10;
            this.Save.Text = "Сохранить ";
            this.Save.UseVisualStyleBackColor = true;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // Delete
            // 
            this.Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Delete.Location = new System.Drawing.Point(278, 13);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(259, 113);
            this.Delete.TabIndex = 9;
            this.Delete.Text = "Удалить строку";
            this.Delete.UseVisualStyleBackColor = true;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // Add
            // 
            this.Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Add.Location = new System.Drawing.Point(13, 13);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(259, 113);
            this.Add.TabIndex = 8;
            this.Add.Text = "Добавить новую строку";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // directionTableAdapter
            // 
            this.directionTableAdapter.ClearBeforeFill = true;
            // 
            // student_databaseDataSet1
            // 
            this.student_databaseDataSet1.DataSetName = "Student_databaseDataSet";
            this.student_databaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // all_DirectionsTableAdapter1
            // 
            this.all_DirectionsTableAdapter1.ClearBeforeFill = true;
            // 
            // studentTableAdapter1
            // 
            this.studentTableAdapter1.ClearBeforeFill = true;
            // 
            // btnReport
            // 
            this.btnReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReport.Location = new System.Drawing.Point(1073, 13);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(260, 113);
            this.btnReport.TabIndex = 16;
            this.btnReport.Text = "Вывод количество студентов выбравших курс";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReset.Location = new System.Drawing.Point(1339, 13);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(260, 113);
            this.btnReset.TabIndex = 17;
            this.btnReset.Text = "Вернуть таблицу в изначальное состояние";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnExportToExcel
            // 
            this.btnExportToExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExportToExcel.Location = new System.Drawing.Point(1605, 13);
            this.btnExportToExcel.Name = "btnExportToExcel";
            this.btnExportToExcel.Size = new System.Drawing.Size(226, 113);
            this.btnExportToExcel.TabIndex = 18;
            this.btnExportToExcel.Text = "Вывод в Excel ";
            this.btnExportToExcel.UseVisualStyleBackColor = true;
            this.btnExportToExcel.Click += new System.EventHandler(this.btnExportToExcel_Click);
            // 
            // directionIDDataGridViewTextBoxColumn
            // 
            this.directionIDDataGridViewTextBoxColumn.DataPropertyName = "DirectionID";
            this.directionIDDataGridViewTextBoxColumn.HeaderText = "ID выбранного направления";
            this.directionIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.directionIDDataGridViewTextBoxColumn.Name = "directionIDDataGridViewTextBoxColumn";
            // 
            // studentIDDataGridViewTextBoxColumn
            // 
            this.studentIDDataGridViewTextBoxColumn.DataPropertyName = "StudentID";
            this.studentIDDataGridViewTextBoxColumn.HeaderText = "ID Студента";
            this.studentIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.studentIDDataGridViewTextBoxColumn.Name = "studentIDDataGridViewTextBoxColumn";
            // 
            // coursedurationDataGridViewTextBoxColumn
            // 
            this.coursedurationDataGridViewTextBoxColumn.DataPropertyName = "Course_duration";
            this.coursedurationDataGridViewTextBoxColumn.HeaderText = "Продолжительность курса";
            this.coursedurationDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.coursedurationDataGridViewTextBoxColumn.Name = "coursedurationDataGridViewTextBoxColumn";
            // 
            // beginningofthecourseDataGridViewTextBoxColumn
            // 
            this.beginningofthecourseDataGridViewTextBoxColumn.DataPropertyName = "Beginning_of_the_course";
            this.beginningofthecourseDataGridViewTextBoxColumn.HeaderText = "Дата начала курса";
            this.beginningofthecourseDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.beginningofthecourseDataGridViewTextBoxColumn.Name = "beginningofthecourseDataGridViewTextBoxColumn";
            // 
            // endofthecourseDataGridViewTextBoxColumn
            // 
            this.endofthecourseDataGridViewTextBoxColumn.DataPropertyName = "End_of_the_course";
            this.endofthecourseDataGridViewTextBoxColumn.HeaderText = "Дата окончания курса";
            this.endofthecourseDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.endofthecourseDataGridViewTextBoxColumn.Name = "endofthecourseDataGridViewTextBoxColumn";
            // 
            // allDirectionIDDataGridViewTextBoxColumn
            // 
            this.allDirectionIDDataGridViewTextBoxColumn.DataPropertyName = "Name_Direction";
            this.allDirectionIDDataGridViewTextBoxColumn.HeaderText = "ID Номер курса";
            this.allDirectionIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.allDirectionIDDataGridViewTextBoxColumn.Name = "allDirectionIDDataGridViewTextBoxColumn";
            // 
            // Direction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1860, 731);
            this.Controls.Add(this.btnExportToExcel);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.Filtr);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.All_Directions);
            this.Controls.Add(this.Parents_of_students);
            this.Controls.Add(this.Student);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Add);
            this.Name = "Direction";
            this.Text = "Выбранные направления";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Direction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.directionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Filtr;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button All_Directions;
        private System.Windows.Forms.Button Parents_of_students;
        private System.Windows.Forms.Button Student;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.Button Add;
        private Student_databaseDataSet student_databaseDataSet;
        private System.Windows.Forms.BindingSource directionBindingSource;
        private Student_databaseDataSetTableAdapters.DirectionTableAdapter directionTableAdapter;
        private Student_databaseDataSet student_databaseDataSet1;
        private Student_databaseDataSetTableAdapters.All_DirectionsTableAdapter all_DirectionsTableAdapter1;
        private Student_databaseDataSetTableAdapters.StudentTableAdapter studentTableAdapter1;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExportToExcel;
        private System.Windows.Forms.DataGridViewTextBoxColumn directionIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn coursedurationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn beginningofthecourseDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endofthecourseDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allDirectionIDDataGridViewTextBoxColumn;
    }
}