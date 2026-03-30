namespace MaterialAccounting
{
    partial class Form4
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
            lblWarehouse = new System.Windows.Forms.Label();
            lblInvoice   = new System.Windows.Forms.Label();
            cmbWarehouse = new System.Windows.Forms.ComboBox();
            cmbInvoice   = new System.Windows.Forms.ComboBox();
            btnAdd       = new System.Windows.Forms.Button();
            btnDelete    = new System.Windows.Forms.Button();
            btnClear     = new System.Windows.Forms.Button();
            dgvStorage   = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStorage).BeginInit();
            SuspendLayout();

            lblWarehouse.AutoSize = true;
            lblWarehouse.Location = new System.Drawing.Point(12, 18);
            lblWarehouse.Name     = "lblWarehouse";
            lblWarehouse.Text     = "Номер склада:";

            lblInvoice.AutoSize = true;
            lblInvoice.Location = new System.Drawing.Point(12, 50);
            lblInvoice.Name     = "lblInvoice";
            lblInvoice.Text     = "Накладная:";

            cmbWarehouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbWarehouse.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cmbWarehouse.Location      = new System.Drawing.Point(130, 14);
            cmbWarehouse.Name          = "cmbWarehouse";
            cmbWarehouse.Size          = new System.Drawing.Size(80, 28);
            cmbWarehouse.TabIndex      = 0;
            cmbWarehouse.SelectedIndex = 0;

            cmbInvoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbInvoice.Location      = new System.Drawing.Point(130, 46);
            cmbInvoice.Name          = "cmbInvoice";
            cmbInvoice.Size          = new System.Drawing.Size(280, 28);
            cmbInvoice.TabIndex      = 1;

            btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location  = new System.Drawing.Point(12, 90);
            btnAdd.Name      = "btnAdd";
            btnAdd.Size      = new System.Drawing.Size(84, 28);
            btnAdd.TabIndex  = 2;
            btnAdd.Text      = "Добавить";
            btnAdd.Click    += btnAdd_Click;

            btnDelete.BackColor = System.Drawing.Color.FromArgb(196, 43, 28);
            btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location  = new System.Drawing.Point(102, 90);
            btnDelete.Name      = "btnDelete";
            btnDelete.Size      = new System.Drawing.Size(84, 28);
            btnDelete.TabIndex  = 3;
            btnDelete.Text      = "Удалить";
            btnDelete.Click    += btnDelete_Click;

            btnClear.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.Location  = new System.Drawing.Point(192, 90);
            btnClear.Name      = "btnClear";
            btnClear.Size      = new System.Drawing.Size(84, 28);
            btnClear.TabIndex  = 4;
            btnClear.Text      = "Очистить";
            btnClear.Click    += btnClear_Click;

            dgvStorage.AllowUserToAddRows  = false;
            dgvStorage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvStorage.BackgroundColor     = System.Drawing.Color.White;
            dgvStorage.Location            = new System.Drawing.Point(12, 130);
            dgvStorage.Name                = "dgvStorage";
            dgvStorage.RowHeadersVisible   = false;
            dgvStorage.SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvStorage.Size                = new System.Drawing.Size(540, 220);
            dgvStorage.TabIndex            = 5;
            dgvStorage.Anchor              = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                                           | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvStorage.CellClick          += dgvStorage_CellClick;
            dgvStorage.Columns.Add("col1", "ID записи");
            dgvStorage.Columns.Add("col2", "ID накладной");
            dgvStorage.Columns.Add("col3", "Номер склада");

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize          = new System.Drawing.Size(580, 380);
            Controls.Add(lblWarehouse);
            Controls.Add(lblInvoice);
            Controls.Add(cmbWarehouse);
            Controls.Add(cmbInvoice);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(dgvStorage);
            Name          = "Form4";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text          = "Хранение товара";
            ((System.ComponentModel.ISupportInitialize)dgvStorage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label        lblWarehouse;
        private System.Windows.Forms.Label        lblInvoice;
        private System.Windows.Forms.ComboBox     cmbWarehouse;
        private System.Windows.Forms.ComboBox     cmbInvoice;
        private System.Windows.Forms.Button       btnAdd;
        private System.Windows.Forms.Button       btnDelete;
        private System.Windows.Forms.Button       btnClear;
        private System.Windows.Forms.DataGridView dgvStorage;
    }
}
