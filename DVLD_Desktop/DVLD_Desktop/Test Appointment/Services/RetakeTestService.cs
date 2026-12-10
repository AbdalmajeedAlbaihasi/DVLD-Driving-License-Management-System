
using DVLDShared.DTOs.TestAppointment;

namespace DVLD_Desktop_Net8.Test.Service
{
    public class RetakeTestService
    {
        private readonly RetakeTestApiService _api;

        public RetakeTestService()
        {
            _api = new RetakeTestApiService();
        }

        public string LastError => _api.LastError;

        public async Task<RetakeTestAppointmentDTO?>
            GetRetakeTestAppointmentByIDAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _api.GetRetakeTestAppointmentByIDAsync(id);
        }

        public async Task<RetakeTestAppointmentDTO?>
            AddNewRetakeTestAppointmentAsync(
                AddRetakeTestAppointmentDTO dto)
        {
            if (dto == null ||
                dto.TestTypeId < 1 ||
                dto.TestTypeId > 3 ||
                dto.LocalDrivingLicenseApplicationId <= 0 ||
                dto.CreatedByUserId <= 0)
                return null;

            return await _api.AddNewRetakeTestAppointmentAsync(dto);
        }
    }
}
