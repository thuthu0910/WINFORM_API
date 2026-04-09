using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForm_CK.Models
{
    public class NguoiDung
    {
        public string Ten { get; set; }
        public string Email { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; } // "QuanLy" hoặc "NhanVien"
    }
}
