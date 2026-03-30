namespace MaterialAccounting
{
    partial class Form5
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
            lblReqNum   = new System.Windows.Forms.Label();
            lblConsumer = new System.Windows.Forms.Label();
            lblGood     = new System.Windows.Forms.Label();
            lblQty      = new System.Windows.Forms.Label();
            lblDate     = new System.Windows.Forms.Label();
            txtReqNum   = new System.Windows.Forms.TextBox();
            txtQty      = new System.Windows.Forms.TextBox();
            cmbConsumer = new System.Windows.Forms.ComboBox();
            cmbGood     = new System.Windows.Forms.ComboBox();
            dtpDate     = new System.Windows.Forms.DateTimePicker();
            btnAdd      = new System.Windows.Forms.Button();
            btnDelete   = new System.Windows.Forms.Button();
            btnClear    = new System.Windows.Forms.Button();
            dgvExpense  = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvExpense).BeginInit();
            SuspendLayout();

            lblReqNum.AutoSize = true;   lblReqNum.Location   = new System.Drawing.Point(12, 18);  lblReqNum.Text   = "№ плат. требования:";
            lblConsumer.AutoSize = true; lblConsumer.Location = new System.Drawing.Point(12, 50);  lblConsumer.Text = "Потребитель:";
            lblGood.AutoSize = true;     lblGood.Location     = new System.Drawing.Point(12, 82);  lblGood.Text     = "Товар:";
            lblQty.AutoSize = true;      lblQty.Location      = new System.Drawing.Point(12, 114); lblQty.Text      = "Количество:";
            lblDate.AutoSize = true;     lblDate.Location     = new System.Drawing.Point(12, 146); lblDate.Text     = "Дата реализации:";

            txtReqNum.Location = new System.Drawing.Point(175, 14);  txtReqNum.Name = "txtReqNum"; txtReqNum.Size = new System.Drawing.Size(160, 27); txtReqNum.TabIndex = 0;
            txtQty.Location    = new System.Drawing.Point(175, 110); txtQty.Name    = "txtQty";    txtQty.Size    = new System.Drawing.Size(100, 27); txtQty.TabIndex    = 3;

            cmbConsumer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbConsumer.Location = new System.Drawing.Point(175, 46); cmbConsumer.Name = "cmbConsumer"; cmbConsumer.Size = new System.Drawing.Size(260, 28); cmbConsumer.TabIndex = 1;

            cmbGood.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbGood.Location = new System.Drawing.Point(175, 78); cmbGood.Name = "cmbGood"; cmbGood.Size = new System.Drawing.Size(260, 28); cmbGood.TabIndex = 2;

            dtpDate.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDate.Location = new System.Drawing.Point(175, 142); dtpDate.Name = "dtpDate"; dtpDate.Size = new System.Drawing.Size(160, 27); dtpDate.TabIndex = 4;

            btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);    btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location  = new System.Drawing.Point(12, 186);  btnAdd.Name = "btnAdd";    btnAdd.Size = new System.Drawing.Size(84, 28); btnAdd.TabIndex = 5; btnAdd.Text = "Добавить"; btnAdd.Click += btnAdd_Click;

            btnDelete.BackColor = System.Drawing.Color.FromArgb(196, 43, 28); btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location  = new System.Drawing.Point(102, 186); btnDelete.Name = "btnDelete"; btnDelete.Size = new System.Drawing.Size(84, 28); btnDelete.TabIndex = 6; btnDelete.Text = "Удалить"; btnDelete.Click += btnDelete_Click;

            btnClear.BackColor = System.Drawing.Color.FromArgb(100, 100, 100); btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.Location  = new System.Drawing.Point(192, 186); btnClear.Name = "btnClear"; btnClear.Size = new System.Drawing.Size(84, 28); btnClear.TabIndex = 7; btnClear.Text = "Очистить"; btnClear.Click += btnClear_Click;

            dgvExpense.AllowUserToAddRows  = false;
            dgvExpense.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpense.BackgroundColor     = System.Drawing.Color.White;
            dgvExpense.Location            = new System.Drawing.Point(12, 226);
            dgvExpense.Name                = "dgvExpense";
            dgvExpense.RowHeadersVisible   = false;
            dgvExpense.SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvExpense.Size                = new System.Drawing.Size(620, 190);
            dgvExpense.TabIndex            = 8;
            dgvExpense.Anchor              = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                                           | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvExpense.CellClick          += dgvExpense_CellClick;
            dgvExpense.Columns.Add("col1", "ID");
            dgvExpense.Columns.Add("col2", "№ треб.");
            dgvExpense.Columns.Add("col3", "Потребитель ID");
            dgvExpense.Columns.Add("col4", "Товар ID");
            dgvExpense.Columns.Add("col5", "Кол-во");
            dgvExpense.Columns.Add("col6", "Дата");

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize          = new System.Drawing.Size(660, 440);
            Controls.Add(lblReqNum); Controls.Add(lblConsumer); Controls.Add(lblGood);
            Controls.Add(lblQty);    Controls.Add(lblDate);
            Controls.Add(txtReqNum); Controls.Add(txtQty);
            Controls.Add(cmbConsumer); Controls.Add(cmbGood); Controls.Add(dtpDate);
            Controls.Add(btnAdd); Controls.Add(btnDelete); Controls.Add(btnClear);
            Controls.Add(dgvExpense);
            Name          = "Form5";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text          = "Расход (реализация)";
            ((System.ComponentModel.ISupportInitialize)dgvExpense).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label           lblReqNum, lblConsumer, lblGood, lblQty, lblDate;
        private System.Windows.Forms.TextBox         txtReqNum, txtQty;
        private System.Windows.Forms.ComboBox        cmbConsumer, cmbGood;
        private System.Windows.Forms.DateTimePicker  dtpDate;
        private System.Windows.Forms.Button          btnAdd, btnDelete, btnClear;
        private System.Windows.Forms.DataGridView    dgvExpense;
    }
}
