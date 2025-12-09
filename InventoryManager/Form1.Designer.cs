namespace InventoryManager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            Add = new Button();
            Update = new Button();
            checkBox1 = new CheckBox();
            Remove = new Button();
            ClearAll = new Button();
            comboBox2 = new ComboBox();
            textBox3 = new TextBox();
            ApplyFilter = new Button();
            ResetFilter = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Silver;
            textBox1.Location = new Point(4, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(361, 23);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ActiveBorder;
            textBox2.Location = new Point(4, 32);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(361, 23);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.GradientInactiveCaption;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(371, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(361, 23);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // numericUpDown1
            // 
            numericUpDown1.BackColor = SystemColors.GradientInactiveCaption;
            numericUpDown1.Location = new Point(372, 32);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(360, 23);
            numericUpDown1.TabIndex = 3;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // Add
            // 
            Add.BackColor = SystemColors.ActiveCaption;
            Add.ForeColor = SystemColors.ActiveCaptionText;
            Add.ImageAlign = ContentAlignment.BottomRight;
            Add.Location = new Point(4, 61);
            Add.Name = "Add";
            Add.Size = new Size(128, 23);
            Add.TabIndex = 4;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // Update
            // 
            Update.BackColor = SystemColors.ActiveCaption;
            Update.Location = new Point(607, 61);
            Update.Name = "Update";
            Update.Size = new Size(125, 23);
            Update.TabIndex = 5;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(4, 102);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(83, 19);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Remove
            // 
            Remove.BackColor = Color.Salmon;
            Remove.Location = new Point(4, 126);
            Remove.Name = "Remove";
            Remove.Size = new Size(75, 23);
            Remove.TabIndex = 7;
            Remove.Text = "Remove";
            Remove.UseVisualStyleBackColor = false;
            Remove.Click += Remove_Click;
            // 
            // ClearAll
            // 
            ClearAll.BackColor = SystemColors.InactiveCaption;
            ClearAll.Location = new Point(4, 155);
            ClearAll.Name = "ClearAll";
            ClearAll.Size = new Size(75, 23);
            ClearAll.TabIndex = 8;
            ClearAll.Text = "ClearAll";
            ClearAll.UseVisualStyleBackColor = false;
            ClearAll.Click += ClearAll_Click;
            // 
            // comboBox2
            // 
            comboBox2.BackColor = SystemColors.GradientInactiveCaption;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(153, 102);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(371, 23);
            comboBox2.TabIndex = 9;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.ScrollBar;
            textBox3.Location = new Point(153, 131);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(371, 23);
            textBox3.TabIndex = 10;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // ApplyFilter
            // 
            ApplyFilter.BackColor = Color.FromArgb(192, 192, 255);
            ApplyFilter.Location = new Point(153, 160);
            ApplyFilter.Name = "ApplyFilter";
            ApplyFilter.Size = new Size(87, 23);
            ApplyFilter.TabIndex = 11;
            ApplyFilter.Text = "ApplyFilter";
            ApplyFilter.UseVisualStyleBackColor = false;
            ApplyFilter.Click += ApplyFilter_Click;
            // 
            // ResetFilter
            // 
            ResetFilter.BackColor = Color.FromArgb(192, 255, 192);
            ResetFilter.Location = new Point(246, 160);
            ResetFilter.Name = "ResetFilter";
            ResetFilter.Size = new Size(87, 23);
            ResetFilter.TabIndex = 12;
            ResetFilter.Text = "ResetFilter";
            ResetFilter.UseVisualStyleBackColor = false;
            ResetFilter.Click += ResetFilter_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.GradientInactiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(339, 160);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(430, 286);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 426);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 14;
            label1.Text = "label1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(750, 426);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 15;
            label2.Text = "label2";
            label2.Click += label2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(ResetFilter);
            Controls.Add(ApplyFilter);
            Controls.Add(textBox3);
            Controls.Add(comboBox2);
            Controls.Add(ClearAll);
            Controls.Add(Remove);
            Controls.Add(checkBox1);
            Controls.Add(Update);
            Controls.Add(Add);
            Controls.Add(numericUpDown1);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private NumericUpDown numericUpDown1;
        private Button Add;
        private Button Update;
        private CheckBox checkBox1;
        private Button Remove;
        private Button ClearAll;
        private ComboBox comboBox2;
        private TextBox textBox3;
        private Button ApplyFilter;
        private Button ResetFilter;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
    }
}
