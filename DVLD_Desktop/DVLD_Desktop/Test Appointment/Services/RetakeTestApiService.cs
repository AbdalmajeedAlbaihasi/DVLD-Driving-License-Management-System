
using DVLD_Desktop_Net8.Services;
using DVLDShared.DTOs.TestAppointment;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace DVLD_Desktop_Net8.Test.Service
{
    public class RetakeTestApiService : BaseApiService
    {
        public string LastError { get; private set; } = string.Empty;

        public async Task<RetakeTestAppointmentDTO?>
            GetRetakeTestAppointmentByIDAsync(int id)
        {
            return await GetAsync<RetakeTestAppointmentDTO>(
                $"RetakeTest/{id}");
        }

        public async Task<RetakeTestAppointmentDTO?>
            AddNewRetakeTestAppointmentAsync(
                AddRetakeTestAppointmentDTO dto)
        {
            try
            {
                string json = JsonConvert.SerializeObject(dto);

                using var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                var response = await client.PostAsync(
                    "RetakeTest",
                    content);

                string responseBody =
                    await response.Content.ReadAsStringAsync();

                var result =
                    JsonConvert.DeserializeObject<RetakeTestAppointmentDTO>(
                        responseBody);

                if (!response.IsSuccessStatusCode)
                {
                    ParseAndSetLastError(responseBody);
                    return result;
                }

                LastError = string.Empty;

                return result;
            }
            catch (Exception ex)
            {
                LastError = "Server connection failed: " + ex.Message;
                return null;
            }
        }

        private void ParseAndSetLastError(string responseBody)
        {
            try
            {
                var obj = JObject.Parse(responseBody);

                LastError =
                    obj["message"]?.ToString() ??
                    obj["Message"]?.ToString() ??
                    obj["title"]?.ToString() ??
                    responseBody;
            }
            catch
            {
                LastError = responseBody;
            }
        }
    }
}
