namespace MaterialAccounting
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNom      = new System.Windows.Forms.Label();
            this.lblName     = new System.Windows.Forms.Label();
            this.lblPrice    = new System.Windows.Forms.Label();
            this.lblUnit     = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtNom      = new System.Windows.Forms.TextBox();
            this.txtName     = new System.Windows.Forms.TextBox();
            this.txtPrice    = new System.Windows.Forms.TextBox();
            this.cmbUnit     = new System.Windows.Forms.ComboBox();   
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnAdd      = new System.Windows.Forms.Button();
            this.btnEdit     = new System.Windows.Forms.Button();
            this.btnDelete   = new System.Windows.Forms.Button();
            this.btnClear    = new System.Windows.Forms.Button();
            this.dgvGoods    = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGoods)).BeginInit();
            this.SuspendLayout();

            // lblNom
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(12, 18);
            this.lblNom.Text     = "Номенкл. номер:";

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 50);
            this.lblName.Text     = "Название товара:";

            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(12, 82);
            this.lblPrice.Text     = "Цена (руб.):";

            // lblUnit
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(12, 114);
            this.lblUnit.Text     = "Единица изм.:";

            // lblCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(12, 146);
            this.lblCategory.Text     = "Категория:";

            // txtNom
            this.txtNom.Location = new System.Drawing.Point(155, 14);
            this.txtNom.Size     = new System.Drawing.Size(160, 22);
            this.txtNom.TabIndex = 0;

            // txtName
            this.txtName.Location = new System.Drawing.Point(155, 46);
            this.txtName.Size     = new System.Drawing.Size(260, 22);
            this.txtName.TabIndex = 1;

         
            this.txtPrice.Location = new System.Drawing.Point(155, 78);
            this.txtPrice.Size     = new System.Drawing.Size(100, 22);
            this.txtPrice.TabIndex = 2;

      
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.Location      = new System.Drawing.Point(155, 110);
            this.cmbUnit.Size          = new System.Drawing.Size(180, 22);
            this.cmbUnit.TabIndex      = 3;

        
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location      = new System.Drawing.Point(155, 142);
            this.cmbCategory.Size          = new System.Drawing.Size(180, 22);
            this.cmbCategory.TabIndex      = 4;

    
            this.btnAdd.Location  = new System.Drawing.Point(12, 182);
            this.btnAdd.Size      = new System.Drawing.Size(84, 28);
            this.btnAdd.TabIndex  = 5;
            this.btnAdd.Text      = "Добавить";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Click    += new System.EventHandler(this.btnAdd_Click);

     
            this.btnEdit.Location  = new System.Drawing.Point(102, 182);
            this.btnEdit.Size      = new System.Drawing.Size(84, 28);
            this.btnEdit.TabIndex  = 6;
            this.btnEdit.Text      = "Изменить";
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(16, 110, 190);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Click    += new System.EventHandler(this.btnEdit_Click);

        
            this.btnDelete.Location  = new System.Drawing.Point(192, 182);
            this.btnDelete.Size      = new System.Drawing.Size(84, 28);
            this.btnDelete.TabIndex  = 7;
            this.btnDelete.Text      = "Удалить";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Click    += new System.EventHandler(this.btnDelete_Click);

       
            this.btnClear.Location  = new System.Drawing.Point(282, 182);
            this.btnClear.Size      = new System.Drawing.Size(84, 28);
            this.btnClear.TabIndex  = 8;
            this.btnClear.Text      = "Очистить";
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Click    += new System.EventHandler(this.btnClear_Click);

          
            this.dgvGoods.AllowUserToAddRows  = false;
            this.dgvGoods.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGoods.BackgroundColor     = System.Drawing.Color.White;
            this.dgvGoods.Location            = new System.Drawing.Point(12, 222);
            this.dgvGoods.Size                = new System.Drawing.Size(620, 210);
            this.dgvGoods.TabIndex            = 9;
            this.dgvGoods.ReadOnly            = false;
            this.dgvGoods.RowHeadersVisible   = false;
            this.dgvGoods.SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGoods.Anchor              = System.Windows.Forms.AnchorStyles.Top
                                              | System.Windows.Forms.AnchorStyles.Bottom
                                              | System.Windows.Forms.AnchorStyles.Left
                                              | System.Windows.Forms.AnchorStyles.Right;
            this.dgvGoods.CellClick          += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGoods_CellClick);

         
            this.ClientSize    = new System.Drawing.Size(660, 460);
            this.Font          = new System.Drawing.Font("Segoe UI", 9F);
            this.Name          = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "Товары";
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.cmbUnit);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvGoods);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGoods)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label        lblNom;
        private System.Windows.Forms.Label        lblName;
        private System.Windows.Forms.Label        lblPrice;
        private System.Windows.Forms.Label        lblUnit;
        private System.Windows.Forms.Label        lblCategory;
        private System.Windows.Forms.TextBox      txtNom;
        private System.Windows.Forms.TextBox      txtName;
        private System.Windows.Forms.TextBox      txtPrice;
        private System.Windows.Forms.ComboBox     cmbUnit;      
        private System.Windows.Forms.ComboBox     cmbCategory;
        private System.Windows.Forms.Button       btnAdd;
        private System.Windows.Forms.Button       btnEdit;
        private System.Windows.Forms.Button       btnDelete;
        private System.Windows.Forms.Button       btnClear;
        private System.Windows.Forms.DataGridView dgvGoods;
    }
}
