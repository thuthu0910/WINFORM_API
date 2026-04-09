using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForm_CK.Models
{
    public class UngVien
    {
        public string Id { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string GioiTinh { get; set; }
        public string NgaySinh { get; set; }
        public string ViTri { get; set; }
        public string NgayNopDon { get; set; }
        public string TrangThai { get; set; }

        public UngVien()
        {
            NgayNopDon = DateTime.Now.ToString("dd/MM/yyyy");
            TrangThai = "Đang chờ";
        }
    }


}
