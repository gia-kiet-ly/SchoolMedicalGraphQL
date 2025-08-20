using SchoolMedicalManagement.GraphQLAPIService.KietLG.Inputs;
using SchoolMedicalManagement.Repositories.KietLG.Models;

namespace SchoolMedicalManagement.GraphQLAPIService.KietLG.GraphQLs
{
    public class Mutations
    {
        private readonly Services.KietLG.IServiceProviders _iserviceProvider;
        public Mutations(Services.KietLG.IServiceProviders serviceProvider)
        {
            _iserviceProvider = serviceProvider;
        }
        public async Task<int> CreateIncidentTypeAsync(Repositories.KietLG.Models.IncidentTypeKietLg incident)
        {
            try
            {
                return await _iserviceProvider.IncidentTypeKietLgService.CreateAsync(incident);
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        [GraphQLName("createMedicalIncidentReport")]
        public async Task<int> CreateMedicalIncidentReportAsync(
            [GraphQLName("input")] MedicalIncidentReportKietLgCreateInput input)
        {
            try
            {
                var entity = new MedicalIncidentReportKietLg
                {
                    IncidentDate = string.IsNullOrEmpty(input.IncidentDate) ? (DateTime?)null : DateTime.Parse(input.IncidentDate),
                    StudentName = input.StudentName,
                    SeverityLevel = input.SeverityLevel,
                    Description = input.Description,
                    DoctorInCharge = input.DoctorInCharge,
                    IsHospitalized = input.IsHospitalized,
                    ReportedBy = input.ReportedBy,
                    CreatedDate = string.IsNullOrEmpty(input.CreatedDate) ? (DateTime?)null : DateTime.Parse(input.CreatedDate),
                    IncidentTypeKietLgid = input.IncidentTypeKietLgid
                };


                return await _iserviceProvider.MedicalIncidentReportKietLgService.CreateAsync(entity);
            }
            catch (Exception ex)
            {
                Console.WriteLine("CreateMedicalIncidentReportAsync Error: " + ex.Message);
                return -1;
            }
        }
        [GraphQLName("updateMedicalIncidentReport")]
        public async Task<int> UpdateMedicalIncidentReportAsync(
            [GraphQLName("input")] MedicalIncidentReportKietLgUpdateInput input)
        {
            try
            {
                var entity = new MedicalIncidentReportKietLg
                {
                    MedicalIncidentReportKietLgid = input.MedicalIncidentReportKietLgid,
                    IncidentDate = string.IsNullOrEmpty(input.IncidentDate) ? (DateTime?)null : DateTime.Parse(input.IncidentDate),
                    StudentName = input.StudentName,
                    SeverityLevel = input.SeverityLevel,
                    Description = input.Description,
                    DoctorInCharge = input.DoctorInCharge,
                    IsHospitalized = input.IsHospitalized,
                    ReportedBy = input.ReportedBy,
                    CreatedDate = string.IsNullOrEmpty(input.CreatedDate) ? (DateTime?)null : DateTime.Parse(input.CreatedDate),
                    IncidentTypeKietLgid = input.IncidentTypeKietLgid
                };

                return await _iserviceProvider.MedicalIncidentReportKietLgService.UpdateAsync(entity);
            }
            catch (Exception ex)
            {
                Console.WriteLine("CreateMedicalIncidentReportAsync Error: " + ex.ToString());
                return -1;
            }
        }

        public async Task<bool> RemoveMedicalIncidentReportAsync(int id)
        {
            try
            {
                return await _iserviceProvider.MedicalIncidentReportKietLgService.RemoveAsync(id);
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        [GraphQLName("login")]
        public async Task<LoginResult?> LoginAsync([GraphQLName("input")] LoginInput input)
        {
            try
            {
                var user = await _iserviceProvider.UserAccountService
                                                  .GetUserAccountAsync(input.UserName, input.Password);

                if (user == null) return null;

                return new LoginResult
                {
                    UserId = user.UserAccountId,
                    UserName = user.UserName,
                    Email = user.Email,
                    Role = user.RoleId
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Login Error: " + ex.Message);
                return null;
            }
        }

    }
}
