using System;
using System.Windows.Forms;
using kursach.Repositories;
using kursach.TableBD;

namespace MaterialAccounting
{
    public partial class Form5 : Form
    {
        private readonly ExternalExpenseRepository _repo      = new ExternalExpenseRepository();
        private readonly ConsumerRepository        _consRepo  = new ConsumerRepository();
        private readonly GoodsRepository           _goodsRepo = new GoodsRepository();

        public Form5()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadData();
        }

        private void SetupColumns()
        {
            dgvExpense.Columns.Clear();
            dgvExpense.Columns.Add("col1", "Ном. номер");
            dgvExpense.Columns.Add("col2", "Название");
            dgvExpense.Columns.Add("col3", "Цена (руб.)");
            dgvExpense.Columns.Add("col4", "Ед. изм. ID");
            dgvExpense.Columns.Add("col5", "Категория ID");
        }
        private void LoadComboBoxes()
        {
            cmbConsumer.DisplayMember = "ConsumerName";
            cmbConsumer.ValueMember   = "ConsumerId";
            cmbConsumer.DataSource    = _consRepo.GetAll();

            cmbGood.DisplayMember = "Name";
            cmbGood.ValueMember   = "GoodsCode";
            cmbGood.DataSource    = _goodsRepo.GetAll();
        }

        private void LoadData()
        {
            dgvExpense.Rows.Clear();
            foreach (var ex in _repo.GetAll())
                dgvExpense.Rows.Add(ex.PaymentId, ex.PaymentNumber, ex.ConsumerId, ex.GoodsCode, ex.Quantity, ex.SaleDate.ToShortDateString());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtReqNum.Text.Trim() == "")           { MessageBox.Show("Введите № платёжного требования!"); return; }
            if (cmbConsumer.SelectedValue == null)     { MessageBox.Show("Выберите потребителя!"); return; }
            if (cmbGood.SelectedValue == null)         { MessageBox.Show("Выберите товар!"); return; }
            if (!int.TryParse(txtQty.Text.Trim(), out int qty) || qty <= 0)
            { MessageBox.Show("Введите корректное количество (> 0)!"); return; }

            try
            {
                _repo.Add(new ExternalExpenses
                {
                    PaymentNumber = txtReqNum.Text.Trim(),
                    ConsumerId    = (int)cmbConsumer.SelectedValue,
                    GoodsCode     = (int)cmbGood.SelectedValue,
                    Quantity      = qty,
                    SaleDate      = dtpDate.Value.Date
                });
                MessageBox.Show("Запись добавлена!");
                ClearFields();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExpense.CurrentRow == null) { MessageBox.Show("Выберите строку!"); return; }
            if (MessageBox.Show("Удалить?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(int.Parse(dgvExpense.CurrentRow.Cells[0].Value.ToString()));
                    ClearFields();
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void dgvExpense_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtReqNum.Text = dgvExpense.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtQty.Text    = dgvExpense.Rows[e.RowIndex].Cells[4].Value.ToString();
            if (DateTime.TryParse(dgvExpense.Rows[e.RowIndex].Cells[5].Value.ToString(), out DateTime d))
                dtpDate.Value = d;
        }

        private void ClearFields()
        {
            txtReqNum.Text = "";
            txtQty.Text    = "";
            if (cmbConsumer.Items.Count > 0) cmbConsumer.SelectedIndex = 0;
            if (cmbGood.Items.Count > 0)     cmbGood.SelectedIndex     = 0;
            dgvExpense.ClearSelection();
        }
    }
}
