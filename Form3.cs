using System;
using System.Windows.Forms;
using kursach.ConnectBD;
using kursach.Repositories;
using kursach.TableBD;
using Npgsql;

namespace MaterialAccounting
{
    public partial class Form3 : Form
    {
        private readonly IncomeInvoiceRepository _repo = new IncomeInvoiceRepository();
        private readonly SuppliersRepository.SupplierRepository _suppRepo = new SuppliersRepository.SupplierRepository();
        private readonly EmployeeRepository _empRepo = new EmployeeRepository();
        private readonly GoodsRepository _goodsRepo = new GoodsRepository();

        public Form3()
        {
            InitializeComponent();
            SetupColumns();
            LoadComboBoxes();
            LoadData();
        }

        private void SetupColumns()
        {
            dgvIncoming.Columns.Clear();
            dgvIncoming.Columns.Add("col1", "ID");
            dgvIncoming.Columns.Add("col2", "№ накладной");
            dgvIncoming.Columns.Add("col3", "Дата поставки");
            dgvIncoming.Columns.Add("col4", "Поставщик ID");
            dgvIncoming.Columns.Add("col5", "Приёмщик ID");
        }

        private void LoadComboBoxes()
        {
            cmbSupplier.DisplayMember = "supplierName";
            cmbSupplier.ValueMember = "supplierID";
            cmbSupplier.DataSource = _suppRepo.GetAll();

            cmbEmployee.DisplayMember = "LastName";
            cmbEmployee.ValueMember = "Id";
            cmbEmployee.DataSource = _empRepo.GetAll();

            cmbGood.DisplayMember = "Name";
            cmbGood.ValueMember = "GoodsCode";
            cmbGood.DataSource = _goodsRepo.GetAll();
        }

        private void LoadData()
        {
            dgvIncoming.Rows.Clear();
            foreach (var inv in _repo.GetAll())
                dgvIncoming.Rows.Add(inv.InvoiceId, inv.InvoiceNumber, inv.SupplyDate.ToShortDateString(), inv.SupplierId, inv.EmployeeId);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtNum.Text.Trim() == "") { MessageBox.Show("Введите номер накладной!"); return; }
            if (cmbSupplier.SelectedValue == null) { MessageBox.Show("Выберите поставщика!"); return; }
            if (cmbEmployee.SelectedValue == null) { MessageBox.Show("Выберите приёмщика!"); return; }
            if (cmbGood.SelectedValue == null) { MessageBox.Show("Выберите товар!"); return; }
            if (!int.TryParse(txtQty.Text.Trim(), out int qty) || qty <= 0)
            { MessageBox.Show("Введите корректное количество (> 0)!"); return; }

            try
            {
                _repo.AddFullInvoice(
                    new IncomeInvoices
                    {
                        InvoiceNumber = txtNum.Text.Trim(),
                        SupplyDate = dtpDate.Value.Date,
                        SupplierId = (int)cmbSupplier.SelectedValue,
                        EmployeeId = (int)cmbEmployee.SelectedValue
                    },
                    new System.Collections.Generic.List<IncomeInvoiceItems>
                    {
                        new IncomeInvoiceItems
                        {
                            GoodsCode = (int)cmbGood.SelectedValue,
                            Quantity  = qty
                        }
                    }
                );
                MessageBox.Show("Накладная добавлена!");
                ClearFields();
                LoadData(); 
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            txtNum.Text = "";
            txtQty.Text = "";
            if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
            if (cmbEmployee.Items.Count > 0) cmbEmployee.SelectedIndex = 0;
            if (cmbGood.Items.Count > 0) cmbGood.SelectedIndex = 0;
            dgvIncoming.ClearSelection();
        }
    }
}