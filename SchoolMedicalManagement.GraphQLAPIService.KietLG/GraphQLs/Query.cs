using SchoolMedicalManagement.Repositories.KietLG.ModelExtensions;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using SchoolMedicalManagement.Services.KietLG;

namespace SchoolMedicalManagement.GraphQLAPIService.KietLG.GraphQLs
{
    public class Query
    {
        private readonly Services.KietLG.IServiceProviders _iserviceProvider;
        public Query(IServiceProviders serviceProvider)
        {
            _iserviceProvider = serviceProvider;
        }
        public async Task<List<MedicalIncidentReportKietLg>> GetHealthRecordsAsync()
        {
            try
            {
                var result = await _iserviceProvider.MedicalIncidentReportKietLgService.GetAllAsync();
                return result ?? new List<MedicalIncidentReportKietLg>();
            }
            catch (Exception ex)
            {
                return new List<MedicalIncidentReportKietLg>();
            }
        }
        public async Task<MedicalIncidentReportKietLg> GetHealthRecordByIdAsync(int id)
        {
            try
            {
                return await _iserviceProvider.MedicalIncidentReportKietLgService.GetByIdAsync(id);
            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<List<IncidentTypeKietLg>> GetIncidentTypeKietLg()
        {
            try
            {
                var result = await _iserviceProvider.IncidentTypeKietLgService.GetAllAsync();
                return result ?? new List<IncidentTypeKietLg>();
            }
            catch (Exception)
            {
                return new List<IncidentTypeKietLg>();
            }
        }
        [GraphQLName("searchHealthRecordsWithPaging")]
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchHealthRecordsWithPagingAsync(
    [GraphQLName("input")] SearchMedicalIncidentReportKietLgRequest input)
        {
            try
            {
                return await _iserviceProvider.MedicalIncidentReportKietLgService.SearchAllWithPagingAsync(input);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Search Error: {ex.Message}");
                return new PaginationResult<List<MedicalIncidentReportKietLg>>
                {
                    Items = new List<MedicalIncidentReportKietLg>(),
                    TotalItems = 0,
                    TotalPages = 0,
                    PageSize = input.PageSize ?? 10,
                    CurrentPage = input.CurrentPage ?? 1
                };
            }
        }

    }
}
