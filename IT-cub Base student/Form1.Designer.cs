namespace IT_cub_Base_student
{
    partial class Student
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Add = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.Save = new System.Windows.Forms.Button();
            this.Parents_of_students = new System.Windows.Forms.Button();
            this.Direction = new System.Windows.Forms.Button();
            this.All_Directions = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.studentIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentFIODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentsageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentsdateofbirthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.educationalinstitutionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.schoolclassDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.issuedbywhomDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateofissueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.childsSNILSDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.additionalEducationcertificatenumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.preventiveaccountingDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.student_databaseDataSet = new IT_cub_Base_student.Student_databaseDataSet();
            this.studentTableAdapter = new IT_cub_Base_student.Student_databaseDataSetTableAdapters.StudentTableAdapter();
            this.Filtr = new System.Windows.Forms.Button();
            this.btnExportToExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // Add
            // 
            this.Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Add.Location = new System.Drawing.Point(12, 12);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(226, 74);
            this.Add.TabIndex = 0;
            this.Add.Text = "Добавить новую строку";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // Delete
            // 
            this.Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Delete.Location = new System.Drawing.Point(244, 12);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(226, 74);
            this.Delete.TabIndex = 1;
            this.Delete.Text = "Удалить строку";
            this.Delete.UseVisualStyleBackColor = true;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // Save
            // 
            this.Save.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Save.Location = new System.Drawing.Point(476, 12);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(226, 74);
            this.Save.TabIndex = 2;
            this.Save.Text = "Сохранить ";
            this.Save.UseVisualStyleBackColor = true;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // Parents_of_students
            // 
            this.Parents_of_students.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Parents_of_students.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Parents_of_students.Location = new System.Drawing.Point(12, 557);
            this.Parents_of_students.Name = "Parents_of_students";
            this.Parents_of_students.Size = new System.Drawing.Size(334, 74);
            this.Parents_of_students.TabIndex = 3;
            this.Parents_of_students.Text = "Перейти на таблицу родителей";
            this.Parents_of_students.UseVisualStyleBackColor = true;
            this.Parents_of_students.Click += new System.EventHandler(this.Parents_of_students_Click);
            // 
            // Direction
            // 
            this.Direction.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.Direction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Direction.Location = new System.Drawing.Point(395, 557);
            this.Direction.Name = "Direction";
            this.Direction.Size = new System.Drawing.Size(334, 74);
            this.Direction.TabIndex = 4;
            this.Direction.Text = "Перейти на таблицу выбранных направлений";
            this.Direction.UseVisualStyleBackColor = true;
            this.Direction.Click += new System.EventHandler(this.Direction_Click);
            // 
            // All_Directions
            // 
            this.All_Directions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.All_Directions.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.All_Directions.Location = new System.Drawing.Point(778, 557);
            this.All_Directions.Name = "All_Directions";
            this.All_Directions.Size = new System.Drawing.Size(334, 74);
            this.All_Directions.TabIndex = 5;
            this.All_Directions.Text = "Перейти на таблицу всех направлений";
            this.All_Directions.UseVisualStyleBackColor = true;
            this.All_Directions.Click += new System.EventHandler(this.All_Directions_Click);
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
            this.studentIDDataGridViewTextBoxColumn,
            this.studentFIODataGridViewTextBoxColumn,
            this.studentsageDataGridViewTextBoxColumn,
            this.studentsdateofbirthDataGridViewTextBoxColumn,
            this.educationalinstitutionDataGridViewTextBoxColumn,
            this.schoolclassDataGridViewTextBoxColumn,
            this.seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn,
            this.issuedbywhomDataGridViewTextBoxColumn,
            this.dateofissueDataGridViewTextBoxColumn,
            this.childsSNILSDataGridViewTextBoxColumn,
            this.additionalEducationcertificatenumberDataGridViewTextBoxColumn,
            this.preventiveaccountingDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.studentBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 92);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1099, 458);
            this.dataGridView1.TabIndex = 6;
            // 
            // studentIDDataGridViewTextBoxColumn
            // 
            this.studentIDDataGridViewTextBoxColumn.DataPropertyName = "StudentID";
            this.studentIDDataGridViewTextBoxColumn.HeaderText = "ID Ученика";
            this.studentIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.studentIDDataGridViewTextBoxColumn.Name = "studentIDDataGridViewTextBoxColumn";
            // 
            // studentFIODataGridViewTextBoxColumn
            // 
            this.studentFIODataGridViewTextBoxColumn.DataPropertyName = "StudentFIO";
            this.studentFIODataGridViewTextBoxColumn.HeaderText = "ФИО Ученика";
            this.studentFIODataGridViewTextBoxColumn.MinimumWidth = 6;
            this.studentFIODataGridViewTextBoxColumn.Name = "studentFIODataGridViewTextBoxColumn";
            // 
            // studentsageDataGridViewTextBoxColumn
            // 
            this.studentsageDataGridViewTextBoxColumn.DataPropertyName = "Students_age";
            this.studentsageDataGridViewTextBoxColumn.HeaderText = "Возраст ученика";
            this.studentsageDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.studentsageDataGridViewTextBoxColumn.Name = "studentsageDataGridViewTextBoxColumn";
            // 
            // studentsdateofbirthDataGridViewTextBoxColumn
            // 
            this.studentsdateofbirthDataGridViewTextBoxColumn.DataPropertyName = "Students_date_of_birth";
            this.studentsdateofbirthDataGridViewTextBoxColumn.HeaderText = "Дата рождения ученика";
            this.studentsdateofbirthDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.studentsdateofbirthDataGridViewTextBoxColumn.Name = "studentsdateofbirthDataGridViewTextBoxColumn";
            // 
            // educationalinstitutionDataGridViewTextBoxColumn
            // 
            this.educationalinstitutionDataGridViewTextBoxColumn.DataPropertyName = "Educational_institution";
            this.educationalinstitutionDataGridViewTextBoxColumn.HeaderText = "Образовательное учреждение";
            this.educationalinstitutionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.educationalinstitutionDataGridViewTextBoxColumn.Name = "educationalinstitutionDataGridViewTextBoxColumn";
            // 
            // schoolclassDataGridViewTextBoxColumn
            // 
            this.schoolclassDataGridViewTextBoxColumn.DataPropertyName = "School_class";
            this.schoolclassDataGridViewTextBoxColumn.HeaderText = "Школьный класс";
            this.schoolclassDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.schoolclassDataGridViewTextBoxColumn.Name = "schoolclassDataGridViewTextBoxColumn";
            // 
            // seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn
            // 
            this.seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn.DataPropertyName = "series_and_number_of_the_childs_document";
            this.seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn.HeaderText = "Серия и номер паспорта или номер свидетельства о рождения";
            this.seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn.Name = "seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn";
            // 
            // issuedbywhomDataGridViewTextBoxColumn
            // 
            this.issuedbywhomDataGridViewTextBoxColumn.DataPropertyName = "issued_by_whom";
            this.issuedbywhomDataGridViewTextBoxColumn.HeaderText = "Кем выдан";
            this.issuedbywhomDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.issuedbywhomDataGridViewTextBoxColumn.Name = "issuedbywhomDataGridViewTextBoxColumn";
            // 
            // dateofissueDataGridViewTextBoxColumn
            // 
            this.dateofissueDataGridViewTextBoxColumn.DataPropertyName = "Date_of_issue";
            this.dateofissueDataGridViewTextBoxColumn.HeaderText = "Когда выдан";
            this.dateofissueDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dateofissueDataGridViewTextBoxColumn.Name = "dateofissueDataGridViewTextBoxColumn";
            // 
            // childsSNILSDataGridViewTextBoxColumn
            // 
            this.childsSNILSDataGridViewTextBoxColumn.DataPropertyName = "Childs_SNILS";
            this.childsSNILSDataGridViewTextBoxColumn.HeaderText = "Снилс ребенка";
            this.childsSNILSDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.childsSNILSDataGridViewTextBoxColumn.Name = "childsSNILSDataGridViewTextBoxColumn";
            // 
            // additionalEducationcertificatenumberDataGridViewTextBoxColumn
            // 
            this.additionalEducationcertificatenumberDataGridViewTextBoxColumn.DataPropertyName = "Additional_Education_certificate_number";
            this.additionalEducationcertificatenumberDataGridViewTextBoxColumn.HeaderText = "Номер сертификата доп. образования";
            this.additionalEducationcertificatenumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.additionalEducationcertificatenumberDataGridViewTextBoxColumn.Name = "additionalEducationcertificatenumberDataGridViewTextBoxColumn";
            // 
            // preventiveaccountingDataGridViewTextBoxColumn
            // 
            this.preventiveaccountingDataGridViewTextBoxColumn.DataPropertyName = "Preventive_accounting";
            this.preventiveaccountingDataGridViewTextBoxColumn.HeaderText = "Профилактический учет";
            this.preventiveaccountingDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.preventiveaccountingDataGridViewTextBoxColumn.Name = "preventiveaccountingDataGridViewTextBoxColumn";
            // 
            // studentBindingSource
            // 
            this.studentBindingSource.DataMember = "Student";
            this.studentBindingSource.DataSource = this.student_databaseDataSet;
            // 
            // student_databaseDataSet
            // 
            this.student_databaseDataSet.DataSetName = "Student_databaseDataSet";
            this.student_databaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // studentTableAdapter
            // 
            this.studentTableAdapter.ClearBeforeFill = true;
            // 
            // Filtr
            // 
            this.Filtr.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Filtr.Location = new System.Drawing.Point(708, 12);
            this.Filtr.Name = "Filtr";
            this.Filtr.Size = new System.Drawing.Size(226, 74);
            this.Filtr.TabIndex = 7;
            this.Filtr.Text = "Фильтр";
            this.Filtr.UseVisualStyleBackColor = true;
            this.Filtr.Click += new System.EventHandler(this.Filtr_Click);
            // 
            // btnExportToExcel
            // 
            this.btnExportToExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExportToExcel.Location = new System.Drawing.Point(940, 12);
            this.btnExportToExcel.Name = "btnExportToExcel";
            this.btnExportToExcel.Size = new System.Drawing.Size(226, 74);
            this.btnExportToExcel.TabIndex = 8;
            this.btnExportToExcel.Text = "Вывод в Excel ";
            this.btnExportToExcel.UseVisualStyleBackColor = true;
            this.btnExportToExcel.Click += new System.EventHandler(this.btnExportToExcel_Click);
            // 
            // Student
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1127, 643);
            this.Controls.Add(this.btnExportToExcel);
            this.Controls.Add(this.Filtr);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.All_Directions);
            this.Controls.Add(this.Direction);
            this.Controls.Add(this.Parents_of_students);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Add);
            this.Name = "Student";
            this.Text = "Учащиеся";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Student_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.Button Parents_of_students;
        private System.Windows.Forms.Button Direction;
        private System.Windows.Forms.Button All_Directions;
        private System.Windows.Forms.DataGridView dataGridView1;
        private Student_databaseDataSet student_databaseDataSet;
        private System.Windows.Forms.BindingSource studentBindingSource;
        private Student_databaseDataSetTableAdapters.StudentTableAdapter studentTableAdapter;
        private System.Windows.Forms.Button Filtr;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentFIODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentsageDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentsdateofbirthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn educationalinstitutionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn schoolclassDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn seriesandnumberofthechildsdocumentDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn issuedbywhomDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateofissueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn childsSNILSDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn additionalEducationcertificatenumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn preventiveaccountingDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnExportToExcel;
    }
}

