using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WinForm_CK.Models;

namespace WinForm_CK
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ApiService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true // Bỏ qua lỗi SSL
            };
            _httpClient = new HttpClient(handler);
            _baseUrl = "http://localhost:5070/api";
        }

        // UngVien Methods
        public async Task<List<UngVien>> GetAllUngVien()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/UngVien");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<UngVien>>(content);
        }

        public async Task AddUngVien(UngVien uv)
        {
            var json = JsonConvert.SerializeObject(uv);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/UngVien", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateUngVien(string id, UngVien uv)
        {
            var json = JsonConvert.SerializeObject(uv);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/UngVien/{id}", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteUngVien(string id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/UngVien/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<int> CountDaTuyenByViTri(string tenViTri)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/UngVien/count-da-tuyen/{tenViTri}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<int>(content);
        }

        // ViTri Methods
        public async Task<List<ViTri>> GetAllViTri()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/ViTri");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ViTri>>(content);
        }

        public async Task AddViTri(ViTri vt)
        {
            var json = JsonConvert.SerializeObject(vt);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/ViTri", content);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            var createdViTri = JsonConvert.DeserializeObject<ViTri>(responseContent);
            vt.Id = createdViTri.Id; // Cập nhật Id từ response
        }

        public async Task UpdateViTri(string id, ViTri vt)
        {
            var json = JsonConvert.SerializeObject(vt);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/ViTri/{id}", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteViTri(string id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/ViTri/{id}");
            response.EnsureSuccessStatusCode();
        }

        // BaoCao Methods
        public async Task<List<BaoCao>> GetAllBaoCao()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/BaoCao");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<BaoCao>>(content);
        }

        public async Task AddBaoCao(BaoCao bc)
        {
            var json = JsonConvert.SerializeObject(bc);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/BaoCao", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateBaoCao(string id, BaoCao bc)
        {
            var json = JsonConvert.SerializeObject(bc);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/BaoCao/{id}", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteBaoCao(string id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/BaoCao/{id}");
            response.EnsureSuccessStatusCode();
        }

        // XetDuyet Methods
        public async Task<List<XetDuyet>> GetAllXetDuyet()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/XetDuyet");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<XetDuyet>>(content);
        }

        public async Task AddXetDuyet(XetDuyet xd)
        {
            var json = JsonConvert.SerializeObject(xd);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/XetDuyet", content);
            response.EnsureSuccessStatusCode();
        }

        // Đăng nhập, đăng ký 
        // Kiểm tra email trùng lặp
        public async Task<bool> KiemTraEmailTonTai(string email)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/NguoiDung/check-email?email={Uri.EscapeDataString(email)}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<bool>(content);
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task DangKy(NguoiDung nguoiDung)
        {
            var json = JsonConvert.SerializeObject(nguoiDung);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/NguoiDung", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Đăng ký thất bại: {errorContent}");
            }
        }

        public async Task<NguoiDung> DangNhap(string email, string matKhau)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/NguoiDung/login?email={email}&matKhau={matKhau}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<NguoiDung>(content);
        }

    }
}