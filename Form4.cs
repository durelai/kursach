using System;
using System.Windows.Forms;
using kursach.Repositories;
using kursach.TableBD;
using kursach.ConnectBD;
using Npgsql;

namespace MaterialAccounting
{
    public partial class Form4 : Form
    {
        private readonly StorageRepository _repo = new StorageRepository();

        public Form4()
        {
            InitializeComponent();
            LoadInvoiceCombo();
            LoadData();
        }

        private void LoadInvoiceCombo()
        {
            var connect = new Connect();
            var items   = new System.Collections.Generic.List<InvoiceItem>();
            using (var conn = connect.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    "SELECT invoice_id, invoice_number FROM income_invoices ORDER BY invoice_id", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        items.Add(new InvoiceItem
                        {
                            InvoiceId = r.GetInt32(0),
                            Display   = $"#{r.GetInt32(0)} — {r.GetString(1)}"
                        });
                }
            }
            cmbInvoice.DisplayMember = "Display";
            cmbInvoice.ValueMember   = "InvoiceId";
            cmbInvoice.DataSource    = items;
        }

        private void LoadData()
        {
            dgvStorage.Rows.Clear();
            foreach (var s in _repo.GetAll())
                dgvStorage.Rows.Add(s.StorageId, s.InvoiceId, s.WarehouseNumber);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbInvoice.SelectedValue == null) { MessageBox.Show("Выберите накладную!"); return; }

            try
            {
                _repo.Add(new StorageInfo
                {
                    InvoiceId       = (int)cmbInvoice.SelectedValue,
                    WarehouseNumber = (int)cmbWarehouse.SelectedItem
                });
                MessageBox.Show("Запись добавлена!");
                ClearFields();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStorage.CurrentRow == null) { MessageBox.Show("Выберите строку!"); return; }
            if (MessageBox.Show("Удалить?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(int.Parse(dgvStorage.CurrentRow.Cells[0].Value.ToString()));
                    ClearFields();
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void dgvStorage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int invoiceId = int.Parse(dgvStorage.Rows[e.RowIndex].Cells[1].Value.ToString());
            foreach (InvoiceItem item in (System.Collections.Generic.List<InvoiceItem>)cmbInvoice.DataSource)
            {
                if (item.InvoiceId == invoiceId) { cmbInvoice.SelectedItem = item; break; }
            }
            cmbWarehouse.SelectedItem = int.Parse(dgvStorage.Rows[e.RowIndex].Cells[2].Value.ToString());
        }

        private void ClearFields()
        {
            if (cmbInvoice.Items.Count > 0)  cmbInvoice.SelectedIndex  = 0;
            cmbWarehouse.SelectedIndex = 0;
            dgvStorage.ClearSelection();
        }

        private class InvoiceItem
        {
            public int    InvoiceId { get; set; }
            public string Display   { get; set; }
            public override string ToString() => Display;
        }
    }
}
