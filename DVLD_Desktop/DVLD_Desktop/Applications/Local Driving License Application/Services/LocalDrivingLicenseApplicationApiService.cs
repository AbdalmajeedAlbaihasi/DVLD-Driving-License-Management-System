
using DVLD_Desktop_Net8.Services;
using DVLDShared.DTOs;
using DVLDShared.DTOs.LocalDrivingLicenseApplications;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Local_Driving_License_Application.Services
{
    public class LocalDrivingLicenseApplicationApiService : BaseApiService
    {
        public string LastError { get; private set; } = string.Empty;

        public async Task<List<LocalDrivingLicenseApplicationListDTO>?>
            GetAllLocalDrivingLicenseApplication()
        {
            return await GetAsync<List<LocalDrivingLicenseApplicationListDTO>>(
                "LocalDrivingLicenseApplication/All");
        }

        public async Task<GetOneLocalDrivingLicenseApplicationDTO?>
            GetOneLocalDrivingLicenseApplicationsAsync(int id)
        {
            if (id <= 0)
                return null;

            return await GetAsync<GetOneLocalDrivingLicenseApplicationDTO>(
                $"LocalDrivingLicenseApplication/{id}");
        }

        public async Task<LocalDrivingLicenseApplicationInfoDTO?>
            GetLocalDrivingLicenseApplicationInfoByIDAsync(int id)
        {
            if (id <= 0)
                return null;

            return await GetAsync<LocalDrivingLicenseApplicationInfoDTO>(
                $"LocalDrivingLicenseApplication/info/{id}");
        }

        public async Task<SuccessMessageResponseDTO?>
            UpdateLocalDrivingLicenseApplicationStatus(
                int id,
                UpdateStatusDTO dto)
        {
            return await SendJsonAsync<SuccessMessageResponseDTO>(
                HttpMethod.Put,
                "LocalDrivingLicenseApplication/UpdateStatus",
                dto);
        }

        public async Task<SuccessMessageResponseIdDTO?>
            AddNewLocalDrivingLicenseApplicationAsync(
                AddNewLocalDrivingLicenseApplicationDTO dto)
        {
            return await SendJsonAsync<SuccessMessageResponseIdDTO>(
                HttpMethod.Post,
                "LocalDrivingLicenseApplication/Add",
                dto);
        }

        public async Task<SuccessMessageResponseDTO?>
            UpdateLocalDrivingLicenseApplicationAsync(
                UpdateLocalDrivingLicenseApplicationDTO dto)
        {
            return await SendJsonAsync<SuccessMessageResponseDTO>(
                HttpMethod.Put,
                "LocalDrivingLicenseApplication/Update",
                dto);
        }

        public async Task<bool> DeleteLocalDrivingLicenseApplicationAsync(
            int localDrivingLicenseApplicationID)
        {
            if (localDrivingLicenseApplicationID <= 0)
            {
                LastError = "Invalid application ID.";
                return false;
            }

            LastError = string.Empty;

            try
            {
                using var response = await client.DeleteAsync(
                    $"LocalDrivingLicenseApplication/{localDrivingLicenseApplicationID}");

                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ParseAndSetLastError(body);
                    return false;
                }

                var result = JsonConvert.DeserializeObject
                    <SuccessMessageResponseDTO>(body);

                if (result == null || !result.Success)
                {
                    LastError = result?.Message ?? "Delete failed.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LastError = $"Server connection failed: {ex.Message}";
                return false;
            }
        }

        private async Task<T?> SendJsonAsync<T>(
            HttpMethod method,
            string url,
            object dto)
        {
            LastError = string.Empty;

            try
            {
                string json = JsonConvert.SerializeObject(dto);

                using var request = new HttpRequestMessage(method, url);

                request.Content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                using var response = await client.SendAsync(request);

                string body = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(body))
                {
                    LastError = "Empty server response.";
                    return default;
                }

                T? result = JsonConvert.DeserializeObject<T>(body);

                if (!response.IsSuccessStatusCode)
                    ParseAndSetLastError(body);

                return result;
            }
            catch (Exception ex)
            {
                LastError = $"Server connection failed: {ex.Message}";
                return default;
            }
        }

        private void ParseAndSetLastError(string body)
        {
            try
            {
                var json = JObject.Parse(body);

                string? message =
                    json["Message"]?.ToString() ??
                    json["message"]?.ToString() ??
                    json["Error"]?.ToString() ??
                    json["error"]?.ToString();

                if (!string.IsNullOrWhiteSpace(message))
                {
                    LastError = message;
                    return;
                }

                if (json["errors"] is JObject errors)
                {
                    var messages = new List<string>();

                    foreach (var property in errors.Properties())
                    {
                        if (property.Value is JArray array)
                        {
                            foreach (var item in array)
                                messages.Add(item.ToString());
                        }
                        else
                        {
                            messages.Add(property.Value.ToString());
                        }
                    }

                    LastError = string.Join(Environment.NewLine, messages);
                    return;
                }

                LastError = json["title"]?.ToString() ?? body;
            }
            catch
            {
                LastError = body;
            }
        }
    }
}
