using System;
using System.Windows.Forms;
using HelpDesk.Services;

namespace HelpDesk.Forms
{
    public partial class ClientForm : Form
    {
        private readonly ClientService _clientService = new ClientService();
        private int _selectedId = 0;

        public ClientForm()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            try
            {
                dgClients.DataSource = _clientService.GetAllAsTable();
                if (dgClients.Columns["ID"] != null) dgClients.Columns["ID"].Width = 50;
                _selectedId = 0;
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmployee.Clear();
            txtDepartment.Clear();
            dtpBirth.Value = new DateTime(1990, 1, 1);
        }

        private void dgClients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgClients.CurrentRow == null) return;
            var row = dgClients.CurrentRow;
            if (row.Cells["ID"].Value == null) return;

            _selectedId = Convert.ToInt32(row.Cells["ID"].Value);
            txtFullName.Text = row.Cells["ФИО"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Телефон"].Value?.ToString() ?? "";
            txtEmployee.Text = row.Cells["Табельный №"].Value?.ToString() ?? "";
            txtDepartment.Text = row.Cells["Подразделение"].Value?.ToString() ?? "";

            var bd = row.Cells["Дата рождения"].Value;
            if (bd != null && bd != DBNull.Value)
                dtpBirth.Value = Convert.ToDateTime(bd);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            _selectedId = 0;
            ClearForm();
            txtFullName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtEmployee.Text))
            {
                MessageBox.Show("ФИО и табельный номер обязательны");
                return;
            }

            try
            {
                if (_selectedId == 0)
                {
                    _clientService.Create(
                        txtFullName.Text.Trim(),
                        dtpBirth.Value.Date,
                        txtPhone.Text.Trim(),
                        txtEmployee.Text.Trim(),
                        txtDepartment.Text.Trim());
                    MessageBox.Show("Заявитель добавлен");
                }
                else
                {
                    _clientService.Update(
                        _selectedId,
                        txtFullName.Text.Trim(),
                        dtpBirth.Value.Date,
                        txtPhone.Text.Trim(),
                        txtEmployee.Text.Trim(),
                        txtDepartment.Text.Trim());
                    MessageBox.Show("Изменения сохранены");
                }
                LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Выберите заявителя");
                return;
            }

            if (MessageBox.Show($"Удалить заявителя {txtFullName.Text}?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                _clientService.Delete(_selectedId);
                MessageBox.Show("Заявитель удалён");
                LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Невозможно удалить: " + ex.Message +
                                "\n(Возможно, у заявителя есть связанные обращения)");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
