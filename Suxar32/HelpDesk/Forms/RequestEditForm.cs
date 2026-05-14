using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using HelpDesk.Models;
using HelpDesk.Security;
using HelpDesk.Services;

namespace HelpDesk.Forms
{
    public partial class RequestEditForm : Form
    {
        private readonly RequestService _requestService = new RequestService();
        private readonly ClientService _clientService = new ClientService();
        private readonly SpecialistService _specialistService = new SpecialistService();

        private readonly int _editingRequestId; // 0 = создание нового

        public RequestEditForm() : this(0) { }

        public RequestEditForm(int requestId)
        {
            _editingRequestId = requestId;
            InitializeComponent();
            LoadDictionaries();
            ConfigureForMode();
        }

        private void LoadDictionaries()
        {
            try
            {
                // Заявители
                var clients = _clientService.GetAll();
                cmbClient.DisplayMember = "FullName";
                cmbClient.ValueMember = "ClientId";
                cmbClient.DataSource = clients;

                // Специалисты
                var specs = _specialistService.GetAll();
                cmbSpecialist.DisplayMember = "FullName";
                cmbSpecialist.ValueMember = "SpecialistId";
                cmbSpecialist.DataSource = specs;

                // Приоритеты
                cmbPriority.Items.AddRange(new object[] { "low", "medium", "high", "critical" });
                cmbPriority.SelectedItem = "medium";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки справочников: " + ex.Message);
            }
        }

        private void ConfigureForMode()
        {
            if (_editingRequestId == 0)
            {
                // Режим создания
                Text = "Новое обращение";
                dtpPlanned.Value = DateTime.Now.AddHours(1);
                cmbClient.Enabled = true;
                cmbSpecialist.Enabled = true;
            }
            else
            {
                // Режим редактирования
                Text = "Редактирование обращения #" + _editingRequestId;
                LoadExistingData();
                // В режиме редактирования заявителя и специалиста не меняем (через UPDATE прямо)
                cmbClient.Enabled = false;
                cmbSpecialist.Enabled = false;
                dtpPlanned.Enabled = false;
            }
        }

        private void LoadExistingData()
        {
            try
            {
                var full = _requestService.GetById(_editingRequestId);
                if (full == null)
                {
                    MessageBox.Show("Обращение не найдено");
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                var edit = _requestService.GetEditable(_editingRequestId);
                txtTitle.Text = edit.title;
                txtDescription.Text = edit.description;
                cmbPriority.SelectedItem = edit.priority;
                dtpPlanned.Value = full.PlannedDate;
                lblStatus.Text = "Статус: " + full.Status;

                // Найти в списке текущих клиента и специалиста (для информации)
                foreach (ClientModel c in cmbClient.Items)
                {
                    if (c.FullName == full.ClientName) { cmbClient.SelectedItem = c; break; }
                }
                foreach (SpecialistModel s in cmbSpecialist.Items)
                {
                    if (s.FullName == full.SpecialistName) { cmbSpecialist.SelectedItem = s; break; }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Укажите название обращения");
                return;
            }

            try
            {
                if (_editingRequestId == 0)
                {
                    // CREATE через хранимую процедуру sp_create_request
                    if (cmbClient.SelectedItem == null || cmbSpecialist.SelectedItem == null)
                    {
                        MessageBox.Show("Выберите заявителя и специалиста");
                        return;
                    }
                    int clientId = ((ClientModel)cmbClient.SelectedItem).ClientId;
                    int specId = ((SpecialistModel)cmbSpecialist.SelectedItem).SpecialistId;

                    int newId = _requestService.Create(
                        clientId, specId,
                        txtTitle.Text.Trim(),
                        txtDescription.Text,
                        cmbPriority.SelectedItem.ToString(),
                        dtpPlanned.Value,
                        Session.Current.UserId);

                    MessageBox.Show("Обращение создано, ID = " + newId);
                }
                else
                {
                    // UPDATE — обновление полей
                    _requestService.Update(
                        _editingRequestId,
                        txtTitle.Text.Trim(),
                        txtDescription.Text,
                        cmbPriority.SelectedItem.ToString());

                    MessageBox.Show("Изменения сохранены");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
