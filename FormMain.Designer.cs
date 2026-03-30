namespace MaterialAccounting
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle   = new System.Windows.Forms.Label();
            this.lblSub     = new System.Windows.Forms.Label();
            this.btnGoods    = new System.Windows.Forms.Button();
            this.btnDepts    = new System.Windows.Forms.Button();
            this.btnIncoming = new System.Windows.Forms.Button();
            this.btnStorage  = new System.Windows.Forms.Button();
            this.btnExpense  = new System.Windows.Forms.Button();
            this.btnInternal = new System.Windows.Forms.Button();
            this.btnReports  = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTitle.Location  = new System.Drawing.Point(20, 18);
            this.lblTitle.Name      = "lblTitle";
            this.lblTitle.Size      = new System.Drawing.Size(340, 26);
            this.lblTitle.Text      = "Учёт материальных ценностей";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSub
            this.lblSub.ForeColor = System.Drawing.Color.Gray;
            this.lblSub.Location  = new System.Drawing.Point(20, 50);
            this.lblSub.Name      = "lblSub";
            this.lblSub.Size      = new System.Drawing.Size(340, 20);
            this.lblSub.Text      = "Выберите раздел:";
            this.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnGoods
            this.btnGoods.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnGoods.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoods.ForeColor = System.Drawing.Color.White;
            this.btnGoods.Location  = new System.Drawing.Point(40, 82);
            this.btnGoods.Name      = "btnGoods";
            this.btnGoods.Size      = new System.Drawing.Size(300, 38);
            this.btnGoods.TabIndex  = 0;
            this.btnGoods.Text      = "Товары";
            this.btnGoods.Click    += new System.EventHandler(this.btnGoods_Click);

            // btnDepts
            this.btnDepts.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnDepts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepts.ForeColor = System.Drawing.Color.White;
            this.btnDepts.Location  = new System.Drawing.Point(40, 130);
            this.btnDepts.Name      = "btnDepts";
            this.btnDepts.Size      = new System.Drawing.Size(300, 38);
            this.btnDepts.TabIndex  = 1;
            this.btnDepts.Text      = "Цеха и участки";
            this.btnDepts.Click    += new System.EventHandler(this.btnDepts_Click);

            // btnIncoming
            this.btnIncoming.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnIncoming.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIncoming.ForeColor = System.Drawing.Color.White;
            this.btnIncoming.Location  = new System.Drawing.Point(40, 178);
            this.btnIncoming.Name      = "btnIncoming";
            this.btnIncoming.Size      = new System.Drawing.Size(300, 38);
            this.btnIncoming.TabIndex  = 2;
            this.btnIncoming.Text      = "Приходные накладные";
            this.btnIncoming.Click    += new System.EventHandler(this.btnIncoming_Click);

            // btnStorage
            this.btnStorage.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnStorage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStorage.ForeColor = System.Drawing.Color.White;
            this.btnStorage.Location  = new System.Drawing.Point(40, 226);
            this.btnStorage.Name      = "btnStorage";
            this.btnStorage.Size      = new System.Drawing.Size(300, 38);
            this.btnStorage.TabIndex  = 3;
            this.btnStorage.Text      = "Хранение товара";
            this.btnStorage.Click    += new System.EventHandler(this.btnStorage_Click);

            // btnExpense
            this.btnExpense.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExpense.ForeColor = System.Drawing.Color.White;
            this.btnExpense.Location  = new System.Drawing.Point(40, 274);
            this.btnExpense.Name      = "btnExpense";
            this.btnExpense.Size      = new System.Drawing.Size(300, 38);
            this.btnExpense.TabIndex  = 4;
            this.btnExpense.Text      = "Расход (реализация)";
            this.btnExpense.Click    += new System.EventHandler(this.btnExpense_Click);

            // btnInternal
            this.btnInternal.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnInternal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInternal.ForeColor = System.Drawing.Color.White;
            this.btnInternal.Location  = new System.Drawing.Point(40, 322);
            this.btnInternal.Name      = "btnInternal";
            this.btnInternal.Size      = new System.Drawing.Size(300, 38);
            this.btnInternal.TabIndex  = 5;
            this.btnInternal.Text      = "Внутренний расход";
            this.btnInternal.Click    += new System.EventHandler(this.btnInternal_Click);

            // btnReports
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location  = new System.Drawing.Point(40, 370);
            this.btnReports.Name      = "btnReports";
            this.btnReports.Size      = new System.Drawing.Size(300, 38);
            this.btnReports.TabIndex  = 6;
            this.btnReports.Text      = "Отчёты";
            this.btnReports.Click    += new System.EventHandler(this.btnReports_Click);

            // FormMain
            this.BackColor     = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize    = new System.Drawing.Size(390, 430);
            this.Font          = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox   = false;
            this.Name          = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "Учёт материальных ценностей";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.btnGoods);
            this.Controls.Add(this.btnDepts);
            this.Controls.Add(this.btnIncoming);
            this.Controls.Add(this.btnStorage);
            this.Controls.Add(this.btnExpense);
            this.Controls.Add(this.btnInternal);
            this.Controls.Add(this.btnReports);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label  lblTitle;
        private System.Windows.Forms.Label  lblSub;
        private System.Windows.Forms.Button btnGoods;
        private System.Windows.Forms.Button btnDepts;
        private System.Windows.Forms.Button btnIncoming;
        private System.Windows.Forms.Button btnStorage;
        private System.Windows.Forms.Button btnExpense;
        private System.Windows.Forms.Button btnInternal;
        private System.Windows.Forms.Button btnReports;
    }
}
