using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab033
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public delegate void DataTransfer(Student student);
        public DataTransfer transferData;



        private void btnAdd_Click(object sender, EventArgs e)
        {
            try 
            {
                if (string.IsNullOrEmpty(txtStudentID.Text) || string.IsNullOrEmpty(txtStudentName.Text) || string.IsNullOrEmpty(txtAvgScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin sinh viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (double.Parse(txtAvgScore.Text) < 0 || double.Parse(txtAvgScore.Text) > 10)
                {
                    MessageBox.Show("Điểm trung bình phải từ 0 đến 10.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Student student = new Student
                {
                    MaSV = txtStudentID.Text,
                    HoTen = txtStudentName.Text,
                    Khoa = cmbFalcuty.SelectedItem.ToString(),
                    DiemTB = double.Parse(txtAvgScore.Text)
                };
                transferData(student);
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Điểm trung bình phải là một số hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cmbFalcuty.SelectedIndex = 0;
        }

        private void btnExitForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
