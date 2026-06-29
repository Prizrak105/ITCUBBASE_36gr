namespace IT_cub_Base_student
{
    partial class All_Directions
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.allDirectionsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.student_databaseDataSet = new IT_cub_Base_student.Student_databaseDataSet();
            this.Direction = new System.Windows.Forms.Button();
            this.Parents_of_students = new System.Windows.Forms.Button();
            this.Student = new System.Windows.Forms.Button();
            this.Save = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.Add = new System.Windows.Forms.Button();
            this.all_DirectionsTableAdapter = new IT_cub_Base_student.Student_databaseDataSetTableAdapters.All_DirectionsTableAdapter();
            this.allDirectionIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DirectionType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDirectionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeDirectionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.allDirectionsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet)).BeginInit();
            this.SuspendLayout();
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
            this.allDirectionIDDataGridViewTextBoxColumn,
            this.DirectionType,
            this.nameDirectionDataGridViewTextBoxColumn,
            this.typeDirectionDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.allDirectionsBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 92);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1013, 458);
            this.dataGridView1.TabIndex = 14;
            // 
            // allDirectionsBindingSource
            // 
            this.allDirectionsBindingSource.DataMember = "All_Directions";
            this.allDirectionsBindingSource.DataSource = this.student_databaseDataSet;
            // 
            // student_databaseDataSet
            // 
            this.student_databaseDataSet.DataSetName = "Student_databaseDataSet";
            this.student_databaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Direction
            // 
            this.Direction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.Direction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Direction.Location = new System.Drawing.Point(692, 557);
            this.Direction.Name = "Direction";
            this.Direction.Size = new System.Drawing.Size(334, 74);
            this.Direction.TabIndex = 13;
            this.Direction.Text = "Перейти на таблицу выбранных направлений";
            this.Direction.UseVisualStyleBackColor = true;
            this.Direction.Click += new System.EventHandler(this.Direction_Click);
            // 
            // Parents_of_students
            // 
            this.Parents_of_students.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.Parents_of_students.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Parents_of_students.Location = new System.Drawing.Point(352, 557);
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
            this.Student.Location = new System.Drawing.Point(12, 557);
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
            this.Save.Location = new System.Drawing.Point(476, 12);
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
            this.Delete.Location = new System.Drawing.Point(244, 12);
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
            this.Add.Location = new System.Drawing.Point(12, 12);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(226, 74);
            this.Add.TabIndex = 8;
            this.Add.Text = "Добавить новую строку";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // all_DirectionsTableAdapter
            // 
            this.all_DirectionsTableAdapter.ClearBeforeFill = true;
            // 
            // allDirectionIDDataGridViewTextBoxColumn
            // 
            this.allDirectionIDDataGridViewTextBoxColumn.DataPropertyName = "AllDirectionID";
            this.allDirectionIDDataGridViewTextBoxColumn.HeaderText = "ID Направлений";
            this.allDirectionIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.allDirectionIDDataGridViewTextBoxColumn.Name = "allDirectionIDDataGridViewTextBoxColumn";
            // 
            // DirectionType
            // 
            this.DirectionType.DataPropertyName = "AllDirectionID";
            this.DirectionType.HeaderText = "Направления";
            this.DirectionType.MinimumWidth = 6;
            this.DirectionType.Name = "DirectionType";
            // 
            // nameDirectionDataGridViewTextBoxColumn
            // 
            this.nameDirectionDataGridViewTextBoxColumn.DataPropertyName = "Name_Direction";
            this.nameDirectionDataGridViewTextBoxColumn.HeaderText = "Программы обучения";
            this.nameDirectionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameDirectionDataGridViewTextBoxColumn.Name = "nameDirectionDataGridViewTextBoxColumn";
            // 
            // typeDirectionDataGridViewTextBoxColumn
            // 
            this.typeDirectionDataGridViewTextBoxColumn.DataPropertyName = "Type_Direction";
            this.typeDirectionDataGridViewTextBoxColumn.HeaderText = "Тип направления";
            this.typeDirectionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.typeDirectionDataGridViewTextBoxColumn.Name = "typeDirectionDataGridViewTextBoxColumn";
            // 
            // All_Directions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1037, 645);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.Direction);
            this.Controls.Add(this.Parents_of_students);
            this.Controls.Add(this.Student);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Add);
            this.Name = "All_Directions";
            this.Text = "Все направления";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.All_Directions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.allDirectionsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_databaseDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button Direction;
        private System.Windows.Forms.Button Parents_of_students;
        private System.Windows.Forms.Button Student;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.Button Add;
        private Student_databaseDataSet student_databaseDataSet;
        private System.Windows.Forms.BindingSource allDirectionsBindingSource;
        private Student_databaseDataSetTableAdapters.All_DirectionsTableAdapter all_DirectionsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn allDirectionIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DirectionType;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDirectionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeDirectionDataGridViewTextBoxColumn;
    }
}