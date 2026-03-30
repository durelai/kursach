namespace MaterialAccounting
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblNum      = new System.Windows.Forms.Label();
            this.lblDate     = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.lblGood     = new System.Windows.Forms.Label();
            this.lblQty      = new System.Windows.Forms.Label();
            this.txtNum      = new System.Windows.Forms.TextBox();
            this.txtQty      = new System.Windows.Forms.TextBox();
            this.dtpDate     = new System.Windows.Forms.DateTimePicker();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.cmbGood     = new System.Windows.Forms.ComboBox();
            this.btnAdd      = new System.Windows.Forms.Button();
            this.btnClear    = new System.Windows.Forms.Button();
            this.dgvIncoming = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncoming)).BeginInit();
            this.SuspendLayout();

            this.lblNum.AutoSize = true;      this.lblNum.Location      = new System.Drawing.Point(12, 18);  this.lblNum.Text      = "№ накладной:";
            this.lblDate.AutoSize = true;     this.lblDate.Location     = new System.Drawing.Point(12, 50);  this.lblDate.Text     = "Дата поставки:";
            this.lblSupplier.AutoSize = true; this.lblSupplier.Location = new System.Drawing.Point(12, 82);  this.lblSupplier.Text = "Поставщик:";
            this.lblEmployee.AutoSize = true; this.lblEmployee.Location = new System.Drawing.Point(12, 114); this.lblEmployee.Text = "Приёмщик:";
            this.lblGood.AutoSize = true;     this.lblGood.Location     = new System.Drawing.Point(12, 146); this.lblGood.Text     = "Товар:";
            this.lblQty.AutoSize = true;      this.lblQty.Location      = new System.Drawing.Point(12, 178); this.lblQty.Text      = "Количество:";

            this.txtNum.Location = new System.Drawing.Point(155, 14); this.txtNum.Size = new System.Drawing.Size(140, 22); this.txtNum.TabIndex = 0;
            this.txtQty.Location = new System.Drawing.Point(155, 174); this.txtQty.Size = new System.Drawing.Size(100, 22); this.txtQty.TabIndex = 5;

            this.dtpDate.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(155, 46);
            this.dtpDate.Size     = new System.Drawing.Size(160, 22);

            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.Location      = new System.Drawing.Point(155, 78);
            this.cmbSupplier.Size          = new System.Drawing.Size(260, 22);
            this.cmbSupplier.TabIndex      = 2;

            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.Location      = new System.Drawing.Point(155, 110);
            this.cmbEmployee.Size          = new System.Drawing.Size(260, 22);
            this.cmbEmployee.TabIndex      = 3;

            this.cmbGood.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGood.Location      = new System.Drawing.Point(155, 142);
            this.cmbGood.Size          = new System.Drawing.Size(260, 22);
            this.cmbGood.TabIndex      = 4;

            this.btnAdd.Location  = new System.Drawing.Point(12, 212); this.btnAdd.Size = new System.Drawing.Size(84, 28);
            this.btnAdd.Text      = "Добавить"; this.btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAdd.ForeColor = System.Drawing.Color.White; this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Click    += new System.EventHandler(this.btnAdd_Click);

            this.btnClear.Location  = new System.Drawing.Point(102, 212); this.btnClear.Size = new System.Drawing.Size(84, 28);
            this.btnClear.Text      = "Очистить"; this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.btnClear.ForeColor = System.Drawing.Color.White; this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Click    += new System.EventHandler(this.btnClear_Click);

            this.dgvIncoming.AllowUserToAddRows  = false;
            this.dgvIncoming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIncoming.BackgroundColor     = System.Drawing.Color.White;
            this.dgvIncoming.Location            = new System.Drawing.Point(12, 252);
            this.dgvIncoming.Size                = new System.Drawing.Size(620, 180);
            this.dgvIncoming.RowHeadersVisible   = false;
            this.dgvIncoming.SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIncoming.Anchor              = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                                                 | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            this.ClientSize    = new System.Drawing.Size(660, 460);
            this.Font          = new System.Drawing.Font("Segoe UI", 9F);
            this.Name          = "Form3";
            this.Text          = "Приходные накладные";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblNum);   this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblSupplier); this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.lblGood);  this.Controls.Add(this.lblQty);
            this.Controls.Add(this.txtNum);   this.Controls.Add(this.txtQty);
            this.Controls.Add(this.dtpDate);  this.Controls.Add(this.cmbSupplier);
            this.Controls.Add(this.cmbEmployee); this.Controls.Add(this.cmbGood);
            this.Controls.Add(this.btnAdd);   this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvIncoming);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncoming)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label        lblNum, lblDate, lblSupplier, lblEmployee, lblGood, lblQty;
        private System.Windows.Forms.TextBox      txtNum, txtQty;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox     cmbSupplier, cmbEmployee, cmbGood;
        private System.Windows.Forms.Button       btnAdd, btnClear;
        private System.Windows.Forms.DataGridView dgvIncoming;
    }
}
