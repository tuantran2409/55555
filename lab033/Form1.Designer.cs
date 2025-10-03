namespace lab033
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.FunTSmenu = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.btnExit = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnTSAdd = new System.Windows.Forms.ToolStripButton();
            this.lblTSFindStudentByName = new System.Windows.Forms.ToolStripLabel();
            this.txtFindStudent = new System.Windows.Forms.ToolStripTextBox();
            this.dgvStudentList = new System.Windows.Forms.DataGridView();
            this.clTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clMSSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clFalcuty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clAvgScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentList)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FunTSmenu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 41);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // FunTSmenu
            // 
            this.FunTSmenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAdd,
            this.btnExit});
            this.FunTSmenu.Name = "FunTSmenu";
            this.FunTSmenu.Size = new System.Drawing.Size(77, 37);
            this.FunTSmenu.Text = "Chức năng";
            // 
            // btnAdd
            // 
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(180, 22);
            this.btnAdd.Text = "Thêm mới";
            this.btnAdd.Click += new System.EventHandler(this.btnTSAdd_Click);
            // 
            // btnExit
            // 
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(180, 22);
            this.btnExit.Text = "Thoát";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnTSAdd,
            this.txtFindStudent,
            this.lblTSFindStudentByName});
            this.toolStrip1.Location = new System.Drawing.Point(0, 41);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 48);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnTSAdd
            // 
            this.btnTSAdd.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnTSAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnTSAdd.Image")));
            this.btnTSAdd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnTSAdd.Name = "btnTSAdd";
            this.btnTSAdd.Size = new System.Drawing.Size(128, 45);
            this.btnTSAdd.Text = "Thêm mới";
            this.btnTSAdd.Click += new System.EventHandler(this.btnTSAdd_Click);
            // 
            // lblTSFindStudentByName
            // 
            this.lblTSFindStudentByName.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.lblTSFindStudentByName.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblTSFindStudentByName.Name = "lblTSFindStudentByName";
            this.lblTSFindStudentByName.Size = new System.Drawing.Size(250, 45);
            this.lblTSFindStudentByName.Text = "Tìm kiếm sinh viên theo tên";
            // 
            // txtFindStudent
            // 
            this.txtFindStudent.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.txtFindStudent.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtFindStudent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFindStudent.Name = "txtFindStudent";
            this.txtFindStudent.Size = new System.Drawing.Size(250, 48);
            this.txtFindStudent.TextChanged += new System.EventHandler(this.txtFindStudent_TextChanged);
            // 
            // dgvStudentList
            // 
            this.dgvStudentList.AllowUserToAddRows = false;
            this.dgvStudentList.AllowUserToDeleteRows = false;
            this.dgvStudentList.AllowUserToResizeColumns = false;
            this.dgvStudentList.AllowUserToResizeRows = false;
            this.dgvStudentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudentList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clTT,
            this.clMSSV,
            this.clName,
            this.clFalcuty,
            this.clAvgScore});
            this.dgvStudentList.Location = new System.Drawing.Point(0, 90);
            this.dgvStudentList.Name = "dgvStudentList";
            this.dgvStudentList.ReadOnly = true;
            this.dgvStudentList.Size = new System.Drawing.Size(800, 358);
            this.dgvStudentList.TabIndex = 2;
            // 
            // clTT
            // 
            this.clTT.HeaderText = "Số TT";
            this.clTT.Name = "clTT";
            this.clTT.ReadOnly = true;
            // 
            // clMSSV
            // 
            this.clMSSV.HeaderText = "Mã Số SV";
            this.clMSSV.Name = "clMSSV";
            this.clMSSV.ReadOnly = true;
            this.clMSSV.Width = 150;
            // 
            // clName
            // 
            this.clName.HeaderText = "Tên sinh viên";
            this.clName.Name = "clName";
            this.clName.ReadOnly = true;
            this.clName.Width = 200;
            // 
            // clFalcuty
            // 
            this.clFalcuty.HeaderText = "Khoa";
            this.clFalcuty.Name = "clFalcuty";
            this.clFalcuty.ReadOnly = true;
            this.clFalcuty.Width = 200;
            // 
            // clAvgScore
            // 
            this.clAvgScore.HeaderText = "Điểm TB";
            this.clAvgScore.Name = "clAvgScore";
            this.clAvgScore.ReadOnly = true;
            this.clAvgScore.Width = 110;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvStudentList);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem FunTSmenu;
        private System.Windows.Forms.ToolStripMenuItem btnAdd;
        private System.Windows.Forms.ToolStripMenuItem btnExit;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnTSAdd;
        private System.Windows.Forms.ToolStripLabel lblTSFindStudentByName;
        private System.Windows.Forms.ToolStripTextBox txtFindStudent;
        private System.Windows.Forms.DataGridView dgvStudentList;
        private System.Windows.Forms.DataGridViewTextBoxColumn clTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn clMSSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn clName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clFalcuty;
        private System.Windows.Forms.DataGridViewTextBoxColumn clAvgScore;
    }
}

