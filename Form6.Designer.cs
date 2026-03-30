namespace MaterialAccounting
{
    partial class Form6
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
            lblDept     = new System.Windows.Forms.Label();
            lblGood     = new System.Windows.Forms.Label();
            lblQty      = new System.Windows.Forms.Label();
            lblDate     = new System.Windows.Forms.Label();
            cmbDept     = new System.Windows.Forms.ComboBox();
            cmbGood     = new System.Windows.Forms.ComboBox();
            txtQty      = new System.Windows.Forms.TextBox();
            dtpDate     = new System.Windows.Forms.DateTimePicker();
            btnAdd      = new System.Windows.Forms.Button();
            btnDelete   = new System.Windows.Forms.Button();
            btnClear    = new System.Windows.Forms.Button();
            dgvInternal = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvInternal).BeginInit();
            SuspendLayout();

            lblDept.AutoSize = true; lblDept.Location = new System.Drawing.Point(12, 18);  lblDept.Name = "lblDept"; lblDept.Text = "Подразделение:";
            lblGood.AutoSize = true; lblGood.Location = new System.Drawing.Point(12, 50);  lblGood.Name = "lblGood"; lblGood.Text = "Товар:";
            lblQty.AutoSize  = true; lblQty.Location  = new System.Drawing.Point(12, 82);  lblQty.Name  = "lblQty";  lblQty.Text  = "Количество:";
            lblDate.AutoSize = true; lblDate.Location = new System.Drawing.Point(12, 114); lblDate.Name = "lblDate"; lblDate.Text = "Дата:";

            cmbDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbDept.Location = new System.Drawing.Point(155, 14); cmbDept.Name = "cmbDept"; cmbDept.Size = new System.Drawing.Size(260, 28); cmbDept.TabIndex = 0;

            cmbGood.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbGood.Location = new System.Drawing.Point(155, 46); cmbGood.Name = "cmbGood"; cmbGood.Size = new System.Drawing.Size(260, 28); cmbGood.TabIndex = 1;

            txtQty.Location = new System.Drawing.Point(155, 78);  txtQty.Name = "txtQty";  txtQty.Size = new System.Drawing.Size(100, 27); txtQty.TabIndex = 2;

            dtpDate.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDate.Location = new System.Drawing.Point(155, 110); dtpDate.Name = "dtpDate"; dtpDate.Size = new System.Drawing.Size(160, 27); dtpDate.TabIndex = 3;

            btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);    btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location  = new System.Drawing.Point(12, 154);  btnAdd.Name = "btnAdd";    btnAdd.Size = new System.Drawing.Size(84, 28); btnAdd.TabIndex = 4; btnAdd.Text = "Добавить"; btnAdd.Click += btnAdd_Click;

            btnDelete.BackColor = System.Drawing.Color.FromArgb(196, 43, 28); btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location  = new System.Drawing.Point(102, 154); btnDelete.Name = "btnDelete"; btnDelete.Size = new System.Drawing.Size(84, 28); btnDelete.TabIndex = 5; btnDelete.Text = "Удалить"; btnDelete.Click += btnDelete_Click;

            btnClear.BackColor = System.Drawing.Color.FromArgb(100, 100, 100); btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.Location  = new System.Drawing.Point(192, 154); btnClear.Name = "btnClear"; btnClear.Size = new System.Drawing.Size(84, 28); btnClear.TabIndex = 6; btnClear.Text = "Очистить"; btnClear.Click += btnClear_Click;

            dgvInternal.AllowUserToAddRows  = false;
            dgvInternal.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvInternal.BackgroundColor     = System.Drawing.Color.White;
            dgvInternal.Location            = new System.Drawing.Point(12, 194);
            dgvInternal.Name                = "dgvInternal";
            dgvInternal.RowHeadersVisible   = false;
            dgvInternal.SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvInternal.Size                = new System.Drawing.Size(580, 190);
            dgvInternal.TabIndex            = 7;
            dgvInternal.Anchor              = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                                            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvInternal.CellClick          += dgvInternal_CellClick;
            dgvInternal.Columns.Add("col1", "ID");
            dgvInternal.Columns.Add("col2", "Подразделение №");
            dgvInternal.Columns.Add("col3", "Товар ID");
            dgvInternal.Columns.Add("col4", "Кол-во");
            dgvInternal.Columns.Add("col5", "Дата");

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize          = new System.Drawing.Size(620, 410);
            Controls.Add(lblDept); Controls.Add(lblGood); Controls.Add(lblQty); Controls.Add(lblDate);
            Controls.Add(cmbDept); Controls.Add(cmbGood); Controls.Add(txtQty); Controls.Add(dtpDate);
            Controls.Add(btnAdd);  Controls.Add(btnDelete); Controls.Add(btnClear);
            Controls.Add(dgvInternal);
            Name          = "Form6";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text          = "Внутренний расход";
            ((System.ComponentModel.ISupportInitialize)dgvInternal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label          lblDept, lblGood, lblQty, lblDate;
        private System.Windows.Forms.ComboBox       cmbDept, cmbGood;
        private System.Windows.Forms.TextBox        txtQty;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button         btnAdd, btnDelete, btnClear;
        private System.Windows.Forms.DataGridView   dgvInternal;
    }
}
