namespace SOMS
{
    partial class manageSO
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.bt_upload = new System.Windows.Forms.Button();
            this.bt_update = new System.Windows.Forms.Button();
            this.bt_delete = new System.Windows.Forms.Button();
            this.bt_login = new System.Windows.Forms.Button();
            this.lb_password = new System.Windows.Forms.Label();
            this.tb_password = new System.Windows.Forms.TextBox();
            this.lb_username = new System.Windows.Forms.Label();
            this.tb_username = new System.Windows.Forms.TextBox();
            this.lb_login = new System.Windows.Forms.Label();
            this.deleteSO1 = new SOMS.deleteSO();
            this.updateSO1 = new SOMS.updateSO();
            this.uploadSO1 = new SOMS.uploadSO();
            this.lb_view = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // bt_upload
            // 
            this.bt_upload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_upload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.bt_upload.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_upload.FlatAppearance.BorderSize = 0;
            this.bt_upload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_upload.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_upload.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_upload.Location = new System.Drawing.Point(34, 22);
            this.bt_upload.Name = "bt_upload";
            this.bt_upload.Size = new System.Drawing.Size(229, 63);
            this.bt_upload.TabIndex = 8;
            this.bt_upload.Text = "Upload Subject Offering";
            this.bt_upload.UseVisualStyleBackColor = false;
            this.bt_upload.Click += new System.EventHandler(this.bt_upload_Click);
            // 
            // bt_update
            // 
            this.bt_update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_update.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.bt_update.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_update.FlatAppearance.BorderSize = 0;
            this.bt_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_update.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_update.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_update.Location = new System.Drawing.Point(318, 22);
            this.bt_update.Name = "bt_update";
            this.bt_update.Size = new System.Drawing.Size(229, 63);
            this.bt_update.TabIndex = 9;
            this.bt_update.Text = "Update Subject Offering";
            this.bt_update.UseVisualStyleBackColor = false;
            this.bt_update.Click += new System.EventHandler(this.bt_update_Click);
            // 
            // bt_delete
            // 
            this.bt_delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_delete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.bt_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_delete.FlatAppearance.BorderSize = 0;
            this.bt_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_delete.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_delete.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_delete.Location = new System.Drawing.Point(603, 22);
            this.bt_delete.Name = "bt_delete";
            this.bt_delete.Size = new System.Drawing.Size(229, 63);
            this.bt_delete.TabIndex = 10;
            this.bt_delete.Text = "Delete Subject Offering";
            this.bt_delete.UseVisualStyleBackColor = false;
            this.bt_delete.Click += new System.EventHandler(this.bt_delete_Click);
            // 
            // bt_login
            // 
            this.bt_login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_login.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bt_login.Font = new System.Drawing.Font("Tahoma", 14.25F);
            this.bt_login.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_login.Location = new System.Drawing.Point(376, 512);
            this.bt_login.Name = "bt_login";
            this.bt_login.Size = new System.Drawing.Size(140, 39);
            this.bt_login.TabIndex = 51;
            this.bt_login.Text = "Login";
            this.bt_login.UseVisualStyleBackColor = false;
            this.bt_login.Click += new System.EventHandler(this.bt_login_Click);
            // 
            // lb_password
            // 
            this.lb_password.AutoSize = true;
            this.lb_password.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.lb_password.Location = new System.Drawing.Point(221, 441);
            this.lb_password.Name = "lb_password";
            this.lb_password.Size = new System.Drawing.Size(96, 25);
            this.lb_password.TabIndex = 50;
            this.lb_password.Text = "Password:";
            // 
            // tb_password
            // 
            this.tb_password.Font = new System.Drawing.Font("Tahoma", 14.25F);
            this.tb_password.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.tb_password.Location = new System.Drawing.Point(344, 439);
            this.tb_password.Name = "tb_password";
            this.tb_password.Size = new System.Drawing.Size(327, 30);
            this.tb_password.TabIndex = 49;
            this.tb_password.UseSystemPasswordChar = true;
            // 
            // lb_username
            // 
            this.lb_username.AutoSize = true;
            this.lb_username.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.lb_username.Location = new System.Drawing.Point(221, 373);
            this.lb_username.Name = "lb_username";
            this.lb_username.Size = new System.Drawing.Size(101, 25);
            this.lb_username.TabIndex = 48;
            this.lb_username.Text = "Username:";
            // 
            // tb_username
            // 
            this.tb_username.Font = new System.Drawing.Font("Tahoma", 14.25F);
            this.tb_username.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.tb_username.Location = new System.Drawing.Point(344, 371);
            this.tb_username.Name = "tb_username";
            this.tb_username.Size = new System.Drawing.Size(327, 30);
            this.tb_username.TabIndex = 47;
            // 
            // lb_login
            // 
            this.lb_login.AutoSize = true;
            this.lb_login.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.lb_login.Location = new System.Drawing.Point(301, 311);
            this.lb_login.Name = "lb_login";
            this.lb_login.Size = new System.Drawing.Size(304, 25);
            this.lb_login.TabIndex = 46;
            this.lb_login.Text = "Login to manage Subject Offerings";
            // 
            // deleteSO1
            // 
            this.deleteSO1.Location = new System.Drawing.Point(0, 100);
            this.deleteSO1.Name = "deleteSO1";
            this.deleteSO1.Size = new System.Drawing.Size(892, 763);
            this.deleteSO1.TabIndex = 13;
            // 
            // updateSO1
            // 
            this.updateSO1.Location = new System.Drawing.Point(0, 100);
            this.updateSO1.Name = "updateSO1";
            this.updateSO1.Size = new System.Drawing.Size(892, 763);
            this.updateSO1.TabIndex = 12;
            // 
            // uploadSO1
            // 
            this.uploadSO1.Location = new System.Drawing.Point(-3, 100);
            this.uploadSO1.Name = "uploadSO1";
            this.uploadSO1.Size = new System.Drawing.Size(892, 763);
            this.uploadSO1.TabIndex = 11;
            // 
            // lb_view
            // 
            this.lb_view.AutoSize = true;
            this.lb_view.Font = new System.Drawing.Font("Microsoft YaHei UI", 20.25F);
            this.lb_view.Location = new System.Drawing.Point(28, 100);
            this.lb_view.Name = "lb_view";
            this.lb_view.Size = new System.Drawing.Size(395, 35);
            this.lb_view.TabIndex = 52;
            this.lb_view.Text = "Please select a process above";
            // 
            // manageSO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.deleteSO1);
            this.Controls.Add(this.updateSO1);
            this.Controls.Add(this.uploadSO1);
            this.Controls.Add(this.bt_delete);
            this.Controls.Add(this.bt_update);
            this.Controls.Add(this.bt_upload);
            this.Controls.Add(this.bt_login);
            this.Controls.Add(this.lb_password);
            this.Controls.Add(this.tb_password);
            this.Controls.Add(this.lb_username);
            this.Controls.Add(this.tb_username);
            this.Controls.Add(this.lb_login);
            this.Controls.Add(this.lb_view);
            this.Name = "manageSO";
            this.Size = new System.Drawing.Size(892, 863);
            this.Load += new System.EventHandler(this.manageSO_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bt_upload;
        private System.Windows.Forms.Button bt_update;
        private System.Windows.Forms.Button bt_delete;
        private uploadSO uploadSO1;
        private updateSO updateSO1;
        private deleteSO deleteSO1;
        private System.Windows.Forms.Button bt_login;
        private System.Windows.Forms.Label lb_password;
        private System.Windows.Forms.TextBox tb_password;
        private System.Windows.Forms.Label lb_username;
        private System.Windows.Forms.TextBox tb_username;
        private System.Windows.Forms.Label lb_login;
        private System.Windows.Forms.Label lb_view;
    }
}
