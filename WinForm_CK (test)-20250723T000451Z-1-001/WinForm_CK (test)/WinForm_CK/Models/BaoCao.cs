using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForm_CK.Models
{
    public class BaoCao
    {
        public string Id { get; set; }
        public string ViTri { get; set; }
        public int SoLuongTuyen { get; set; }
        public int SoUngVien { get; set; }
        public int DaTuyen { get; set; }
        public int BiLoai { get; set; }
        public string TyLeTuyenDu { get; set; }
    }
}