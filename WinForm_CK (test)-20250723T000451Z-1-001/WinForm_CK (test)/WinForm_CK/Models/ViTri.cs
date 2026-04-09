using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForm_CK.Models
{
    public class ViTri
    {
        public string Id { get; set; }
        public string TenViTri { get; set; }
        public string SoLuong { get; set; }
        public string MoTa { get; set; }
        public string TrangThai { get; set; }

        public ViTri()
        {
            Id = "";
            TenViTri = "";
            SoLuong = "";
            TrangThai = "Còn tuyển";
            MoTa = "";
        }

        public ViTri(string tenViTri, string soLuong, string trangThai, string moTa)
        {
            Id = "";
            TenViTri = tenViTri;
            SoLuong = soLuong;
            TrangThai = trangThai;
            MoTa = moTa;
        }

    }
}
