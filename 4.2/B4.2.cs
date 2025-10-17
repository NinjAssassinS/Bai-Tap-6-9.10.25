using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using _4._2.Models;

namespace _4._2
{
    public partial class frmStudentManagement : Form
    {
        public frmStudentManagement()
        {
            InitializeComponent();
        }

        private void frmStudentManagement_Load(object sender, EventArgs e)
        {
            try
            {
                StudentContextDB context = new StudentContextDB();
                List<Faculty> listFalcultys = context.Faculty.ToList();
                List<Student> listStudent = context.Student.Include(s => s.Faculty).ToList();

                FillFalcultyCombobox(listFalcultys);
                BindGrid(listStudent);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FillFalcultyCombobox(List<Faculty> listFalcultys)
        {
            cmbFaculty.DataSource = listFalcultys;
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                dgvStudent.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string idText = txtStudentID.Text.Trim();
                string name = txtFullName.Text.Trim();
                double score;

                // Kiểm tra nhập đầy đủ
                if (string.IsNullOrEmpty(idText) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(txtAverageScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                // Kiểm tra độ dài mã số sinh viên (nếu cần)
                if (idText.Length != 10)
                {
                    MessageBox.Show("Mã số sinh viên phải có 10 ký tự!");
                    return;
                }

                // Chuyển đổi StudentID sang kiểu long
                if (!long.TryParse(idText, out long id))
                {
                    MessageBox.Show("Mã số sinh viên phải là số!");
                    return;
                }

                // Kiểm tra điểm hợp lệ
                if (!double.TryParse(txtAverageScore.Text, out score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Điểm trung bình phải nằm trong khoảng 0 - 10!");
                    return;
                }

                int facultyID = (int)cmbFaculty.SelectedValue;

                using (var context = new StudentContextDB())
                {
                    // So sánh StudentID kiểu long
                    Student existing = context.Student.FirstOrDefault(s => s.StudentID == id);
                    if (existing != null)
                    {
                        MessageBox.Show("Mã số sinh viên đã tồn tại!");
                        return;
                    }

                    // Tạo mới đối tượng Student
                    Student newStudent = new Student()
                    {
                        StudentID = (int)id,
                        FullName = name,
                        AverageScore = score,
                        FacultyID = facultyID
                    };

                    context.Student.Add(newStudent);
                    context.SaveChanges();

                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                    ResetForm();
                    BindGrid(context.Student.Include(f => f.Faculty).ToList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string idText = txtStudentID.Text.Trim();

            // Kiểm tra đầu vào hợp lệ
            if (string.IsNullOrEmpty(idText))
            {
                MessageBox.Show("Vui lòng nhập mã số sinh viên!");
                return;
            }

            // Chuyển sang kiểu long
            if (!long.TryParse(idText, out long id))
            {
                MessageBox.Show("Mã số sinh viên phải là số!");
                return;
            }

            using (var context = new StudentContextDB())
            {
                Student dbUpdate = context.Student.FirstOrDefault(p => p.StudentID == id);
                if (dbUpdate == null)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần sửa!");
                    return;
                }

                // Cập nhật dữ liệu
                dbUpdate.FullName = txtFullName.Text.Trim();

                if (!double.TryParse(txtAverageScore.Text, out double score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Điểm trung bình phải nằm trong khoảng 0 - 10!");
                    return;
                }

                dbUpdate.AverageScore = score;
                dbUpdate.FacultyID = (int)cmbFaculty.SelectedValue;

                context.SaveChanges();
                MessageBox.Show("Cập nhật dữ liệu thành công!");
                ResetForm();
                BindGrid(context.Student.Include(f => f.Faculty).ToList());
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string idText = txtStudentID.Text.Trim();

            if (string.IsNullOrEmpty(idText))
            {
                MessageBox.Show("Vui lòng nhập mã số sinh viên!");
                return;
            }

            // Chuyển sang kiểu long
            if (!long.TryParse(idText, out long id))
            {
                MessageBox.Show("Mã số sinh viên phải là số!");
                return;
            }

            using (var context = new StudentContextDB())
            {
                Student dbDelete = context.Student.FirstOrDefault(p => p.StudentID == id);
                if (dbDelete == null)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                    return;
                }

                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    context.Student.Remove(dbDelete);
                    context.SaveChanges();
                    MessageBox.Show("Xóa sinh viên thành công!");
                    ResetForm();
                    BindGrid(context.Student.Include(f => f.Faculty).ToList());
                }
            }
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];
                txtStudentID.Text = row.Cells[0].Value.ToString();
                txtFullName.Text = row.Cells[1].Value.ToString();
                cmbFaculty.Text = row.Cells[2].Value.ToString();
                txtAverageScore.Text = row.Cells[3].Value.ToString();
            }
        }
            private void ResetForm()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtAverageScore.Clear();
            cmbFaculty.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
        "Bạn có chắc chắn muốn thoát?",
        "Xác nhận thoát",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (dr == DialogResult.Yes)
            {
                this.Close(); // Đóng form hiện tại
            }
        }
    }
}
