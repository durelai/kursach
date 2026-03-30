using System;
using System.Data;
using System.Windows.Forms;
using kursach.Repositories;

namespace MaterialAccounting
{
    public partial class Form7 : Form
    {
        private readonly ReportRepository _repo = new ReportRepository();

        public Form7()
        {
            InitializeComponent();
            LoadDeptCombo();
        }

        private void LoadDeptCombo()
        {
            var deptRepo = new DepartmentRepository();
            cmbDept.Items.Clear();
            foreach (var d in deptRepo.GetAll())
                cmbDept.Items.Add(d.departmentNumber);
            if (cmbDept.Items.Count > 0) cmbDept.SelectedIndex = 0;
        }

        private void btnReport1_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = _repo.GetConsumerPayments(dtp1From.Value.Date, dtp1To.Value.Date);
                dgvResult.DataSource = dt;
                lblResultTitle.Text  = $"Отчёт 1 — с {dtp1From.Value.ToShortDateString()} по {dtp1To.Value.ToShortDateString()}";
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            try
            {
                int wh = (int)cmbWarehouse.SelectedItem;
                DataTable dt = _repo.GetStockByWarehouse(wh);
                dgvResult.DataSource = dt;
                lblResultTitle.Text  = $"Отчёт 2 — Склад №{wh}";
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnReport3_Click(object sender, EventArgs e)
        {
            if (cmbDept.SelectedItem == null) { MessageBox.Show("Выберите подразделение!"); return; }
            try
            {
                int dept = (int)cmbDept.SelectedItem;
                DataTable dt = _repo.GetDepartmentRequests(dept, dtp3From.Value.Date, dtp3To.Value.Date);
                dgvResult.DataSource = dt;
                lblResultTitle.Text  = $"Отчёт 3 — Подразделение №{dept} ({dtp3From.Value.ToShortDateString()} – {dtp3To.Value.ToShortDateString()})";
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}
