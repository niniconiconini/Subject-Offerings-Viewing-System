namespace SOMS
{
    partial class updateSO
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(updateSO));
            this.bt_update = new System.Windows.Forms.Button();
            this.grpbx_uploadFiles = new System.Windows.Forms.GroupBox();
            this.tb_fileName = new System.Windows.Forms.TextBox();
            this.bt_browse = new System.Windows.Forms.Button();
            this.cb_program = new System.Windows.Forms.ComboBox();
            this.cb_semester = new System.Windows.Forms.ComboBox();
            this.cb_acadyr = new System.Windows.Forms.ComboBox();
            this.lb_semester = new System.Windows.Forms.Label();
            this.lb_program = new System.Windows.Forms.Label();
            this.lb_acadyr = new System.Windows.Forms.Label();
            this.lb_update = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pickSOattach = new System.Windows.Forms.OpenFileDialog();
            this.bt_refresh = new System.Windows.Forms.Button();
            this.bt_clear = new System.Windows.Forms.Button();
            this.grpbx_uploadFiles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // bt_update
            // 
            this.bt_update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_update.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bt_update.Font = new System.Drawing.Font("Tahoma", 14.25F);
            this.bt_update.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_update.Location = new System.Drawing.Point(476, 654);
            this.bt_update.Name = "bt_update";
            this.bt_update.Size = new System.Drawing.Size(140, 39);
            this.bt_update.TabIndex = 35;
            this.bt_update.Text = "Update";
            this.bt_update.UseVisualStyleBackColor = false;
            this.bt_update.Click += new System.EventHandler(this.bt_update_Click);
            // 
            // grpbx_uploadFiles
            // 
            this.grpbx_uploadFiles.Controls.Add(this.tb_fileName);
            this.grpbx_uploadFiles.Controls.Add(this.bt_browse);
            this.grpbx_uploadFiles.Location = new System.Drawing.Point(67, 581);
            this.grpbx_uploadFiles.Name = "grpbx_uploadFiles";
            this.grpbx_uploadFiles.Size = new System.Drawing.Size(755, 45);
            this.grpbx_uploadFiles.TabIndex = 43;
            this.grpbx_uploadFiles.TabStop = false;
            // 
            // tb_fileName
            // 
            this.tb_fileName.Font = new System.Drawing.Font("Tahoma", 14.25F);
            this.tb_fileName.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.tb_fileName.Location = new System.Drawing.Point(91, 11);
            this.tb_fileName.Name = "tb_fileName";
            this.tb_fileName.ReadOnly = true;
            this.tb_fileName.Size = new System.Drawing.Size(664, 30);
            this.tb_fileName.TabIndex = 1;
            // 
            // bt_browse
            // 
            this.bt_browse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_browse.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bt_browse.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_browse.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_browse.Location = new System.Drawing.Point(0, 7);
            this.bt_browse.Name = "bt_browse";
            this.bt_browse.Size = new System.Drawing.Size(91, 36);
            this.bt_browse.TabIndex = 0;
            this.bt_browse.Text = "Browse";
            this.bt_browse.UseVisualStyleBackColor = false;
            this.bt_browse.Click += new System.EventHandler(this.bt_browse_Click);
            // 
            // cb_program
            // 
            this.cb_program.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_program.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cb_program.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.cb_program.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.cb_program.FormattingEnabled = true;
            this.cb_program.Items.AddRange(new object[] {
            "Computer Science",
            "Information Technology"});
            this.cb_program.Location = new System.Drawing.Point(208, 520);
            this.cb_program.Name = "cb_program";
            this.cb_program.Size = new System.Drawing.Size(241, 33);
            this.cb_program.TabIndex = 42;
            // 
            // cb_semester
            // 
            this.cb_semester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_semester.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cb_semester.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_semester.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.cb_semester.FormattingEnabled = true;
            this.cb_semester.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester",
            "Summer Term"});
            this.cb_semester.Location = new System.Drawing.Point(581, 475);
            this.cb_semester.Name = "cb_semester";
            this.cb_semester.Size = new System.Drawing.Size(241, 33);
            this.cb_semester.TabIndex = 41;
            // 
            // cb_acadyr
            // 
            this.cb_acadyr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_acadyr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cb_acadyr.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.cb_acadyr.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.cb_acadyr.FormattingEnabled = true;
            this.cb_acadyr.Items.AddRange(new object[] {
            "2025-2026",
            "2024-2025",
            "2023-2024",
            "2022-2023"});
            this.cb_acadyr.Location = new System.Drawing.Point(208, 472);
            this.cb_acadyr.Name = "cb_acadyr";
            this.cb_acadyr.Size = new System.Drawing.Size(241, 33);
            this.cb_acadyr.TabIndex = 40;
            // 
            // lb_semester
            // 
            this.lb_semester.AutoSize = true;
            this.lb_semester.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_semester.Location = new System.Drawing.Point(482, 478);
            this.lb_semester.Name = "lb_semester";
            this.lb_semester.Size = new System.Drawing.Size(93, 25);
            this.lb_semester.TabIndex = 39;
            this.lb_semester.Text = "Semester:";
            // 
            // lb_program
            // 
            this.lb_program.AutoSize = true;
            this.lb_program.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F);
            this.lb_program.Location = new System.Drawing.Point(62, 523);
            this.lb_program.Name = "lb_program";
            this.lb_program.Size = new System.Drawing.Size(89, 25);
            this.lb_program.TabIndex = 38;
            this.lb_program.Text = "Program:";
            // 
            // lb_acadyr
            // 
            this.lb_acadyr.AutoSize = true;
            this.lb_acadyr.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_acadyr.Location = new System.Drawing.Point(62, 478);
            this.lb_acadyr.Name = "lb_acadyr";
            this.lb_acadyr.Size = new System.Drawing.Size(140, 25);
            this.lb_acadyr.TabIndex = 37;
            this.lb_acadyr.Text = "Academic Year:";
            // 
            // lb_update
            // 
            this.lb_update.AutoSize = true;
            this.lb_update.Font = new System.Drawing.Font("Microsoft YaHei UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_update.Location = new System.Drawing.Point(26, 28);
            this.lb_update.Name = "lb_update";
            this.lb_update.Size = new System.Drawing.Size(340, 35);
            this.lb_update.TabIndex = 36;
            this.lb_update.Text = "Update Subject Offerings";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.GridColor = System.Drawing.Color.Gainsboro;
            this.dataGridView1.Location = new System.Drawing.Point(67, 78);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Size = new System.Drawing.Size(755, 357);
            this.dataGridView1.TabIndex = 63;
            this.dataGridView1.RowHeaderMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_RowHeaderMouseDoubleClick);
            // 
            // pickSOattach
            // 
            this.pickSOattach.FileName = "pickSOattach";
            // 
            // bt_refresh
            // 
            this.bt_refresh.BackColor = System.Drawing.Color.Gainsboro;
            this.bt_refresh.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bt_refresh.BackgroundImage")));
            this.bt_refresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.bt_refresh.FlatAppearance.BorderSize = 0;
            this.bt_refresh.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bt_refresh.Location = new System.Drawing.Point(789, 402);
            this.bt_refresh.Name = "bt_refresh";
            this.bt_refresh.Size = new System.Drawing.Size(33, 33);
            this.bt_refresh.TabIndex = 75;
            this.bt_refresh.UseVisualStyleBackColor = false;
            this.bt_refresh.Click += new System.EventHandler(this.bt_refresh_Click);
            // 
            // bt_clear
            // 
            this.bt_clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.bt_clear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bt_clear.Font = new System.Drawing.Font("Tahoma", 14.25F);
            this.bt_clear.ForeColor = System.Drawing.SystemColors.Control;
            this.bt_clear.Location = new System.Drawing.Point(295, 654);
            this.bt_clear.Name = "bt_clear";
            this.bt_clear.Size = new System.Drawing.Size(140, 39);
            this.bt_clear.TabIndex = 77;
            this.bt_clear.Text = "Clear";
            this.bt_clear.UseVisualStyleBackColor = false;
            this.bt_clear.Click += new System.EventHandler(this.bt_clear_Click);
            // 
            // updateSO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.bt_clear);
            this.Controls.Add(this.bt_refresh);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.bt_update);
            this.Controls.Add(this.grpbx_uploadFiles);
            this.Controls.Add(this.cb_program);
            this.Controls.Add(this.cb_semester);
            this.Controls.Add(this.cb_acadyr);
            this.Controls.Add(this.lb_semester);
            this.Controls.Add(this.lb_program);
            this.Controls.Add(this.lb_acadyr);
            this.Controls.Add(this.lb_update);
            this.Name = "updateSO";
            this.Size = new System.Drawing.Size(892, 763);
            this.Load += new System.EventHandler(this.updateSO_Load);
            this.grpbx_uploadFiles.ResumeLayout(false);
            this.grpbx_uploadFiles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bt_update;
        private System.Windows.Forms.GroupBox grpbx_uploadFiles;
        private System.Windows.Forms.TextBox tb_fileName;
        private System.Windows.Forms.Button bt_browse;
        private System.Windows.Forms.ComboBox cb_program;
        private System.Windows.Forms.ComboBox cb_semester;
        private System.Windows.Forms.ComboBox cb_acadyr;
        private System.Windows.Forms.Label lb_semester;
        private System.Windows.Forms.Label lb_program;
        private System.Windows.Forms.Label lb_acadyr;
        private System.Windows.Forms.Label lb_update;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.OpenFileDialog pickSOattach;
        private System.Windows.Forms.Button bt_refresh;
        private System.Windows.Forms.Button bt_clear;
    }
}
