using DVLDDataAccess.Entities;
using DVLDShared.DTOs.Applications;
using DVLDShared.DTOs.LicenseClass;
using DVLDShared.DTOs.LocalDrivingLicenseApplications;
using DVLDShared.DTOs.People;
using DVLDShared.DTOs.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccess
{
    public class clsLocalDrivingLicenseApplicationDataAccess
    {
        private readonly DVLDContext _context;
        public clsLocalDrivingLicenseApplicationDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<List<LocalDrivingLicenseApplicationListDTO>> GetAllLocalDrivingLicenseApplicationsAsync()
        {
            try
            {
                var LocalDrivingLicenseApplicationsList =
                    await _context.LocalDrivingLicenseApplications
                    .AsNoTracking()
                    .Select(x => new LocalDrivingLicenseApplicationListDTO
                    (
                        x.LocalDrivingLicenseApplicationId,

                        x.LicenseClass.ClassName,

                        x.Application.ApplicantPerson.NationalNo,
                        x.Application.ApplicantPerson.FirstName + " " +
                        x.Application.ApplicantPerson.SecondName + " " +
                        (x.Application.ApplicantPerson.ThirdName ?? "") + " " +
                        x.Application.ApplicantPerson.LastName,

                        x.Application.ApplicationDate,

                        x.TestAppointments
                            .SelectMany(ta => ta.Tests)
                            .Count(t => t.TestResult == true),

                        x.Application.ApplicationStatus == 1 ? "New" :
                        x.Application.ApplicationStatus == 2 ? "Cancelled" :
                        x.Application.ApplicationStatus == 3 ? "Completed" :
                        "Unknown"
                    ))
                    .ToListAsync();

                return LocalDrivingLicenseApplicationsList;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"An error occurred while retrieving local driving license applications: {ex.Message}"
                );

                return new List<LocalDrivingLicenseApplicationListDTO>();
            }
        }

        public async Task<GetOneLocalDrivingLicenseApplicationDTO?> GetOneLocalDrivingLicenseApplicationsAsync(int id)
        {
            try
            {
                return await _context.LocalDrivingLicenseApplications
                    .AsNoTracking()
                    .Where(l => l.LocalDrivingLicenseApplicationId == id)
                    .Select(x => new GetOneLocalDrivingLicenseApplicationDTO
                    (
                        x.LocalDrivingLicenseApplicationId,

                        x.LicenseClass.ClassName,

                        x.TestAppointments
                            .SelectMany(ta => ta.Tests)
                            .Count(t => t.TestResult == true)

                    ))
                    .FirstOrDefaultAsync();

            }


            catch (Exception ex)
            {
                Console.WriteLine(
                    $"An error occurred while retrieving local driving license applications: {ex.Message}"
                );

                return null;
            }
        }

        public async Task<LocalDrivingLicenseApplicationInfoDTO?> GetLocalDrivingLicenseApplicationInfoByIDAsync(
                int localDrivingLicenseApplicationID)
        {
            try
            {
                return await _context.LocalDrivingLicenseApplications
                    .AsNoTracking()
                    .Where(a =>
                        a.LocalDrivingLicenseApplicationId ==
                        localDrivingLicenseApplicationID)
                    .Select(a => new LocalDrivingLicenseApplicationInfoDTO
                    {
                        ApplicationID = a.ApplicationId,
                        LicenseClassID = a.LicenseClassId
                    })
                    .FirstOrDefaultAsync();
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> UpdateLocalDrivingLicenseApplicationStatusAsync(
            UpdateStatusDTO updateStatusDTO)
        {
            if (updateStatusDTO == null ||
                updateStatusDTO.ApplicationId <= 0 ||
                updateStatusDTO.NewStatus != 2)
                return false;

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        System.Data.IsolationLevel.Serializable);

                var localApplication =
                    await _context.LocalDrivingLicenseApplications
                        .Include(a => a.Application)
                        .FirstOrDefaultAsync(a =>
                            a.LocalDrivingLicenseApplicationId ==
                            updateStatusDTO.ApplicationId);

                if (localApplication == null)
                    return false;

                if (localApplication.Application.ApplicationStatus != 1)
                    return false;

                bool licenseIssued = await _context.Licenses
                    .AnyAsync(l =>
                        l.ApplicationId == localApplication.ApplicationId);

                if (licenseIssued)
                    return false;

                localApplication.Application.ApplicationStatus = 2;
                localApplication.Application.LastStatusDate = DateTime.Now;

                int rowsAffected = await _context.SaveChangesAsync();

                if (rowsAffected <= 0)
                    return false;

                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }


        public async Task<int> AddNewLocalDrivingLicenseApplicationAsync(AddNewLocalDrivingLicenseApplicationDTO applicationDTO)
        {
            try
            {
                var newApplication = new Application
                {
                    ApplicantPersonId = applicationDTO.PersonID,
                    ApplicationDate = applicationDTO.ApplicationDate,
                    ApplicationTypeId = 1,
                    ApplicationStatus = 1,
                    LastStatusDate = applicationDTO.ApplicationDate,
                    PaidFees = applicationDTO.ApplicationsFees,
                    CreatedByUserId = applicationDTO.CreatedBy
                };

                var newLocalDrivingLicenseApplication =
                    new LocalDrivingLicenseApplication
                    {
                        LicenseClassId = applicationDTO.LisansClassID,

                        Application = newApplication
                    };

                _context.LocalDrivingLicenseApplications
                    .Add(newLocalDrivingLicenseApplication);

                await _context.SaveChangesAsync();

                return newLocalDrivingLicenseApplication
                    .LocalDrivingLicenseApplicationId;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"An error occurred while adding a new application: {ex.Message}");

                return -1;
            }
        }

        public async Task<bool> HasActiveApplicationWithSameLicenseClassAsync(int ApplicantPersonID,int LicenseClassID)
        {
            try
            {
                return await _context.LocalDrivingLicenseApplications
                    .AnyAsync(app =>
                        app.Application.ApplicantPersonId == ApplicantPersonID &&
                        app.LicenseClassId == LicenseClassID &&
                        app.Application.ApplicationStatus == 1);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"An error occurred while checking for existing license applications: {ex.Message}");

                return false;
            }
        }



        public async Task<(bool Success, string Message)>
            UpdateLocalDrivingLicenseApplicationAsync(
                UpdateLocalDrivingLicenseApplicationDTO dto)
        {
            if (dto == null ||
                dto.LocalDrivingLicenseApplicationID <= 0 ||
                dto.LicenseClassID <= 0)
            {
                return (false, "Invalid application data.");
            }

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        System.Data.IsolationLevel.Serializable);

                var localApplication =
                    await _context.LocalDrivingLicenseApplications
                        .Include(a => a.Application)
                        .ThenInclude(a => a.ApplicantPerson)
                        .FirstOrDefaultAsync(a =>
                            a.LocalDrivingLicenseApplicationId ==
                            dto.LocalDrivingLicenseApplicationID);

                if (localApplication == null)
                    return (false, "Application was not found.");

                if (localApplication.Application.ApplicationStatus != 1)
                    return (false, "Application is not active.");

                if (localApplication.Application.ApplicationTypeId != 1)
                    return (false, "Invalid application type.");

                var licenseClass = await _context.LicenseClasses
                    .FirstOrDefaultAsync(l =>
                        l.LicenseClassId == dto.LicenseClassID);

                if (licenseClass == null)
                    return (false, "License class was not found.");

                if (localApplication.LicenseClassId == dto.LicenseClassID)
                    return (true, "Application is already up to date.");

                int personID =
                    localApplication.Application.ApplicantPersonId;

                DateTime dateOfBirth =
                    localApplication.Application.ApplicantPerson.DateOfBirth;

                if (dateOfBirth.Date >
                    DateTime.Today.AddYears(-licenseClass.MinimumAllowedAge))
                {
                    return (false,
                        "Applicant does not meet the minimum age.");
                }

                bool hasTestAppointments =
                    await _context.TestAppointments
                        .AnyAsync(t =>
                            t.LocalDrivingLicenseApplicationId ==
                            dto.LocalDrivingLicenseApplicationID);

                if (hasTestAppointments)
                {
                    return (false,
                        "Cannot change license class after scheduling tests.");
                }

                bool licenseIssued = await _context.Licenses
                    .AnyAsync(l =>
                        l.ApplicationId == localApplication.ApplicationId);

                if (licenseIssued)
                    return (false, "A license has already been issued.");

                bool hasActiveApplication =
                    await _context.LocalDrivingLicenseApplications
                        .AnyAsync(a =>
                            a.LocalDrivingLicenseApplicationId !=
                            dto.LocalDrivingLicenseApplicationID &&
                            a.Application.ApplicantPersonId == personID &&
                            a.LicenseClassId == dto.LicenseClassID &&
                            a.Application.ApplicationStatus == 1);

                if (hasActiveApplication)
                {
                    return (false,
                        "Applicant already has an active application for this class.");
                }

                bool hasLicense = await _context.Licenses
                    .AnyAsync(l =>
                        l.Driver.PersonId == personID &&
                        l.LicenseClass == dto.LicenseClassID);

                if (hasLicense)
                {
                    return (false,
                        "Applicant already has a license for this class.");
                }

                localApplication.LicenseClassId = dto.LicenseClassID;

                int rowsAffected = await _context.SaveChangesAsync();

                if (rowsAffected <= 0)
                    return (false, "Failed to update application.");

                await transaction.CommitAsync();

                return (true, "Application updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return (false, "Failed to update application.");
            }
        }



        public async Task<(bool Success, string Message)>
            DeleteLocalDrivingLicenseApplicationAsync(
                int localDrivingLicenseApplicationID)
        {
            if (localDrivingLicenseApplicationID <= 0)
                return (false, "Invalid application ID.");

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        System.Data.IsolationLevel.Serializable);

                var localApplication =
                    await _context.LocalDrivingLicenseApplications
                        .Include(a => a.Application)
                        .FirstOrDefaultAsync(a =>
                            a.LocalDrivingLicenseApplicationId ==
                            localDrivingLicenseApplicationID);

                if (localApplication == null)
                    return (false, "Application was not found.");

                if (localApplication.Application.ApplicationStatus != 1)
                    return (false, "Only new applications can be deleted.");

                if (localApplication.Application.ApplicationTypeId != 1)
                    return (false, "Invalid application type.");

                bool hasTestAppointments =
                    await _context.TestAppointments
                        .AnyAsync(t =>
                            t.LocalDrivingLicenseApplicationId ==
                            localDrivingLicenseApplicationID);

                if (hasTestAppointments)
                    return (false,
                        "Application has test appointments and cannot be deleted.");

                bool hasLicense =
                    await _context.Licenses
                        .AnyAsync(l =>
                            l.ApplicationId ==
                            localApplication.ApplicationId);

                if (hasLicense)
                    return (false,
                        "Application has an issued license and cannot be deleted.");

                bool hasOtherLocalApplications =
                    await _context.LocalDrivingLicenseApplications
                        .AnyAsync(a =>
                            a.ApplicationId == localApplication.ApplicationId &&
                            a.LocalDrivingLicenseApplicationId !=
                            localDrivingLicenseApplicationID);

                if (hasOtherLocalApplications)
                    return (false,
                        "Base application is linked to another local application.");

                bool hasInternationalLicense =
                    await _context.InternationalLicenses
                        .AnyAsync(l =>
                            l.ApplicationId ==
                            localApplication.ApplicationId);

                if (hasInternationalLicense)
                    return (false,
                        "Application is linked to an international license.");

                bool hasReleaseRecord =
                    await _context.DetainedLicenses
                        .AnyAsync(d =>
                            d.ReleaseApplicationId ==
                            localApplication.ApplicationId);

                if (hasReleaseRecord)
                    return (false,
                        "Application is linked to a detained license record.");

                bool hasRetakeAppointment =
                    await _context.TestAppointments
                        .AnyAsync(t =>
                            t.RetakeTestApplicationId ==
                            localApplication.ApplicationId);

                if (hasRetakeAppointment)
                    return (false,
                        "Application is linked to a retake test appointment.");

                _context.LocalDrivingLicenseApplications
                    .Remove(localApplication);

                await _context.SaveChangesAsync();

                _context.Applications
                    .Remove(localApplication.Application);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (true, "Application deleted successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return (false, "Failed to delete application.");
            }
        }



    }
}
