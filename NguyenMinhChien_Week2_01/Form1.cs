using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NguyenMinhChien_Week2_01
{
    public partial class frm_qlsv : Form
    {
        public frm_qlsv()
        {
            InitializeComponent();
        }
        private int GetSelectedRow(string studentID)
        {
            // Duyệt qua tất cả các hàng trong DataGridView
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {
                // Kiểm tra cột MSSV (Cells[0])
                // Cần kiểm tra xem giá trị có null không trước khi gọi ToString()
                if (dgvStudent.Rows[i].Cells[0].Value != null && dgvStudent.Rows[i].Cells[0].Value.ToString() == studentID)
                {
                    return i; // Trả về chỉ số hàng nếu tìm thấy
                }
            }
            return -1; // Không tìm thấy
        }
        private void InsertUpdate(int selectedRow)
        {
            // Đảm bảo rằng bạn đã đặt tên các control đúng như hướng dẫn (txtStudentID, txtFullName, optFemale, txtAverageScore, cmbFaculty)

            // Cột 0: MSSV
            dgvStudent.Rows[selectedRow].Cells[0].Value = txt_mssv.Text;
            // Cột 1: Họ Tên
            dgvStudent.Rows[selectedRow].Cells[1].Value = txt_hoten.Text;
            // Cột 2: Giới tính (Sử dụng toán tử 3 ngôi để lấy "Nữ" hoặc "Nam")
            dgvStudent.Rows[selectedRow].Cells[2].Value = rd_nu.Checked ? "Nữ" : "Nam";
            // Cột 3: Điểm TB (Phải ép kiểu float sang string)
            // Cần đảm bảo rằng giá trị trong txtAverageScore.Text là số hợp lệ.
            dgvStudent.Rows[selectedRow].Cells[3].Value = float.Parse(txt_diemtb.Text).ToString();
            // Cột 4: Khoa
            dgvStudent.Rows[selectedRow].Cells[4].Value = cmb_nganh.Text;
        }

        private void frm_qlsv_Load(object sender, EventArgs e)
        {
            cmb_nganh.SelectedIndex = 0;
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_mssv.Text == "" || txt_hoten.Text == "" || txt_diemtb.Text == "")
                {
                    throw new Exception("Vui lòng nhập đầy đủ thông tin sinh viên!");
                }

                int selectedRow = GetSelectedRow(txt_mssv.Text);

                if (selectedRow == -1)
                {
                    selectedRow = dgvStudent.Rows.Add();
                    InsertUpdate(selectedRow);
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông Báo", MessageBoxButtons.OK);
                }
                else
                {
                    InsertUpdate(selectedRow);
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông Báo", MessageBoxButtons.OK);
                }
                CalculateGenderSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedRow = GetSelectedRow(txt_mssv.Text);
                if (selectedRow == -1)
                {
                    throw new Exception("Không tìm thấy MSSV cần xóa!");
                }
                else
                {
                    DialogResult dr = MessageBox.Show("Bạn có muốn xóa ?", "YES/NO", MessageBoxButtons.YesNo);
                    if (dr == DialogResult.Yes)
                    {
                        dgvStudent.Rows.RemoveAt(selectedRow);
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông Báo", MessageBoxButtons.OK);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow selectedRow = dgvStudent.Rows[e.RowIndex];

                    // Đọc dữ liệu từ DataGridView và hiển thị lên các controls
                    txt_mssv.Text = selectedRow.Cells[0].Value?.ToString();
                    txt_hoten.Text = selectedRow.Cells[1].Value?.ToString();
                    txt_diemtb.Text = selectedRow.Cells[3].Value?.ToString();

                    // Xử lý RadioButton Giới tính (Cột 2)
                    string gender = selectedRow.Cells[2].Value?.ToString();
                    if (gender == "Nam")
                    {
                        rd_nam.Checked = true;
                    }
                    else if (gender == "Nữ")
                    {
                        rd_nu.Checked = true;
                    }

                    // Xử lý ComboBox Khoa (Cột 4)
                    cmb_nganh.Text = selectedRow.Cells[4].Value?.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi hiển thị thông tin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void CalculateGenderSummary()
        {
            int maleCount = 0;
            int femaleCount = 0;

            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.IsNewRow) continue;

                string gender = row.Cells[2].Value?.ToString();

                if (gender == "Nam")
                {
                    maleCount++;
                }
                else if (gender == "Nữ")
                {
                    femaleCount++;
                }
            }

            txt_tongnam.Text = maleCount.ToString();
            txt_tongnu.Text = femaleCount.ToString();
        }
    }

}
