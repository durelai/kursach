using System;
using System.Windows.Forms;
using kursach.Repositories;
using kursach.TableBD;

namespace MaterialAccounting
{
    public partial class Form6 : Form
    {
        private readonly InternalExpenseRepository _repo      = new InternalExpenseRepository();
        private readonly DepartmentRepository      _deptRepo  = new DepartmentRepository();
        private readonly GoodsRepository           _goodsRepo = new GoodsRepository();

        public Form6()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            cmbDept.DisplayMember = "responsible_fio";
            cmbDept.ValueMember   = "departmentNumber";
            cmbDept.DataSource    = _deptRepo.GetAll();

            cmbGood.DisplayMember = "Name";
            cmbGood.ValueMember   = "GoodsCode";
            cmbGood.DataSource    = _goodsRepo.GetAll();
        }

        private void LoadData()
        {
            dgvInternal.Rows.Clear();
            foreach (var ie in _repo.GetAll())
                dgvInternal.Rows.Add(ie.ExpenseId, ie.DepartmentNumber, ie.GoodsCode, ie.Quantity, ie.ExpenseDate.ToShortDateString());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbDept.SelectedValue == null) { MessageBox.Show("Выберите подразделение!"); return; }
            if (cmbGood.SelectedValue == null) { MessageBox.Show("Выберите товар!"); return; }
            if (!int.TryParse(txtQty.Text.Trim(), out int qty) || qty <= 0)
            { MessageBox.Show("Введите корректное количество (> 0)!"); return; }

            try
            {
                _repo.Add(new InternalExpenses
                {
                    DepartmentNumber = (int)cmbDept.SelectedValue,
                    GoodsCode        = (int)cmbGood.SelectedValue,
                    Quantity         = qty,
                    ExpenseDate      = dtpDate.Value.Date
                });
                MessageBox.Show("Запись добавлена!");
                ClearFields();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInternal.CurrentRow == null) { MessageBox.Show("Выберите строку!"); return; }
            if (MessageBox.Show("Удалить?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(int.Parse(dgvInternal.CurrentRow.Cells[0].Value.ToString()));
                    ClearFields();
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void dgvInternal_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtQty.Text = dgvInternal.Rows[e.RowIndex].Cells[3].Value.ToString();
            if (DateTime.TryParse(dgvInternal.Rows[e.RowIndex].Cells[4].Value.ToString(), out DateTime d))
                dtpDate.Value = d;
        }

        private void ClearFields()
        {
            txtQty.Text = "";
            if (cmbDept.Items.Count > 0) cmbDept.SelectedIndex = 0;
            if (cmbGood.Items.Count > 0) cmbGood.SelectedIndex = 0;
            dgvInternal.ClearSelection();
        }
    }
}
