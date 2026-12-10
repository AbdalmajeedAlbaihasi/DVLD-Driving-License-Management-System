
using DVLD_Desktop_Net8.Services;
using DVLDShared.DTOs;
using DVLDShared.DTOs.Drivers;
using DVLDShared.DTOs.Licenses;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.License.Services
{
    public class LicenseApiService : BaseApiService
    {
        public string LastError { get; private set; } = string.Empty;

        public async Task<SuccessMessageResponseIdDTO?> IssueLicenseForTheFirstTimeAsync(IssueFirstTimeLicenseDTO dto)
        {
            LastError = string.Empty;

            try
            {
                string json = JsonConvert.SerializeObject(dto);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var response = await client.PostAsync("License/first-time", content);
                string body = await response.Content.ReadAsStringAsync();

                SuccessMessageResponseIdDTO? result = null;

                if (!string.IsNullOrWhiteSpace(body))
                {
                    try
                    {
                        result = JsonConvert.DeserializeObject<SuccessMessageResponseIdDTO>(body);
                    }
                    catch (JsonException)
                    {
                        LastError = body;
                    }
                }

                if (!response.IsSuccessStatusCode || result?.Success != true)
                {
                    LastError = !string.IsNullOrWhiteSpace(result?.Message)
                        ? result.Message
                        : ExtractError(body, response.ReasonPhrase);
                }

                return result;
            }
            catch (Exception ex)
            {
                LastError = $"Connection error: {ex.Message}";
                return null;
            }
        }

        public async Task<LicenseInfoDTO?> GetLicenseInfoByIDAsync(int licenseID)
        {
            if (licenseID <= 0) return null;
            return await GetAsync<LicenseInfoDTO>($"License/{licenseID}");
        }

        public async Task<LicenseInfoDTO?> GetLicenseInfoByApplicationIDAsync(int applicationID)
        {
            if (applicationID <= 0) return null;
            return await GetAsync<LicenseInfoDTO>($"License/application/{applicationID}");
        }

        public async Task<DriverInfoDTO?> GetDriverInfoByIDAsync(int driverID)
        {
            if (driverID <= 0) return null;
            return await GetAsync<DriverInfoDTO>($"Driver/{driverID}");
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
                    LastError = ExtractError(body, response.ReasonPhrase);
                    return null;
                }

                if (bool.TryParse(body.Trim(), out bool isDetained)) return isDetained;

                LastError = "Invalid detained-license response.";
                return null;
            }
            catch (Exception ex)
            {
                LastError = $"Connection error: {ex.Message}";
                return null;
            }
        }

        private static string ExtractError(string body, string? fallback)
        {
            if (string.IsNullOrWhiteSpace(body)) return fallback ?? "Unknown server error.";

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
                return body;
            }
        }
    }
}
