using System;
using System.Windows.Forms;
using kursach.Repositories;
using kursach.TableBD;

namespace MaterialAccounting
{
    public partial class Form1 : Form
    {
        private readonly GoodsRepository _goodsRepo = new GoodsRepository();
        private readonly UnitRepository _unitRepo = new UnitRepository();
        private readonly CategoryRepository _categoryRepo = new CategoryRepository();

        public Form1()
        {
            InitializeComponent();
            SetupColumns();
            LoadData();
            LoadComboBoxes();
        }


        private void SetupColumns()
        {
            dgvGoods.Columns.Clear();
            dgvGoods.Columns.Add("col1", "Ном. номер");
            dgvGoods.Columns.Add("col2", "Название");
            dgvGoods.Columns.Add("col3", "Цена (руб.)");
            dgvGoods.Columns.Add("col4", "Ед. изм. ID");
            dgvGoods.Columns.Add("col5", "Категория ID");
        }


        private void LoadData()
        {
            dgvGoods.Rows.Clear();
            var list = _goodsRepo.GetAll();
            foreach (var g in list)
            {
                dgvGoods.Rows.Add(g.GoodsCode, g.Name, g.Price, g.UnitId, g.CategoryId);
            }
        }


        private void LoadComboBoxes()
        {

            cmbUnit.DisplayMember = "UnitName";
            cmbUnit.ValueMember   = "UnitID";
            cmbUnit.DataSource    = _unitRepo.GetAll();


            cmbCategory.DisplayMember = "CategoriesName";
            cmbCategory.ValueMember   = "CategoriesId";
            cmbCategory.DataSource    = _categoryRepo.GetAll();
        }

 
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtNom.Text.Trim() == "")
            {
                MessageBox.Show("Введите номенклатурный номер!");
                return;
            }
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Введите название!");
                return;
            }
            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Введите корректную цену (число)!");
                return;
            }
            if (cmbUnit.SelectedValue == null)
            {
                MessageBox.Show("Выберите единицу измерения!");
                return;
            }
            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }

            var goods = new Goods
            {
                GoodsCode  = int.Parse(txtNom.Text.Trim()),
                Name       = txtName.Text.Trim(),
                Price      = price,
                UnitId     = (int)cmbUnit.SelectedValue,
                CategoryId = (int)cmbCategory.SelectedValue
            };

            try
            {
                _goodsRepo.Add(goods);
                MessageBox.Show("Товар добавлен!");
                ClearFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvGoods.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку в таблице!");
                return;
            }
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Введите название!");
                return;
            }
            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Введите корректную цену (число)!");
                return;
            }

            var goods = new Goods
            {
                GoodsCode  = int.Parse(dgvGoods.CurrentRow.Cells[0].Value.ToString()),
                Name       = txtName.Text.Trim(),
                Price      = price,
                UnitId     = (int)cmbUnit.SelectedValue,
                CategoryId = (int)cmbCategory.SelectedValue
            };

            try
            {
                _goodsRepo.Update(goods);
                MessageBox.Show("Запись изменена!");
                ClearFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при изменении: " + ex.Message);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGoods.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку в таблице!");
                return;
            }

            var result = MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                int code = int.Parse(dgvGoods.CurrentRow.Cells[0].Value.ToString());
                try
                {
                    _goodsRepo.Delete(code);
                    ClearFields();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvGoods_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvGoods.Rows[e.RowIndex];
            txtNom.Text   = row.Cells[0].Value.ToString();
            txtName.Text  = row.Cells[1].Value.ToString();
            txtPrice.Text = row.Cells[2].Value.ToString();


            cmbUnit.SelectedValue     = int.Parse(row.Cells[3].Value.ToString());
            cmbCategory.SelectedValue = int.Parse(row.Cells[4].Value.ToString());
        }

        private void ClearFields()
        {
            txtNom.Text   = "";
            txtName.Text  = "";
            txtPrice.Text = "";
            if (cmbUnit.Items.Count > 0)     cmbUnit.SelectedIndex = 0;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            dgvGoods.ClearSelection();
        }
    }
}
