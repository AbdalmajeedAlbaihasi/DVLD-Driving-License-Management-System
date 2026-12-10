
using DVLDShared.DTOs;
using DVLDShared.DTOs.LocalDrivingLicenseApplications;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Local_Driving_License_Application.Services
{
    public class LocalDrivingLicenseApplicationService
    {
        private readonly LocalDrivingLicenseApplicationApiService _api;

        public LocalDrivingLicenseApplicationService()
        {
            _api = new LocalDrivingLicenseApplicationApiService();
        }

        public string LastError => _api.LastError;

        public async Task<List<LocalDrivingLicenseApplicationListDTO>?>
            GetAllLocalDrivingLicenseApplication()
        {
            return await _api.GetAllLocalDrivingLicenseApplication();
        }

        public async Task<GetOneLocalDrivingLicenseApplicationDTO?>
            GetOneLocalDrivingLicenseApplicationsAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _api.GetOneLocalDrivingLicenseApplicationsAsync(id);
        }

        public async Task<LocalDrivingLicenseApplicationInfoDTO?>
            GetLocalDrivingLicenseApplicationInfoByIDAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _api
                .GetLocalDrivingLicenseApplicationInfoByIDAsync(id);
        }

        public async Task<SuccessMessageResponseIdDTO?>
            AddNewLocalDrivingLicenseApplicationAsync(
                AddNewLocalDrivingLicenseApplicationDTO dto)
        {
            return await _api
                .AddNewLocalDrivingLicenseApplicationAsync(dto);
        }

        public async Task<SuccessMessageResponseDTO?>
            UpdateLocalDrivingLicenseApplicationAsync(
                UpdateLocalDrivingLicenseApplicationDTO dto)
        {
            if (dto.LocalDrivingLicenseApplicationID <= 0 ||
                dto.LicenseClassID <= 0)
                return null;

            return await _api
                .UpdateLocalDrivingLicenseApplicationAsync(dto);
        }

        public async Task<SuccessMessageResponseDTO?>
            UpdateLocalDrivingLicenseApplicationStatus(
                int id,
                UpdateStatusDTO dto)
        {
            if (id <= 0)
                return null;

            return await _api
                .UpdateLocalDrivingLicenseApplicationStatus(id, dto);
        }

        public async Task<bool> DeleteLocalDrivingLicenseApplicationAsync(
            int localDrivingLicenseApplicationID)
        {
            if (localDrivingLicenseApplicationID <= 0)
                return false;

            return await _api
                .DeleteLocalDrivingLicenseApplicationAsync(
                    localDrivingLicenseApplicationID);
        }
    }
}
