namespace HelpDesk.Forms
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private System.Windows.Forms.DataGridView dgClients;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmployee;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpEdit;

        private void InitializeComponent()
        {
            this.dgClients = new System.Windows.Forms.DataGridView();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblBirth = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmployee = new System.Windows.Forms.TextBox();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpEdit = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgClients)).BeginInit();
            this.grpEdit.SuspendLayout();
            this.SuspendLayout();
            //
            // dgClients
            //
            this.dgClients.AllowUserToAddRows = false;
            this.dgClients.AllowUserToDeleteRows = false;
            this.dgClients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgClients.MultiSelect = false;
            this.dgClients.ReadOnly = true;
            this.dgClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgClients.Location = new System.Drawing.Point(12, 12);
            this.dgClients.Name = "dgClients";
            this.dgClients.Size = new System.Drawing.Size(760, 280);
            this.dgClients.SelectionChanged += new System.EventHandler(this.dgClients_SelectionChanged);
            //
            // grpEdit
            //
            this.grpEdit.Text = "Карточка заявителя";
            this.grpEdit.Location = new System.Drawing.Point(12, 305);
            this.grpEdit.Size = new System.Drawing.Size(760, 175);
            this.grpEdit.Controls.Add(this.lblFullName);
            this.grpEdit.Controls.Add(this.lblBirth);
            this.grpEdit.Controls.Add(this.lblPhone);
            this.grpEdit.Controls.Add(this.lblEmployee);
            this.grpEdit.Controls.Add(this.lblDepartment);
            this.grpEdit.Controls.Add(this.txtFullName);
            this.grpEdit.Controls.Add(this.txtPhone);
            this.grpEdit.Controls.Add(this.txtEmployee);
            this.grpEdit.Controls.Add(this.txtDepartment);
            this.grpEdit.Controls.Add(this.dtpBirth);
            //
            // labels & inputs
            //
            this.lblFullName.Text = "ФИО:";
            this.lblFullName.Location = new System.Drawing.Point(15, 30);
            this.lblFullName.AutoSize = true;

            this.txtFullName.Location = new System.Drawing.Point(120, 27);
            this.txtFullName.Size = new System.Drawing.Size(280, 23);

            this.lblBirth.Text = "Дата рождения:";
            this.lblBirth.Location = new System.Drawing.Point(420, 30);
            this.lblBirth.AutoSize = true;

            this.dtpBirth.Location = new System.Drawing.Point(540, 27);
            this.dtpBirth.Size = new System.Drawing.Size(200, 23);
            this.dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblPhone.Text = "Телефон:";
            this.lblPhone.Location = new System.Drawing.Point(15, 65);
            this.lblPhone.AutoSize = true;

            this.txtPhone.Location = new System.Drawing.Point(120, 62);
            this.txtPhone.Size = new System.Drawing.Size(280, 23);

            this.lblEmployee.Text = "Табельный №:";
            this.lblEmployee.Location = new System.Drawing.Point(420, 65);
            this.lblEmployee.AutoSize = true;

            this.txtEmployee.Location = new System.Drawing.Point(540, 62);
            this.txtEmployee.Size = new System.Drawing.Size(200, 23);

            this.lblDepartment.Text = "Подразделение:";
            this.lblDepartment.Location = new System.Drawing.Point(15, 100);
            this.lblDepartment.AutoSize = true;

            this.txtDepartment.Location = new System.Drawing.Point(120, 97);
            this.txtDepartment.Size = new System.Drawing.Size(620, 23);
            //
            // buttons
            //
            this.btnNew.Text = "+ Новый";
            this.btnNew.Location = new System.Drawing.Point(120, 135);
            this.btnNew.Size = new System.Drawing.Size(100, 30);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.grpEdit.Controls.Add(this.btnNew);

            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(230, 135);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.grpEdit.Controls.Add(this.btnSave);

            this.btnDelete.Text = "Удалить";
            this.btnDelete.Location = new System.Drawing.Point(340, 135);
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.grpEdit.Controls.Add(this.btnDelete);

            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(640, 135);
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.grpEdit.Controls.Add(this.btnClose);
            //
            // ClientForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 491);
            this.Controls.Add(this.dgClients);
            this.Controls.Add(this.grpEdit);
            this.Name = "ClientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Заявители";
            ((System.ComponentModel.ISupportInitialize)(this.dgClients)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
