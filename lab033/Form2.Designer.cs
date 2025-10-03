namespace lab033
{
    partial class Form2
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
            this.txtStudentID = new System.Windows.Forms.TextBox();
            this.lblStudentID = new System.Windows.Forms.Label();
            this.cmbFalcuty = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.txtAvgScore = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblFalcuty = new System.Windows.Forms.Label();
            this.lblAvgScore = new System.Windows.Forms.Label();
            this.btnExitForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtStudentID
            // 
            this.txtStudentID.Location = new System.Drawing.Point(99, 25);
            this.txtStudentID.MaxLength = 10;
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new System.Drawing.Size(270, 20);
            this.txtStudentID.TabIndex = 0;
            // 
            // lblStudentID
            // 
            this.lblStudentID.AutoSize = true;
            this.lblStudentID.Location = new System.Drawing.Point(12, 32);
            this.lblStudentID.Name = "lblStudentID";
            this.lblStudentID.Size = new System.Drawing.Size(81, 13);
            this.lblStudentID.TabIndex = 1;
            this.lblStudentID.Text = "Mã số sinh viên";
            this.lblStudentID.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmbFalcuty
            // 
            this.cmbFalcuty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFalcuty.FormattingEnabled = true;
            this.cmbFalcuty.Items.AddRange(new object[] {
            "Công nghệ thông tin",
            "Ngôn ngữ Anh",
            "Quản trị kinh doanh"});
            this.cmbFalcuty.Location = new System.Drawing.Point(99, 99);
            this.cmbFalcuty.Name = "cmbFalcuty";
            this.cmbFalcuty.Size = new System.Drawing.Size(368, 21);
            this.cmbFalcuty.TabIndex = 2;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(294, 212);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 35);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Thêm mới";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(99, 62);
            this.txtStudentName.MaxLength = 100;
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(368, 20);
            this.txtStudentName.TabIndex = 0;
            // 
            // txtAvgScore
            // 
            this.txtAvgScore.Location = new System.Drawing.Point(99, 142);
            this.txtAvgScore.Name = "txtAvgScore";
            this.txtAvgScore.Size = new System.Drawing.Size(112, 20);
            this.txtAvgScore.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 65);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(71, 13);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Tên sinh viên";
            this.lblName.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblFalcuty
            // 
            this.lblFalcuty.AutoSize = true;
            this.lblFalcuty.Location = new System.Drawing.Point(12, 102);
            this.lblFalcuty.Name = "lblFalcuty";
            this.lblFalcuty.Size = new System.Drawing.Size(32, 13);
            this.lblFalcuty.TabIndex = 1;
            this.lblFalcuty.Text = "Khoa";
            this.lblFalcuty.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblAvgScore
            // 
            this.lblAvgScore.AutoSize = true;
            this.lblAvgScore.Location = new System.Drawing.Point(12, 145);
            this.lblAvgScore.Name = "lblAvgScore";
            this.lblAvgScore.Size = new System.Drawing.Size(48, 13);
            this.lblAvgScore.TabIndex = 1;
            this.lblAvgScore.Text = "Điểm TB";
            this.lblAvgScore.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnExitForm
            // 
            this.btnExitForm.Location = new System.Drawing.Point(392, 212);
            this.btnExitForm.Name = "btnExitForm";
            this.btnExitForm.Size = new System.Drawing.Size(75, 35);
            this.btnExitForm.TabIndex = 3;
            this.btnExitForm.Text = "Thoát";
            this.btnExitForm.UseVisualStyleBackColor = true;
            this.btnExitForm.Click += new System.EventHandler(this.btnExitForm_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 284);
            this.Controls.Add(this.btnExitForm);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbFalcuty);
            this.Controls.Add(this.lblAvgScore);
            this.Controls.Add(this.lblFalcuty);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblStudentID);
            this.Controls.Add(this.txtAvgScore);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.txtStudentID);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtStudentID;
        private System.Windows.Forms.Label lblStudentID;
        private System.Windows.Forms.ComboBox cmbFalcuty;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtAvgScore;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblFalcuty;
        private System.Windows.Forms.Label lblAvgScore;
        private System.Windows.Forms.Button btnExitForm;
    }
}