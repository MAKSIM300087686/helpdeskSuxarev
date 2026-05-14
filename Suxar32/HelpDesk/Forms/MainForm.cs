using System;
using System.Windows.Forms;
using HelpDesk.Security;
using HelpDesk.Services;

namespace HelpDesk.Forms
{
    public partial class MainForm : Form
    {
        private readonly RequestService _requestService = new RequestService();
        private readonly ClientService _clientService = new ClientService();
        private readonly SpecialistService _specialistService = new SpecialistService();

        public MainForm()
        {
            InitializeComponent();
            ConfigureRoleAccess();
            LoadRequests();
        }

        private void ConfigureRoleAccess()
        {
            var user = Session.Current;
            lblUserInfo.Text = $"Пользователь: {user.FullName} | Роль: {user.Role}";
            Text = $"HelpDesk — {user.FullName} ({user.Role})";

            // Создавать обращения — admin и manager
            btnNew.Visible = user.IsAdmin || user.IsManager;
            // Редактировать описание — admin и manager
            btnEdit.Visible = user.IsAdmin || user.IsManager;
            // Отменить — admin и manager
            btnCancel.Visible = user.IsAdmin || user.IsManager;
            // Менять статус и добавлять решение — все 3 роли (специалист — свои)
            // Кнопка управления клиентами — admin и manager
            btnClients.Visible = user.IsAdmin || user.IsManager;
        }

        private void LoadRequests()
        {
            try
            {
                var user = Session.Current;
                System.Data.DataTable dt;
                if (user.IsSpecialist)
                {
                    dt = _requestService.GetForSpecialist(user.UserId);
                }
                else
                {
                    dt = _requestService.GetAll();
                }
                dgRequests.DataSource = dt;

                if (dgRequests.Columns["request_id"]      != null) dgRequests.Columns["request_id"].HeaderText = "ID";
                if (dgRequests.Columns["title"]           != null) dgRequests.Columns["title"].HeaderText = "Название";
                if (dgRequests.Columns["status"]          != null) dgRequests.Columns["status"].HeaderText = "Статус";
                if (dgRequests.Columns["priority"]        != null) dgRequests.Columns["priority"].HeaderText = "Приоритет";
                if (dgRequests.Columns["planned_date"]    != null) dgRequests.Columns["planned_date"].HeaderText = "Плановая дата";
                if (dgRequests.Columns["created_at"]      != null) dgRequests.Columns["created_at"].HeaderText = "Создано";
                if (dgRequests.Columns["client_name"]     != null) dgRequests.Columns["client_name"].HeaderText = "Заявитель";
                if (dgRequests.Columns["department"]      != null) dgRequests.Columns["department"].HeaderText = "Подразделение";
                if (dgRequests.Columns["specialist_name"] != null) dgRequests.Columns["specialist_name"].HeaderText = "Специалист";
                if (dgRequests.Columns["category_name"]   != null) dgRequests.Columns["category_name"].HeaderText = "Категория";
                if (dgRequests.Columns["employee_number"] != null) dgRequests.Columns["employee_number"].Visible = false;
                if (dgRequests.Columns["office_number"]   != null) dgRequests.Columns["office_number"].Visible = false;

                lblStats.Text = $"Всего обращений: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки обращений: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedRequestId()
        {
            if (dgRequests.CurrentRow == null) return 0;
            var cell = dgRequests.CurrentRow.Cells["request_id"];
            if (cell == null || cell.Value == null) return 0;
            return Convert.ToInt32(cell.Value);
        }

        private string GetSelectedStatus()
        {
            if (dgRequests.CurrentRow == null) return null;
            var cell = dgRequests.CurrentRow.Cells["status"];
            return cell?.Value?.ToString();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var f = new RequestEditForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadRequests();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = GetSelectedRequestId();
            if (id == 0)
            {
                MessageBox.Show("Выберите обращение", "Внимание");
                return;
            }
            using (var f = new RequestEditForm(id))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadRequests();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void btnTakeInWork_Click(object sender, EventArgs e)
        {
            int id = GetSelectedRequestId();
            if (id == 0) { MessageBox.Show("Выберите обращение"); return; }

            string st = GetSelectedStatus();
            if (st != "new")
            {
                MessageBox.Show("Принять в работу можно только обращение в статусе 'new'");
                return;
            }

            try
            {
                _requestService.ChangeStatus(id, "in_progress", Session.Current.UserId,
                    "Принято специалистом в работу");
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnAddSolution_Click(object sender, EventArgs e)
        {
            int id = GetSelectedRequestId();
            if (id == 0) { MessageBox.Show("Выберите обращение"); return; }

            string st = GetSelectedStatus();
            if (st != "new" && st != "in_progress")
            {
                MessageBox.Show("Решение можно добавить только к активному обращению");
                return;
            }

            string code = Microsoft.VisualBasic.Interaction.InputBox(
                "Код решения (FIX, CFG, REPL, INST):",
                "Добавление решения", "FIX");
            if (string.IsNullOrWhiteSpace(code)) return;

            string desc = Microsoft.VisualBasic.Interaction.InputBox(
                "Описание решения:", "Добавление решения", "");
            string rec = Microsoft.VisualBasic.Interaction.InputBox(
                "Рекомендации заявителю:", "Добавление решения", "");

            try
            {
                _requestService.AddSolution(id, code.ToUpper(), desc, rec, Session.Current.UserId);
                MessageBox.Show("Решение добавлено, обращение переведено в 'resolved'");
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            int id = GetSelectedRequestId();
            if (id == 0) { MessageBox.Show("Выберите обращение"); return; }

            string st = GetSelectedStatus();
            if (st != "resolved")
            {
                MessageBox.Show("Закрыть можно только обращение в статусе 'resolved'");
                return;
            }

            if (MessageBox.Show("Подтвердить закрытие обращения?", "Закрытие",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _requestService.ChangeStatus(id, "closed", Session.Current.UserId,
                    "Закрыто после подтверждения заявителем");
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            int id = GetSelectedRequestId();
            if (id == 0) { MessageBox.Show("Выберите обращение"); return; }

            string reason = Microsoft.VisualBasic.Interaction.InputBox(
                "Укажите причину отмены:", "Отмена обращения", "");
            if (string.IsNullOrWhiteSpace(reason)) return;

            if (MessageBox.Show("Действительно отменить обращение?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _requestService.Cancel(id, Session.Current.UserId, reason);
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            using (var f = new ClientForm())
            {
                f.ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти из системы?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            Session.Logout();
            Application.Restart();
        }
    }
}
