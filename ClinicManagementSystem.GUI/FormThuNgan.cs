using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManagementClient.Helpers;
using ClinicManagement.Common.DTOs; 

namespace ClinicManagementClient.Forms
{
    public partial class FormThuNgan : Form
    {
        private readonly string baseUrl = "HoaDon"; // chỉ cần endpoint, ApiClient sẽ tự thêm base URL

        public FormThuNgan()
        {
            InitializeComponent();
            // Đảm bảo token đã được set sau khi login
            ApiClient.SetToken(UserSession.Token);
        }

        // ============================
        // 1. TẠO HÓA ĐƠN MỚI
        // ============================
        private async void btnTaoHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaBenhNhan.Text) || nudTongTien.Value <= 0)
            {
                MessageBox.Show("Vui lòng nhập Mã Bệnh Nhân và Tổng Tiền (lớn hơn 0)!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnTaoHoaDon.Enabled = false;
            btnTaoHoaDon.Text = "Đang xử lý...";

            var requestData = new
            {
                maBenhNhan = txtMaBenhNhan.Text,
                tongTien = nudTongTien.Value,
                ghiChu = txtGhiChu.Text,
                trangThai = "ChuaThanhToan",
                ngayLap = DateTime.Now
            };

            try
            {
                // Gọi API tạo hóa đơn
                var response = await ApiClient.PostAsync($"{baseUrl}/create", requestData);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo hóa đơn thành công!", "Thông báo");
                    txtMaBenhNhan.Clear();
                    nudTongTien.Value = 0;
                    txtGhiChu.Clear();
                }
                else
                {
                    MessageBox.Show($"Tạo hóa đơn thất bại. Lỗi: {response.StatusCode}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối tới Server: " + ex.Message, "Lỗi kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTaoHoaDon.Enabled = true;
                btnTaoHoaDon.Text = "Tạo Hóa Đơn";
            }
        }

        // ============================
        // 2. THANH TOÁN HÓA ĐƠN
        // ============================
        private async void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHoaDon.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã Hóa Đơn cần thanh toán!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận thu tiền hóa đơn: {txtMaHoaDon.Text}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            btnThanhToan.Enabled = false;
            btnThanhToan.Text = "Đang thanh toán...";

            try
            {
                var response = await ApiClient.PostAsync($"{baseUrl}/{txtMaHoaDon.Text}/pay", new { });

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thanh toán thành công! Trạng thái hóa đơn đã chuyển sang Đã Thanh Toán.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMaHoaDon.Clear();
                }
                else
                {
                    MessageBox.Show($"Thanh toán thất bại! Hóa đơn không tồn tại hoặc đã thanh toán.\nMã lỗi: {response.StatusCode}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối tới Server: " + ex.Message, "Lỗi kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnThanhToan.Enabled = true;
                btnThanhToan.Text = "Xác Nhận Đã Thu Tiền";
            }
        }
        private async void btnLayDanhSachCho_Click(object sender, EventArgs e)
        {
            // Gọi API lấy phiếu khám chưa thanh toán
            var dsCho = await ApiClient.GetAsync<List<PhieuKhamDetailDTO>>("PhieuKham/cho-thanh-toan");
            dgvDanhSachCho.DataSource = dsCho;
        }

        // Khi Thu ngân click vào 1 dòng trong bảng
        private void dgvDanhSachCho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var phieuChon = (PhieuKhamDetailDTO)dgvDanhSachCho.Rows[e.RowIndex].DataBoundItem;

                // Hiển thị thông tin lên các ô nhập liệu
                txtMaBenhNhan.Text = phieuChon.MaBenhNhan;
                txtTenBenhNhan.Text = phieuChon.TenBenhNhan;
                txtMaPhieuKham.Text = phieuChon.MaPhieuKham;

                // Sau đó gọi tiếp API lấy tiền thuốc/tiền khám để tính tổng tiền
                LoadChiTietHoaDon(phieuChon.MaPhieuKham);
            }
        }
        private async void LoadChiTietHoaDon(string maPhieuKham)
        {
            try
            {
                
                var result = await ApiClient.GetAsync<dynamic>($"HoaDon/calculate/{maPhieuKham}");

                if (result != null)
                {
                    // Gán giá trị vào ô Tổng Tiền trên giao diện
                    // Chú ý: nudTongTien là tên cái NumericUpDown trong hình image_5bba9f.png
                    nudTongTien.Value = result.tongCong;
                    txtGhiChu.Text = "Tiền khám + Tiền thuốc";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy chi tiết hóa đơn: " + ex.Message);
            }
        }
    }
}