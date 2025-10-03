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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private List<Student> students = new List<Student>();

        public void ReceiveData(Student student)
        {
            foreach(var s in students)
            {
                if(s.MaSV == student.MaSV)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            students.Add(student);
            showStudents(students);
        }

        private void showStudents(List<Student> students)
        {
            dgvStudentList.Rows.Clear();
            int stt = 1;
            foreach(var student in students)
            {
                dgvStudentList.Rows.Add(stt++, student.MaSV, student.HoTen, student.Khoa, student.DiemTB);
            }
        }

        private void btnTSAdd_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.transferData = ReceiveData;
            f2.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFindStudent_TextChanged(object sender, EventArgs e)
        {
            string find = txtFindStudent.Text.ToLower();
            if(string.IsNullOrEmpty(find))
            {
                showStudents(students);
                return;
            }
            var found = students.Where(s => s.HoTen.ToLower().Contains(find) || s.MaSV.ToLower().Contains(find)).ToList();
            showStudents(found);
        }
    }
}
