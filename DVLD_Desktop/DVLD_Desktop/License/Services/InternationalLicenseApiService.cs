
using DVLD_Desktop_Net8.Services;
using DVLDShared.DTOs;
using DVLDShared.DTOs.InternationalLicenses;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Applications.International_License.Services
{
    public class InternationalLicenseApiService : BaseApiService
    {
        public string LastError { get; private set; } = string.Empty;

        public async Task<List<InternationalLicenseDTO>?> GetAllAsync()
        {
            return await GetAsync<List<InternationalLicenseDTO>>("InternationalLicense/all");
        }

        public async Task<InternationalLicenseDTO?> GetByIDAsync(int id)
        {
            if (id <= 0) return null;
            return await GetAsync<InternationalLicenseDTO>($"InternationalLicense/{id}");
        }

        public async Task<int> GetActiveLicenseIDByDriverIDAsync(int driverID)
        {
            LastError = string.Empty;
            if (driverID <= 0) return -2;

            try
            {
                using var response = await client.GetAsync($"InternationalLicense/active/driver/{driverID}");

                if (response.StatusCode == HttpStatusCode.NotFound) return -1;

                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    LastError = ExtractError(body);
                    return -2;
                }

                if (int.TryParse(body.Trim(), out int licenseID) && licenseID > 0)
                    return licenseID;

                LastError = "Invalid response from the server.";
                return -2;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return -2;
            }
        }

        public async Task<SuccessMessageResponseIdDTO?> IssueAsync(IssueInternationalLicenseDTO dto)
        {
            LastError = string.Empty;

            try
            {
                string json = JsonConvert.SerializeObject(dto);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var response = await client.PostAsync("InternationalLicense/issue", content);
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
                        LastError = ExtractError(body);
                    }
                }

                if (!response.IsSuccessStatusCode || result?.Success != true)
                    LastError = result?.Message ?? ExtractError(body);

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
                return body;
            }
        }
    }
}
