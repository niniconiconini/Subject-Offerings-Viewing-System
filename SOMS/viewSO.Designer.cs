namespace SOMS
{
    partial class viewSO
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(viewSO));
            this.cb_program = new System.Windows.Forms.ComboBox();
            this.cb_semester = new System.Windows.Forms.ComboBox();
            this.cb_acadyr = new System.Windows.Forms.ComboBox();
            this.lb_semester = new System.Windows.Forms.Label();
            this.lb_program = new System.Windows.Forms.Label();
            this.lb_acadyr = new System.Windows.Forms.Label();
            this.bt_search = new System.Windows.Forms.Button();
            this.lb_view = new System.Windows.Forms.Label();
            this.bt_clear = new System.Windows.Forms.Button();
            this.webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).BeginInit();
            this.SuspendLayout();
            // 
            // cb_program
            // 
            this.cb_program.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_program.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cb_program.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.cb_program.FormattingEnabled = true;
            this.cb_program.Items.AddRange(new object[] {
            "Computer Science",
            "Information Technology"});
            this.cb_program.Location = new System.Drawing.Point(205, 122);
            this.cb_program.Name = "cb_program";
            this.cb_program.Size = new System.Drawing.Size(241, 33);
            this.cb_program.TabIndex = 38;
            // 
            // cb_semester
            // 
            this.cb_semester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_semester.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cb_semester.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_semester.FormattingEnabled = true;
            this.cb_semester.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester",
            "Summer Term"});
            this.cb_semester.Location = new System.Drawing.Point(578, 77);
            this.cb_semester.Name = "cb_semester";
            this.cb_semester.Size = new System.Drawing.Size(241, 33);
            this.cb_semester.TabIndex = 37;
            // 
            // cb_acadyr
            // 
            this.cb_acadyr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_acadyr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cb_acadyr.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.cb_acadyr.FormattingEnabled = true;
            this.cb_acadyr.Items.AddRange(new object[] {
            "2025-2026",
            "2024-2025",
            "2023-2024",
            "2022-2023"});
            this.cb_acadyr.Location = new System.Drawing.Point(205, 74);
            this.cb_acadyr.Name = "cb_acadyr";
            this.cb_acadyr.Size = new System.Drawing.Size(241, 33);
            this.cb_acadyr.TabIndex = 36;
            // 
            // lb_semester
            // 
            this.lb_semester.AutoSize = true;
            this.lb_semester.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_semester.Location = new System.Drawing.Point(479, 80);
            this.lb_semester.Name = "lb_semester";
            this.lb_semester.Size = new System.Drawing.Size(93, 25);
            this.lb_semester.TabIndex = 35;
            this.lb_semester.Text = "Semester:";
            // 
            // lb_program
            // 
            this.lb_program.AutoSize = true;
            this.lb_program.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.lb_program.Location = new System.Drawing.Point(59, 125);
            this.lb_program.Name = "lb_program";
            this.lb_program.Size = new System.Drawing.Size(89, 25);
            this.lb_program.TabIndex = 34;
            this.lb_program.Text = "Program:";
            // 
            // lb_acadyr
            // 
            this.lb_acadyr.AutoSize = true;
            this.lb_acadyr.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_acadyr.Location = new System.Drawing.Point(59, 80);
            this.lb_acadyr.Name = "lb_acadyr";
            this.lb_acadyr.Size = new System.Drawing.Size(140, 25);
            this.lb_acadyr.TabIndex = 33;
            this.lb_acadyr.Text = "Academic Year:";
            // 
            // bt_search
            // 
            this.bt_search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_search.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bt_search.BackgroundImage")));
            this.bt_search.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.bt_search.FlatAppearance.BorderSize = 0;
            this.bt_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_search.Location = new System.Drawing.Point(484, 169);
            this.bt_search.Name = "bt_search";
            this.bt_search.Size = new System.Drawing.Size(139, 39);
            this.bt_search.TabIndex = 32;
            this.bt_search.UseVisualStyleBackColor = false;
            this.bt_search.Click += new System.EventHandler(this.bt_search_Click);
            // 
            // lb_view
            // 
            this.lb_view.AutoSize = true;
            this.lb_view.Font = new System.Drawing.Font("Microsoft YaHei UI", 20.25F);
            this.lb_view.Location = new System.Drawing.Point(37, 26);
            this.lb_view.Name = "lb_view";
            this.lb_view.Size = new System.Drawing.Size(307, 35);
            this.lb_view.TabIndex = 31;
            this.lb_view.Text = "View Subject Offerings";
            // 
            // bt_clear
            // 
            this.bt_clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_clear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.bt_clear.FlatAppearance.BorderSize = 0;
            this.bt_clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_clear.Font = new System.Drawing.Font("Tahoma", 14.25F);
            this.bt_clear.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.bt_clear.Location = new System.Drawing.Point(307, 169);
            this.bt_clear.Name = "bt_clear";
            this.bt_clear.Size = new System.Drawing.Size(139, 39);
            this.bt_clear.TabIndex = 40;
            this.bt_clear.Text = "Clear";
            this.bt_clear.UseVisualStyleBackColor = false;
            this.bt_clear.Click += new System.EventHandler(this.bt_clear_Click);
            // 
            // webView21
            // 
            this.webView21.AllowExternalDrop = true;
            this.webView21.CreationProperties = null;
            this.webView21.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView21.Location = new System.Drawing.Point(64, 225);
            this.webView21.Name = "webView21";
            this.webView21.Size = new System.Drawing.Size(754, 602);
            this.webView21.TabIndex = 41;
            this.webView21.ZoomFactor = 1D;
            // 
            // viewSO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.webView21);
            this.Controls.Add(this.bt_clear);
            this.Controls.Add(this.cb_program);
            this.Controls.Add(this.cb_semester);
            this.Controls.Add(this.cb_acadyr);
            this.Controls.Add(this.lb_semester);
            this.Controls.Add(this.lb_program);
            this.Controls.Add(this.lb_acadyr);
            this.Controls.Add(this.bt_search);
            this.Controls.Add(this.lb_view);
            this.Name = "viewSO";
            this.Size = new System.Drawing.Size(892, 863);
            this.Load += new System.EventHandler(this.viewSO_Load);
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cb_program;
        private System.Windows.Forms.ComboBox cb_semester;
        private System.Windows.Forms.ComboBox cb_acadyr;
        private System.Windows.Forms.Label lb_semester;
        private System.Windows.Forms.Label lb_program;
        private System.Windows.Forms.Label lb_acadyr;
        private System.Windows.Forms.Button bt_search;
        private System.Windows.Forms.Label lb_view;
        private System.Windows.Forms.Button bt_clear;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
    }
}
