
using DVLD_Desktop_Net8.Services;
using DVLDShared.DTOs;
using DVLDShared.DTOs.DetainedLicenses;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.License.Detain_License.Services
{
    public class DetainedLicenseApiService : BaseApiService
    {
        public string LastError { get; private set; } = string.Empty;

        public Task<List<DetainedLicenseDTO>?> GetAllAsync()
        {
            return ReadAsync<List<DetainedLicenseDTO>>("DetainedLicense/all");
        }

        public Task<DetainedLicenseDTO?> GetByIDAsync(int detainID)
        {
            return detainID > 0
                ? ReadAsync<DetainedLicenseDTO>($"DetainedLicense/{detainID}")
                : Task.FromResult<DetainedLicenseDTO?>(null);
        }

        public Task<DetainedLicenseDTO?> GetLastByLicenseIDAsync(int licenseID)
        {
            return licenseID > 0
                ? ReadAsync<DetainedLicenseDTO>($"DetainedLicense/license/{licenseID}/last")
                : Task.FromResult<DetainedLicenseDTO?>(null);
        }

        public async Task<bool?> IsLicenseDetainedAsync(int licenseID)
        {
            LastError = string.Empty;
            if (licenseID <= 0) return null;

            try
            {
                using var response = await client.GetAsync($"DetainedLicense/license/{licenseID}/is-detained");
                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    LastError = ExtractError(body);
                    return null;
                }

                if (bool.TryParse(body.Trim().Trim('"'), out bool isDetained))
                    return isDetained;

                LastError = "Invalid detention status returned by the server.";
                return null;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return null;
            }
        }

        public Task<ReleaseDetainedLicensePreviewDTO?> GetReleasePreviewAsync(int detainID)
        {
            return detainID > 0
                ? ReadAsync<ReleaseDetainedLicensePreviewDTO>($"DetainedLicense/release-preview/{detainID}")
                : Task.FromResult<ReleaseDetainedLicensePreviewDTO?>(null);
        }

        public Task<SuccessMessageResponseIdDTO?> DetainAsync(DetainLicenseDTO dto)
        {
            return SendAsync<SuccessMessageResponseIdDTO>("DetainedLicense/detain", dto);
        }

        public Task<ReleaseDetainedLicenseResultDTO?> ReleaseAsync(ReleaseDetainedLicenseDTO dto)
        {
            return SendAsync<ReleaseDetainedLicenseResultDTO>("DetainedLicense/release", dto);
        }

        private async Task<T?> ReadAsync<T>(string url) where T : class
        {
            LastError = string.Empty;

            try
            {
                using var response = await client.GetAsync(url);
                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    LastError = ExtractError(body);
                    return null;
                }

                if (string.IsNullOrWhiteSpace(body))
                {
                    LastError = "Empty response from server.";
                    return null;
                }

                return JsonConvert.DeserializeObject<T>(body);
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return null;
            }
        }

        private async Task<T?> SendAsync<T>(string url, object dto) where T : class
        {
            LastError = string.Empty;

            try
            {
                string json = JsonConvert.SerializeObject(dto);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var response = await client.PostAsync(url, content);
                string body = await response.Content.ReadAsStringAsync();

                T? result = null;

                if (!string.IsNullOrWhiteSpace(body))
                {
                    try
                    {
                        result = JsonConvert.DeserializeObject<T>(body);
                    }
                    catch (JsonException)
                    {
                        LastError = ExtractError(body);
                    }
                }

                if (!response.IsSuccessStatusCode)
                    LastError = ExtractError(body);

                return result;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return null;
            }
        }

        private static string ExtractError(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return "No response from server.";

            try
            {
                var json = JObject.Parse(body);

                return json["message"]?.ToString()
                    ?? json["Message"]?.ToString()
                    ?? json["title"]?.ToString()
                    ?? json["error"]?.ToString()
                    ?? body;
            }
            catch
            {
                return body.Trim('"');
            }
        }
    }
}
