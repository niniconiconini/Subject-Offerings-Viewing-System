namespace SOMS
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.bt_manage = new System.Windows.Forms.Button();
            this.bt_view = new System.Windows.Forms.Button();
            this.SOVSlogo = new System.Windows.Forms.PictureBox();
            this.bt_logout = new System.Windows.Forms.Button();
            this.manageSO1 = new SOMS.manageSO();
            this.viewSO1 = new SOMS.viewSO();
            ((System.ComponentModel.ISupportInitialize)(this.SOVSlogo)).BeginInit();
            this.SuspendLayout();
            // 
            // bt_manage
            // 
            this.bt_manage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.bt_manage.Cursor = System.Windows.Forms.Cursors.Default;
            this.bt_manage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_manage.FlatAppearance.BorderSize = 0;
            this.bt_manage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_manage.Font = new System.Drawing.Font("Impact", 14.25F);
            this.bt_manage.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_manage.Location = new System.Drawing.Point(33, 506);
            this.bt_manage.Name = "bt_manage";
            this.bt_manage.Size = new System.Drawing.Size(224, 63);
            this.bt_manage.TabIndex = 8;
            this.bt_manage.Text = "Manage Subject Offerings";
            this.bt_manage.UseVisualStyleBackColor = false;
            this.bt_manage.Click += new System.EventHandler(this.bt_manage_Click);
            // 
            // bt_view
            // 
            this.bt_view.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.bt_view.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_view.FlatAppearance.BorderSize = 0;
            this.bt_view.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_view.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_view.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_view.Location = new System.Drawing.Point(33, 360);
            this.bt_view.Name = "bt_view";
            this.bt_view.Size = new System.Drawing.Size(224, 63);
            this.bt_view.TabIndex = 7;
            this.bt_view.Text = "View Subject Offerings";
            this.bt_view.UseVisualStyleBackColor = false;
            this.bt_view.Click += new System.EventHandler(this.bt_view_Click);
            // 
            // SOVSlogo
            // 
            this.SOVSlogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("SOVSlogo.BackgroundImage")));
            this.SOVSlogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.SOVSlogo.ErrorImage = ((System.Drawing.Image)(resources.GetObject("SOVSlogo.ErrorImage")));
            this.SOVSlogo.ImageLocation = "0,0";
            this.SOVSlogo.InitialImage = ((System.Drawing.Image)(resources.GetObject("SOVSlogo.InitialImage")));
            this.SOVSlogo.Location = new System.Drawing.Point(33, 62);
            this.SOVSlogo.Name = "SOVSlogo";
            this.SOVSlogo.Size = new System.Drawing.Size(224, 223);
            this.SOVSlogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.SOVSlogo.TabIndex = 6;
            this.SOVSlogo.TabStop = false;
            // 
            // bt_logout
            // 
            this.bt_logout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.bt_logout.Cursor = System.Windows.Forms.Cursors.Default;
            this.bt_logout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_logout.FlatAppearance.BorderSize = 0;
            this.bt_logout.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bt_logout.Font = new System.Drawing.Font("Impact", 14.25F);
            this.bt_logout.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_logout.Location = new System.Drawing.Point(91, 794);
            this.bt_logout.Name = "bt_logout";
            this.bt_logout.Size = new System.Drawing.Size(113, 42);
            this.bt_logout.TabIndex = 11;
            this.bt_logout.Text = "Logout";
            this.bt_logout.UseVisualStyleBackColor = false;
            this.bt_logout.Visible = false;
            this.bt_logout.Click += new System.EventHandler(this.bt_logout_Click);
            // 
            // manageSO1
            // 
            this.manageSO1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.manageSO1.Location = new System.Drawing.Point(293, -1);
            this.manageSO1.Name = "manageSO1";
            this.manageSO1.Size = new System.Drawing.Size(892, 863);
            this.manageSO1.TabIndex = 10;
            // 
            // viewSO1
            // 
            this.viewSO1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.viewSO1.Location = new System.Drawing.Point(293, -1);
            this.viewSO1.Name = "viewSO1";
            this.viewSO1.Size = new System.Drawing.Size(892, 863);
            this.viewSO1.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.ClientSize = new System.Drawing.Size(1184, 861);
            this.Controls.Add(this.bt_logout);
            this.Controls.Add(this.manageSO1);
            this.Controls.Add(this.viewSO1);
            this.Controls.Add(this.bt_manage);
            this.Controls.Add(this.bt_view);
            this.Controls.Add(this.SOVSlogo);
            this.Name = "Form1";
            this.Text = "SOMS";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SOVSlogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bt_manage;
        private System.Windows.Forms.Button bt_view;
        private System.Windows.Forms.PictureBox SOVSlogo;
        private viewSO viewSO1;
        private manageSO manageSO1;
        private System.Windows.Forms.Button bt_logout;
    }
}

