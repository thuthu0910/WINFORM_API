using Firebase.Database; // cài thư viện FirebaseDatabase.net
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WinForm_CK.FormUngVien;

using WinForm_CK.Models;

namespace WinForm_CK
{

    public class FirebaseService
    {
        public FirebaseClient firebase;

        public FirebaseService()
        {
            firebase = new FirebaseClient("https://baomatdulieu-22d40-default-rtdb.asia-southeast1.firebasedatabase.app/");
        }

        public async Task AddUngVien(UngVien uv)
        {
            await firebase.Child("UngVien").PostAsync(uv);
        }

        public async Task<List<UngVien>> GetAllUngVien()
        {
            var data = await firebase.Child("UngVien").OnceAsync<UngVien>();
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

        public async Task UpdateUngVien(string id, UngVien uv)
        {
            await firebase.Child("UngVien").Child(id).PutAsync(uv);
        }


        public async Task DeleteUngVien(string id)
        {
            await firebase.Child("UngVien").Child(id).DeleteAsync();
        }
        // form vị trí 
        // Thêm vị trí mới
        public async Task<int> CountDaTuyenByViTri(string tenViTri)
        {
            try
            {
                var ungViens = await firebase.Child("UngVien").OnceAsync<UngVien>();
                return ungViens.Count(x => x.Object.ViTri == tenViTri && x.Object.TrangThai == "Đã tuyển");
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi đếm ứng viên đã tuyển: {ex.Message}");
            }
        }
        public async Task AddViTri(ViTri vt)
        {
            var result = await firebase
                .Child("ViTri")
                .PostAsync(vt);

            vt.Id = result.Key; // Lấy key Firebase gán vào Id
            await UpdateViTri(result.Key, vt); // Ghi lại bản ghi có chứa Id
        }

        // Lấy danh sách tất cả vị trí
        public async Task<List<ViTri>> GetAllViTri()
        {
            var list = await firebase
                .Child("ViTri")
                .OnceAsync<ViTri>();

            return list.Select(item => new ViTri
            {
                Id = item.Key,
                TenViTri = item.Object.TenViTri,
                SoLuong = item.Object.SoLuong,
                TrangThai = item.Object.TrangThai,
                MoTa = item.Object.MoTa,
            }).ToList();
        }

        // Cập nhật vị trí theo Id
        public async Task UpdateViTri(string id, ViTri vt)
        {
            await firebase
                .Child("ViTri")
                .Child(id)
                .PutAsync(vt);
        }

        // Xóa vị trí theo Id
        public async Task DeleteViTri(string id)
        {
            await firebase
                .Child("ViTri")
                .Child(id)
                .DeleteAsync();
        }
        // form xet duyet 


        // Lấy tất cả xét duyệt


        public async Task AddXetDuyet(XetDuyet xd)
        {
            await firebase.Child("XetDuyet").PostAsync(xd);
        }

        public async Task<List<XetDuyet>> GetAllXetDuyet()
        {
            var data = await firebase.Child("XetDuyet").OnceAsync<XetDuyet>();
            return data.Select(x => new XetDuyet
            {
                Id = x.Key,
                UngVienId = x.Object.UngVienId,
                ViTriId = x.Object.ViTriId,
                TrangThai = x.Object.TrangThai,
                GhiChu = x.Object.GhiChu
            }).ToList();
        }

        // Thêm các phương thức cho FormBaoCao

        // Thêm báo cáo mới
        public async Task AddBaoCao(BaoCao bc)
        {
            await firebase.Child("BaoCao").PostAsync(bc);
        }

        // Lấy danh sách tất cả báo cáo
        public async Task<List<BaoCao>> GetAllBaoCao()
        {
            var data = await firebase.Child("BaoCao").OnceAsync<BaoCao>();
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

        // Cập nhật báo cáo theo Id
        public async Task UpdateBaoCao(string id, BaoCao bc)
        {
            await firebase.Child("BaoCao").Child(id).PutAsync(bc);
        }

        // Xóa báo cáo theo Id
        public async Task DeleteBaoCao(string id)
        {
            await firebase.Child("BaoCao").Child(id).DeleteAsync();
        }
    }
}