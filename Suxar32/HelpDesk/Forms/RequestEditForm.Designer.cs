namespace HelpDesk.Forms
{
    partial class RequestEditForm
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

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblSpec;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Label lblPlanned;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.ComboBox cmbSpecialist;
        private System.Windows.Forms.ComboBox cmbPriority;
        private System.Windows.Forms.DateTimePicker dtpPlanned;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblClient = new System.Windows.Forms.Label();
            this.lblSpec = new System.Windows.Forms.Label();
            this.lblPriority = new System.Windows.Forms.Label();
            this.lblPlanned = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.cmbSpecialist = new System.Windows.Forms.ComboBox();
            this.cmbPriority = new System.Windows.Forms.ComboBox();
            this.dtpPlanned = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // Labels
            //
            this.lblTitle.Text = "Название:";
            this.lblTitle.Location = new System.Drawing.Point(20, 25);
            this.lblTitle.AutoSize = true;

            this.lblClient.Text = "Заявитель:";
            this.lblClient.Location = new System.Drawing.Point(20, 65);
            this.lblClient.AutoSize = true;

            this.lblSpec.Text = "Специалист:";
            this.lblSpec.Location = new System.Drawing.Point(20, 105);
            this.lblSpec.AutoSize = true;

            this.lblPriority.Text = "Приоритет:";
            this.lblPriority.Location = new System.Drawing.Point(20, 145);
            this.lblPriority.AutoSize = true;

            this.lblPlanned.Text = "Плановая дата:";
            this.lblPlanned.Location = new System.Drawing.Point(20, 185);
            this.lblPlanned.AutoSize = true;

            this.lblDescription.Text = "Описание:";
            this.lblDescription.Location = new System.Drawing.Point(20, 225);
            this.lblDescription.AutoSize = true;

            this.lblStatus.Text = "";
            this.lblStatus.Location = new System.Drawing.Point(140, 405);
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblStatus.AutoSize = true;
            //
            // txtTitle
            //
            this.txtTitle.Location = new System.Drawing.Point(140, 22);
            this.txtTitle.Size = new System.Drawing.Size(420, 23);
            //
            // cmbClient
            //
            this.cmbClient.Location = new System.Drawing.Point(140, 62);
            this.cmbClient.Size = new System.Drawing.Size(420, 23);
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // cmbSpecialist
            //
            this.cmbSpecialist.Location = new System.Drawing.Point(140, 102);
            this.cmbSpecialist.Size = new System.Drawing.Size(420, 23);
            this.cmbSpecialist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // cmbPriority
            //
            this.cmbPriority.Location = new System.Drawing.Point(140, 142);
            this.cmbPriority.Size = new System.Drawing.Size(200, 23);
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // dtpPlanned
            //
            this.dtpPlanned.Location = new System.Drawing.Point(140, 182);
            this.dtpPlanned.Size = new System.Drawing.Size(200, 23);
            this.dtpPlanned.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPlanned.CustomFormat = "dd.MM.yyyy HH:mm";
            //
            // txtDescription
            //
            this.txtDescription.Location = new System.Drawing.Point(140, 222);
            this.txtDescription.Size = new System.Drawing.Size(420, 170);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(345, 410);
            this.btnSave.Size = new System.Drawing.Size(100, 32);
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(460, 410);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // RequestEditForm
            //
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 460);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.lblSpec);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.lblPlanned);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.cmbSpecialist);
            this.Controls.Add(this.cmbPriority);
            this.Controls.Add(this.dtpPlanned);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RequestEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Обращение";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
