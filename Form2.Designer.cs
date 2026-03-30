namespace MaterialAccounting
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblCode   = new System.Windows.Forms.Label();
            this.lblHead   = new System.Windows.Forms.Label();
            this.txtCode   = new System.Windows.Forms.TextBox();
            this.txtHead   = new System.Windows.Forms.TextBox();
            this.btnAdd    = new System.Windows.Forms.Button();
            this.btnEdit   = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear  = new System.Windows.Forms.Button();
            this.dgvDepts  = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepts)).BeginInit();
            this.SuspendLayout();

            // lblCode
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(12, 18);
            this.lblCode.Text     = "Номер подразделения:";

            // lblHead
            this.lblHead.AutoSize = true;
            this.lblHead.Location = new System.Drawing.Point(12, 50);
            this.lblHead.Text     = "ФИО ответственного:";

            // txtCode
            this.txtCode.Location = new System.Drawing.Point(190, 14);
            this.txtCode.Size     = new System.Drawing.Size(120, 22);
            this.txtCode.TabIndex = 0;

            // txtHead
            this.txtHead.Location = new System.Drawing.Point(190, 46);
            this.txtHead.Size     = new System.Drawing.Size(280, 22);
            this.txtHead.TabIndex = 1;

            // btnAdd
            this.btnAdd.Location  = new System.Drawing.Point(12, 86);
            this.btnAdd.Size      = new System.Drawing.Size(84, 28);
            this.btnAdd.Text      = "Добавить";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Click    += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Location  = new System.Drawing.Point(102, 86);
            this.btnEdit.Size      = new System.Drawing.Size(84, 28);
            this.btnEdit.Text      = "Изменить";
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(16, 110, 190);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Click    += new System.EventHandler(this.btnEdit_Click);

            // btnDelete
            this.btnDelete.Location  = new System.Drawing.Point(192, 86);
            this.btnDelete.Size      = new System.Drawing.Size(84, 28);
            this.btnDelete.Text      = "Удалить";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Click    += new System.EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.Location  = new System.Drawing.Point(282, 86);
            this.btnClear.Size      = new System.Drawing.Size(84, 28);
            this.btnClear.Text      = "Очистить";
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Click    += new System.EventHandler(this.btnClear_Click);

            // dgvDepts
            this.dgvDepts.AllowUserToAddRows  = false;
            this.dgvDepts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDepts.BackgroundColor     = System.Drawing.Color.White;
            this.dgvDepts.Location            = new System.Drawing.Point(12, 126);
            this.dgvDepts.Size                = new System.Drawing.Size(560, 240);
            this.dgvDepts.RowHeadersVisible   = false;
            this.dgvDepts.SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDepts.Anchor              = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                                              | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvDepts.CellClick          += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDepts_CellClick);

            // Form2
            this.ClientSize    = new System.Drawing.Size(600, 400);
            this.Font          = new System.Drawing.Font("Segoe UI", 9F);
            this.Name          = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "Цеха и участки";
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.lblHead);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.txtHead);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvDepts);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label        lblCode;
        private System.Windows.Forms.Label        lblHead;
        private System.Windows.Forms.TextBox      txtCode;
        private System.Windows.Forms.TextBox      txtHead;
        private System.Windows.Forms.Button       btnAdd;
        private System.Windows.Forms.Button       btnEdit;
        private System.Windows.Forms.Button       btnDelete;
        private System.Windows.Forms.Button       btnClear;
        private System.Windows.Forms.DataGridView dgvDepts;
    }
}
