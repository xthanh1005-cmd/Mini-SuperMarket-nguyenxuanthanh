using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token, UserId, Username, Họ tên & Vai trò)
    // Dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        // Lưu trữ JWT Token sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu trữ UserId người dùng đang đăng nhập
        public static int CurrentUserId { get; set; }

        // Lưu trữ tên đăng nhập người dùng
        public static string CurrentUsername { get; set; } = string.Empty;

        // Lưu trữ họ tên hiển thị
        public static string CurrentFullName { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier / Warehouse)
        public static string CurrentRole { get; set; } = string.Empty;

        // Kiểm tra trạng thái đăng nhập
        public static bool IsLoggedIn =>
            !string.IsNullOrWhiteSpace(JwtToken);

        // Kiểm tra quyền Admin
        public static bool IsAdmin =>
            string.Equals(CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);

        // Kiểm tra quyền Cashier
        public static bool IsCashier =>
            string.Equals(CurrentRole, "Cashier", StringComparison.OrdinalIgnoreCase);

        // Kiểm tra quyền Warehouse
        public static bool IsWarehouse =>
            string.Equals(CurrentRole, "Warehouse", StringComparison.OrdinalIgnoreCase);

        // Xóa thông tin phiên làm việc khi đăng xuất
        public static void Logout()
        {
            JwtToken = string.Empty;
            CurrentUserId = 0;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            CurrentRole = string.Empty;
            ApiClientService.ClearAuthorizationHeader();
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và lấy dữ liệu
    public static class ApiClientService
    {
        // Khởi tạo HttpClient dùng chung
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7128/api/")
        };

        // Thuộc tính công khai để các Form con gọi API trực tiếp kèm JWT Bearer Token
        public static HttpClient Client => _client;

        // Gắn Bearer Token mặc định lên HttpClient
        public static void SetAuthorizationHeader(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _client.DefaultRequestHeaders.Authorization = null;
            }
            else
            {
                _client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // Xóa Bearer Token khi đăng xuất
        public static void ClearAuthorizationHeader()
        {
            _client.DefaultRequestHeaders.Authorization = null;
        }

        // Hàm gọi API đăng nhập và lấy Token
        public static async Task<bool> LoginAsync(
            string username,
            string password)
        {
            try
            {
                var loginObj = new
                {
                    Username = username,
                    Password = password
                };

                var response = await _client.PostAsJsonAsync(
                    "auth/login",
                    loginObj
                );

                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }

                var jsonString = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(jsonString);
                JsonElement root = doc.RootElement;

                // Lưu JWT Token
                SessionManager.JwtToken =
                    root.TryGetProperty("token", out var tokenProp)
                        ? tokenProp.GetString() ?? string.Empty
                        : string.Empty;

                // Lưu Role
                SessionManager.CurrentRole =
                    root.TryGetProperty("role", out var roleProp)
                        ? roleProp.GetString() ?? string.Empty
                        : string.Empty;

                // Lưu UserId (nếu có)
                SessionManager.CurrentUserId =
                    root.TryGetProperty("userId", out var idProp) && idProp.TryGetInt32(out int userId)
                        ? userId
                        : 0;

                // Lưu Username
                SessionManager.CurrentUsername =
                    root.TryGetProperty("username", out var usernameProp)
                        ? usernameProp.GetString() ?? username.Trim()
                        : username.Trim();

                // Lưu FullName (nếu có)
                SessionManager.CurrentFullName =
                    root.TryGetProperty("fullName", out var nameProp)
                        ? nameProp.GetString() ?? string.Empty
                        : string.Empty;

                // Gắn JWT Bearer Token mặc định vào HttpClient dùng chung
                SetAuthorizationHeader(SessionManager.JwtToken);

                return SessionManager.IsLoggedIn;
            }
            catch (Exception)
            {
                SessionManager.Logout();
                throw;
            }
        }

        // Hàm gọi API GET có đính kèm Bearer Token
        public static async Task<string> GetDataWithTokenAsync(
            string endpoint)
        {
            if (!SessionManager.IsLoggedIn)
            {
                throw new Exception(
                    "Bạn chưa đăng nhập hoặc chưa có Token!"
                );
            }

            // Tạo request và gắn Bearer Token
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                endpoint
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken
                );

            var response = await _client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                SessionManager.Logout();

                throw new Exception(
                    "Phiên làm việc hết hạn hoặc chưa đăng nhập!"
                );
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new Exception(
                    "Bạn không có quyền truy cập chức năng này!"
                );
            }

            throw new Exception(
                $"Lỗi khi gọi dữ liệu từ Server. HTTP {(int)response.StatusCode}"
            );
        }
    }
}
