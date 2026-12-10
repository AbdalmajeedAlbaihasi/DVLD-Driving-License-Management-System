
using DVLD_Desktop_Net8.Services;
using DVLDShared.DTOs.LicenseReplacement;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Applications.ReplaceLostOrDamagedLicense.Services
{
    public class LicenseReplacementApiService : BaseApiService
    {
        public string LastError { get; private set; } = string.Empty;

        public async Task<ReplaceLicensePreviewDTO?> GetReplacementPreviewAsync(int oldLicenseID, byte issueReason)
        {
            LastError = string.Empty;

            if (oldLicenseID <= 0 || (issueReason != 3 && issueReason != 4))
            {
                LastError = "Invalid license ID or replacement reason.";
                return null;
            }

            try
            {
                using var response = await client.GetAsync($"License/replacement-preview/{oldLicenseID}/{issueReason}");
                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    LastError = ExtractError(body, response.ReasonPhrase);
                    return null;
                }

                var result = JsonConvert.DeserializeObject<ReplaceLicensePreviewDTO>(body);

                if (result == null)
                    LastError = "The server returned an empty replacement preview.";

                return result;
            }
            catch (Exception ex)
            {
                LastError = $"Connection error: {ex.Message}";
                return null;
            }
        }

        public async Task<ReplaceLicenseResultDTO?> ReplaceLicenseAsync(ReplaceLicenseDTO dto)
        {
            LastError = string.Empty;

            try
            {
                string json = JsonConvert.SerializeObject(dto);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var response = await client.PostAsync("License/replace", content);
                string body = await response.Content.ReadAsStringAsync();

                ReplaceLicenseResultDTO? result = null;

                if (!string.IsNullOrWhiteSpace(body))
                {
                    try
                    {
                        result = JsonConvert.DeserializeObject<ReplaceLicenseResultDTO>(body);
                    }
                    catch (JsonException)
                    {
                        LastError = ExtractError(body, response.ReasonPhrase);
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

        private static string ExtractError(string body, string? fallback)
        {
            if (string.IsNullOrWhiteSpace(body))
                return fallback ?? "Unknown server error.";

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
