
using DVLD_Desktop_Net8.Services;
using DVLDShared.DTOs;
using DVLDShared.DTOs.Tests;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace DVLD_Desktop_Net8.Test.Services
{
    public class TestApiService : BaseApiService
    {
        public string LastError { get; private set; } = string.Empty;

        public async Task<TestDTO?> GetTestByIdAsync(int id)
        {
            return await GetAsync<TestDTO>($"Test/{id}");
        }

        public async Task<TestDTO?> GetLastTestAsync(
            int personId, int licenseClassId, int testTypeId)
        {
            return await GetAsync<TestDTO>(
                $"Test/last/person/{personId}/license-class/{licenseClassId}/test-type/{testTypeId}");
        }

        public async Task<List<TestDTO>?> GetAllTestsAsync()
        {
            return await GetAsync<List<TestDTO>>("Test");
        }

        public async Task<byte> GetPassedTestCountAsync(int localDrivingId)
        {
            return await GetAsync<byte>(
                $"Test/passed-count/{localDrivingId}");
        }

        public async Task<bool> PassedAllTestsAsync(int localDrivingId)
        {
            return await GetAsync<bool>(
                $"Test/passed-all/{localDrivingId}");
        }

        public async Task<SuccessMessageResponseIdDTO?>
            AddNewTestAsync(AddNewTestDTO dto)
        {
            try
            {
                string json = JsonConvert.SerializeObject(dto);

                using var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                using var response = await client.PostAsync(
                    "Test",
                    content);

                string responseBody =
                    await response.Content.ReadAsStringAsync();

                var result =
                    JsonConvert.DeserializeObject<SuccessMessageResponseIdDTO>(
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

        public async Task<SuccessMessageResponseIdDTO?>
            UpdateTestAsync(UpdateTestDTO dto)
        {
            try
            {
                string json = JsonConvert.SerializeObject(dto);

                using var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                using var response = await client.PutAsync(
                    "Test",
                    content);

                string responseBody =
                    await response.Content.ReadAsStringAsync();

                var result =
                    JsonConvert.DeserializeObject<SuccessMessageResponseIdDTO>(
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
