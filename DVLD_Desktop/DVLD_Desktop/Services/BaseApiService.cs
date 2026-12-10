using System.Threading;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Services
{
    public class BaseApiService
    {
        // إعدادات السيرفر المحلي للتطوير
        protected static readonly HttpClient client = new HttpClient(new JwtResponseHandler())
        {
            BaseAddress = new Uri("https://localhost:7141/api/")
        };

        private static int _sessionExpiredRaised;

        public static event Action? SessionExpired;

        internal static void NotifyUnauthorized(string token)
        {
            if (client.DefaultRequestHeaders.Authorization?.Parameter != token)
            {
                return;
            }

            if (Interlocked.Exchange(ref _sessionExpiredRaised, 1) != 0)
            {
                return;
            }

            SessionExpired?.Invoke();
        }

        protected async Task<T?> GetAsync<T>(string url)
        {
            try
            {
                var res = await client.GetAsync(url);
                var responseBody = await res.Content.ReadAsStringAsync();

                if (res.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<T>(responseBody);
                }

                if (res.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return default;
                }

                if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return default;
                }

                MessageBox.Show(
                    $"The server could not process the request.\n\nStatus Code: {(int)res.StatusCode} ({res.StatusCode})\n\nDetails: {responseBody}",
                    "API Request Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return default;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to communicate with the server. Please check your connection and try again.\n\nDetails: {ex.Message}",
                    "Server Connection Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return default;
            }
        }

        protected async Task<bool> PostAsync<T>(string url, T data)
        {
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await client.PostAsync(url, content);
            return res.IsSuccessStatusCode;
        }

        protected async Task<bool> PutAsync<T>(string url, T data)
        {
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await client.PutAsync(url, content);
            return res.IsSuccessStatusCode;
        }

        protected async Task<bool> DeleteAsync(string url)
        {
            var res = await client.DeleteAsync(url);
            return res.IsSuccessStatusCode;
        }


        public static void ClearToken()
        {
            client.DefaultRequestHeaders.Authorization = null;
        }

        public static void SetToken(string token)
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            Interlocked.Exchange(ref _sessionExpiredRaised, 0);
        }

    }
}
