using Firebase.Database;
using Firebase.Database.Query;
using REST_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace REST_API.Services
{
    public class FirebaseService
    {
        private readonly FirebaseClient _firebase;

        public FirebaseService()
        {
            _firebase = new FirebaseClient("https://baomatdulieu-22d40-default-rtdb.asia-southeast1.firebasedatabase.app/");
        }

        // UngVien Methods
        public async Task AddUngVien(UngVien uv)
        {
            await _firebase.Child("UngVien").PostAsync(uv);
        }
        public async Task<List<UngVien>> GetAllUngVien()
        {
            try
            {
                var data = await _firebase.Child("UngVien").OnceAsync<UngVien>();
                return data.Select(x => new UngVien
                {
                    Id = x.Key,
                    HoTen = x.Object.HoTen,
                    SoDienThoai = x.Object.SoDienThoai,
                    Email = x.Object.Email,
                    ViTri = x.Object.ViTri,
                    GioiTinh = x.Object.GioiTinh,
                    NgaySinh = x.Object.NgaySinh,
                    NgayNopDon = x.Object.NgayNopDon,
                    TrangThai = x.Object.TrangThai
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 Firebase error: " + ex.Message);
                throw;
            }
        }
        
        public async Task UpdateUngVien(string id, UngVien uv)
        {
            await _firebase.Child("UngVien").Child(id).PutAsync(uv);
        }

        public async Task DeleteUngVien(string id)
        {
            await _firebase.Child("UngVien").Child(id).DeleteAsync();
        }

        public async Task<int> CountDaTuyenByViTri(string tenViTri)
        {
            var ungViens = await _firebase.Child("UngVien").OnceAsync<UngVien>();
            return ungViens.Count(x => x.Object.ViTri == tenViTri && x.Object.TrangThai == "Đã tuyển");
        }

        // ViTri Methods
        public async Task AddViTri(ViTri vt)
        {
            var result = await _firebase.Child("ViTri").PostAsync(vt);
            vt.Id = result.Key;
            await UpdateViTri(result.Key, vt);
        }

        public async Task<List<ViTri>> GetAllViTri()
        {
            var list = await _firebase.Child("ViTri").OnceAsync<ViTri>();
            return list.Select(item => new ViTri
            {
                Id = item.Key,
                TenViTri = item.Object.TenViTri,
                SoLuong = item.Object.SoLuong,
                TrangThai = item.Object.TrangThai,
                MoTa = item.Object.MoTa
            }).ToList();
        }

        public async Task UpdateViTri(string id, ViTri vt)
        {
            await _firebase.Child("ViTri").Child(id).PutAsync(vt);
        }

        public async Task DeleteViTri(string id)
        {
            await _firebase.Child("ViTri").Child(id).DeleteAsync();
        }

        // BaoCao Methods
        public async Task AddBaoCao(BaoCao bc)
        {
            await _firebase.Child("BaoCao").PostAsync(bc);
        }

        public async Task<List<BaoCao>> GetAllBaoCao()
        {
            var data = await _firebase.Child("BaoCao").OnceAsync<BaoCao>();
            return data.Select(x => new BaoCao
            {
                Id = x.Key,
                ViTri = x.Object.ViTri,
                SoLuongTuyen = x.Object.SoLuongTuyen,
                SoUngVien = x.Object.SoUngVien,
                DaTuyen = x.Object.DaTuyen,
                BiLoai = x.Object.BiLoai,
                TyLeTuyenDu = x.Object.TyLeTuyenDu
            }).ToList();
        }

        public async Task UpdateBaoCao(string id, BaoCao bc)
        {
            await _firebase.Child("BaoCao").Child(id).PutAsync(bc);
        }

        public async Task DeleteBaoCao(string id)
        {
            await _firebase.Child("BaoCao").Child(id).DeleteAsync();
        }

        // XetDuyet Methods
        public async Task AddXetDuyet(XetDuyet xd)
        {
            await _firebase.Child("XetDuyet").PostAsync(xd);
        }

        public async Task<List<XetDuyet>> GetAllXetDuyet()
        {
            var data = await _firebase.Child("XetDuyet").OnceAsync<XetDuyet>();
            return data.Select(x => new XetDuyet
            {
                Id = x.Key,
                UngVienId = x.Object.UngVienId,
                ViTriId = x.Object.ViTriId,
                TrangThai = x.Object.TrangThai,
                GhiChu = x.Object.GhiChu
            }).ToList();
        }

        // Dang nhap, Dang ky

        // Kiểm tra email trùng lặp
        public async Task<string> AddNguoiDung(NguoiDung nguoiDung)
        {
            try
            {
                var result = await _firebase.Child("NguoiDung").PostAsync(nguoiDung);
                return result.Key; // Trả về Firebase Key
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm người dùng: {ex.Message}");
            }
        }

        public async Task<bool> KiemTraEmailTonTai(string email)
        {
            try
            {
                var nguoiDungs = await _firebase.Child("NguoiDung").OnceAsync<NguoiDung>();
                return nguoiDungs.Any(x => x.Object != null && x.Object.Email == email);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi kiểm tra email: {ex.Message}");
                return false;
            }
        }

        // Đăng nhập
        public async Task<NguoiDung> DangNhap(string email, string matKhau)
        {
            try
            {
                var data = await _firebase.Child("NguoiDung").OnceAsync<NguoiDung>();
                var nguoiDung = data.FirstOrDefault(x => x.Object.Email == email && x.Object.MatKhau == matKhau);
                if (nguoiDung != null)
                {
                    return new NguoiDung
                    {
                        Ten = nguoiDung.Object.Ten,
                        Email = nguoiDung.Object.Email,
                        MatKhau = nguoiDung.Object.MatKhau,
                        VaiTro = nguoiDung.Object.VaiTro
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Firebase error: {ex.Message}");
                throw;
            }
        }

        

        public async Task UpdateNguoiDung(string id, NguoiDung nguoiDung)
        {
            await _firebase.Child("NguoiDung").Child(id).PutAsync(nguoiDung);
        }

    }
}