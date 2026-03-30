using System;
using System.Windows.Forms;
using kursach.Repositories;
using kursach.TableBD;

namespace MaterialAccounting
{
    public partial class Form2 : Form
    {
        private readonly DepartmentRepository _repo = new DepartmentRepository();

        public Form2()
        {
            InitializeComponent();
            SetupColumns();
            LoadData();
        }

        private void SetupColumns()
        {
            dgvDepts.Columns.Clear();
            dgvDepts.Columns.Add("col1", "Номер подразделения");
            dgvDepts.Columns.Add("col2", "ФИО ответственного");
        }

        private void LoadData()
        {
            dgvDepts.Rows.Clear();
            foreach (var d in _repo.GetAll())
                dgvDepts.Rows.Add(d.departmentNumber, d.responsible_fio);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == "")
            {
                MessageBox.Show("Введите номер подразделения!");
                return;
            }
            if (!int.TryParse(txtCode.Text.Trim(), out int num))
            {
                MessageBox.Show("Номер подразделения должен быть числом!");
                return;
            }
            if (txtHead.Text.Trim() == "")
            {
                MessageBox.Show("Введите ФИО ответственного!");
                return;
            }

            try
            {
                _repo.AddDepartment(new Department
                {
                    departmentNumber = num,
                    responsible_fio  = txtHead.Text.Trim()
                });
                MessageBox.Show("Запись добавлена!");
                ClearFields();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDepts.CurrentRow == null) { MessageBox.Show("Выберите строку!"); return; }
            if (txtHead.Text.Trim() == "")   { MessageBox.Show("Введите ФИО ответственного!"); return; }

            try
            {
                _repo.Update(new Department
                {
                    departmentNumber = int.Parse(dgvDepts.CurrentRow.Cells[0].Value.ToString()),
                    responsible_fio  = txtHead.Text.Trim()
                });
                MessageBox.Show("Запись изменена!");
                ClearFields();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDepts.CurrentRow == null) { MessageBox.Show("Выберите строку!"); return; }

            if (MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(int.Parse(dgvDepts.CurrentRow.Cells[0].Value.ToString()));
                    ClearFields();
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void dgvDepts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtCode.Text = dgvDepts.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtHead.Text = dgvDepts.Rows[e.RowIndex].Cells[1].Value.ToString();
        }

        private void ClearFields()
        {
            txtCode.Text = "";
            txtHead.Text = "";
            dgvDepts.ClearSelection();
        }
    }
}
