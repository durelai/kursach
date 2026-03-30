namespace MaterialAccounting
{
    partial class Form7
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grp1 = new GroupBox();
            lblFrom1 = new Label();
            dtp1From = new DateTimePicker();
            lblTo1 = new Label();
            dtp1To = new DateTimePicker();
            btnReport1 = new Button();
            grp2 = new GroupBox();
            lblWarehouse = new Label();
            cmbWarehouse = new ComboBox();
            btnReport2 = new Button();
            grp3 = new GroupBox();
            lblDept = new Label();
            cmbDept = new ComboBox();
            lblFrom3 = new Label();
            dtp3From = new DateTimePicker();
            lblTo3 = new Label();
            dtp3To = new DateTimePicker();
            btnReport3 = new Button();
            lblResultTitle = new Label();
            dgvResult = new DataGridView();
            grp1.SuspendLayout();
            grp2.SuspendLayout();
            grp3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResult).BeginInit();
            SuspendLayout();
            // 
            // grp1
            // 
            grp1.Controls.Add(lblFrom1);
            grp1.Controls.Add(dtp1From);
            grp1.Controls.Add(lblTo1);
            grp1.Controls.Add(dtp1To);
            grp1.Controls.Add(btnReport1);
            grp1.Location = new Point(12, 10);
            grp1.Name = "grp1";
            grp1.Size = new Size(660, 62);
            grp1.TabIndex = 0;
            grp1.TabStop = false;
            grp1.Text = "Отчёт 1: Потребители с суммами платежей";
            // 
            // lblFrom1
            // 
            lblFrom1.AutoSize = true;
            lblFrom1.Location = new Point(8, 28);
            lblFrom1.Name = "lblFrom1";
            lblFrom1.Size = new Size(19, 20);
            lblFrom1.TabIndex = 0;
            lblFrom1.Text = "с:";
            // 
            // dtp1From
            // 
            dtp1From.Format = DateTimePickerFormat.Short;
            dtp1From.Location = new Point(28, 24);
            dtp1From.Name = "dtp1From";
            dtp1From.Size = new Size(110, 27);
            dtp1From.TabIndex = 1;
            // 
            // lblTo1
            // 
            lblTo1.AutoSize = true;
            lblTo1.Location = new Point(146, 28);
            lblTo1.Name = "lblTo1";
            lblTo1.Size = new Size(30, 20);
            lblTo1.TabIndex = 2;
            lblTo1.Text = "по:";
            // 
            // dtp1To
            // 
            dtp1To.Format = DateTimePickerFormat.Short;
            dtp1To.Location = new Point(168, 24);
            dtp1To.Name = "dtp1To";
            dtp1To.Size = new Size(110, 27);
            dtp1To.TabIndex = 3;
            // 
            // btnReport1
            // 
            btnReport1.BackColor = Color.FromArgb(0, 120, 212);
            btnReport1.FlatStyle = FlatStyle.Flat;
            btnReport1.ForeColor = Color.White;
            btnReport1.Location = new Point(290, 22);
            btnReport1.Name = "btnReport1";
            btnReport1.Size = new Size(126, 29);
            btnReport1.TabIndex = 4;
            btnReport1.Text = "Сформировать";
            btnReport1.UseVisualStyleBackColor = false;
            btnReport1.Click += btnReport1_Click;
            // 
            // grp2
            // 
            grp2.Controls.Add(lblWarehouse);
            grp2.Controls.Add(cmbWarehouse);
            grp2.Controls.Add(btnReport2);
            grp2.Location = new Point(12, 82);
            grp2.Name = "grp2";
            grp2.Size = new Size(660, 58);
            grp2.TabIndex = 1;
            grp2.TabStop = false;
            grp2.Text = "Отчёт 2: Товары на складе";
            // 
            // lblWarehouse
            // 
            lblWarehouse.AutoSize = true;
            lblWarehouse.Location = new Point(8, 26);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Size = new Size(73, 20);
            lblWarehouse.TabIndex = 0;
            lblWarehouse.Text = "Склад №:";
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWarehouse.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cmbWarehouse.Location = new Point(75, 22);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(80, 28);
            cmbWarehouse.TabIndex = 1;
            // 
            // btnReport2
            // 
            btnReport2.BackColor = Color.FromArgb(0, 120, 212);
            btnReport2.FlatStyle = FlatStyle.Flat;
            btnReport2.ForeColor = Color.White;
            btnReport2.Location = new Point(170, 20);
            btnReport2.Name = "btnReport2";
            btnReport2.Size = new Size(124, 30);
            btnReport2.TabIndex = 2;
            btnReport2.Text = "Сформировать";
            btnReport2.UseVisualStyleBackColor = false;
            btnReport2.Click += btnReport2_Click;
            // 
            // grp3
            // 
            grp3.Controls.Add(lblDept);
            grp3.Controls.Add(cmbDept);
            grp3.Controls.Add(lblFrom3);
            grp3.Controls.Add(dtp3From);
            grp3.Controls.Add(lblTo3);
            grp3.Controls.Add(dtp3To);
            grp3.Controls.Add(btnReport3);
            grp3.Location = new Point(12, 150);
            grp3.Name = "grp3";
            grp3.Size = new Size(660, 62);
            grp3.TabIndex = 2;
            grp3.TabStop = false;
            grp3.Text = "Отчёт 3: Запросы подразделений";
            // 
            // lblDept
            // 
            lblDept.AutoSize = true;
            lblDept.Location = new Point(8, 28);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(110, 20);
            lblDept.TabIndex = 0;
            lblDept.Text = "№ подраздел.:";
            // 
            // cmbDept
            // 
            cmbDept.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDept.Location = new Point(110, 24);
            cmbDept.Name = "cmbDept";
            cmbDept.Size = new Size(80, 28);
            cmbDept.TabIndex = 1;
            // 
            // lblFrom3
            // 
            lblFrom3.AutoSize = true;
            lblFrom3.Location = new Point(200, 28);
            lblFrom3.Name = "lblFrom3";
            lblFrom3.Size = new Size(19, 20);
            lblFrom3.TabIndex = 2;
            lblFrom3.Text = "с:";
            // 
            // dtp3From
            // 
            dtp3From.Format = DateTimePickerFormat.Short;
            dtp3From.Location = new Point(215, 24);
            dtp3From.Name = "dtp3From";
            dtp3From.Size = new Size(110, 27);
            dtp3From.TabIndex = 3;
            // 
            // lblTo3
            // 
            lblTo3.AutoSize = true;
            lblTo3.Location = new Point(333, 28);
            lblTo3.Name = "lblTo3";
            lblTo3.Size = new Size(30, 20);
            lblTo3.TabIndex = 4;
            lblTo3.Text = "по:";
            // 
            // dtp3To
            // 
            dtp3To.Format = DateTimePickerFormat.Short;
            dtp3To.Location = new Point(353, 24);
            dtp3To.Name = "dtp3To";
            dtp3To.Size = new Size(110, 27);
            dtp3To.TabIndex = 5;
            // 
            // btnReport3
            // 
            btnReport3.BackColor = Color.FromArgb(0, 120, 212);
            btnReport3.FlatStyle = FlatStyle.Flat;
            btnReport3.ForeColor = Color.White;
            btnReport3.Location = new Point(474, 22);
            btnReport3.Name = "btnReport3";
            btnReport3.Size = new Size(127, 30);
            btnReport3.TabIndex = 6;
            btnReport3.Text = "Сформировать";
            btnReport3.UseVisualStyleBackColor = false;
            btnReport3.Click += btnReport3_Click;
            // 
            // lblResultTitle
            // 
            lblResultTitle.AutoSize = true;
            lblResultTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultTitle.Location = new Point(12, 225);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(83, 20);
            lblResultTitle.TabIndex = 3;
            lblResultTitle.Text = "Результат:";
            // 
            // dgvResult
            // 
            dgvResult.AllowUserToAddRows = false;
            dgvResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResult.BackgroundColor = Color.White;
            dgvResult.ColumnHeadersHeight = 29;
            dgvResult.Location = new Point(12, 245);
            dgvResult.Name = "dgvResult";
            dgvResult.RowHeadersVisible = false;
            dgvResult.RowHeadersWidth = 51;
            dgvResult.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResult.Size = new Size(660, 250);
            dgvResult.TabIndex = 0;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 520);
            Controls.Add(grp1);
            Controls.Add(grp2);
            Controls.Add(grp3);
            Controls.Add(lblResultTitle);
            Controls.Add(dgvResult);
            Name = "Form7";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отчёты";
            grp1.ResumeLayout(false);
            grp1.PerformLayout();
            grp2.ResumeLayout(false);
            grp2.PerformLayout();
            grp3.ResumeLayout(false);
            grp3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.GroupBox      grp1, grp2, grp3;
        private System.Windows.Forms.Label         lblFrom1, lblTo1, lblWarehouse, lblDept, lblFrom3, lblTo3, lblResultTitle;
        private System.Windows.Forms.DateTimePicker dtp1From, dtp1To, dtp3From, dtp3To;
        private System.Windows.Forms.ComboBox      cmbWarehouse, cmbDept;
        private System.Windows.Forms.Button        btnReport1, btnReport2, btnReport3;
        private System.Windows.Forms.DataGridView  dgvResult;
    }
}
