using GraphQL;
using GraphQL.Client.Abstractions;
using Newtonsoft.Json;
using SchoolMedicalManagement.GraphQLClient.BlazorWAS.KietLG.Models;

namespace SchoolMedicalManagement.GraphQLClient.BlazorWAS.KietLG.GraphQLClients
{
    public class GraphQLConsumer
    {
        private readonly IGraphQLClient _graphQLClient;

        public GraphQLConsumer(IGraphQLClient graphQLClient) => _graphQLClient = graphQLClient;

        public async Task<List<MedicalIncidentReportKietLg>> GetMedicalIncidentReportListAsync()
        {
            try
            {
                var query = @"query HealthRecords {
    healthRecords {
        medicalIncidentReportKietLgid
        incidentDate
        studentName
        severityLevel
        description
        doctorInCharge
        isHospitalized
        reportedBy
        createdDate
        incidentTypeKietLgid
        incidentTypeKietLg {
            incidentTypeKietLgid
        }
    }
}";
                var response = await _graphQLClient.SendQueryAsync<MedicalIncidentReportKietLgsGraphQLResponse>(query);
                var result = response?.Data?.HealthRecords;

                return result;
            }
            catch (Exception)
            { }
            return new List<MedicalIncidentReportKietLg>();
            
        }

        public async Task<MedicalIncidentReportKietLg?> GetMedicalIncidentReportByIdAsync(int id)
        {
            try
            {
                var graphQLRequest = new GraphQLRequest
                {
                    Query = @"
                query HealthRecordById($id: Int!) {
                    healthRecordById(id: $id) {
                        medicalIncidentReportKietLgid
                        incidentDate
                        studentName
                        severityLevel
                        description
                        doctorInCharge
                        isHospitalized
                        reportedBy
                        createdDate
                        incidentTypeKietLgid
                    }
                }
            ",
                    Variables = new { id = id }
                };

                var response = await _graphQLClient.SendQueryAsync<MedicalIncidentReportKietLgGraphQLResponse>(graphQLRequest);
                return response?.Data?.HealthRecordById;
            }
            catch (Exception)
            { }
            return null;
        }

        public async Task<bool> UpdateMedicalIncidentReportAsync(MedicalIncidentReportKietLg model)
        {
            var mutation = @"
mutation UpdateMedicalIncidentReport($input: MedicalIncidentReportKietLgUpdateInput!) {
    updateMedicalIncidentReport(input: $input)
}";


            var input = new
            {
                medicalIncidentReportKietLgid = model.MedicalIncidentReportKietLgid,
                incidentDate = model.IncidentDate,
                studentName = model.StudentName,
                severityLevel = model.SeverityLevel,
                description = model.Description,
                doctorInCharge = model.DoctorInCharge,
                isHospitalized = model.IsHospitalized,
                reportedBy = model.ReportedBy,
                createdDate = model.CreatedDate,
                incidentTypeKietLgid = model.IncidentTypeKietLgid
            };

            var request = new GraphQLRequest
            {
                Query = mutation,
                Variables = new { input }
            };

            var response = await _graphQLClient.SendMutationAsync<dynamic>(request);
            return response.Errors == null;
        }

        public async Task<bool> CreateMedicalIncidentReportAsync(MedicalIncidentReportKietLg model)
        {
            var mutation = @"
mutation CreateMedicalIncidentReport($input: MedicalIncidentReportKietLgCreateInput!) {
    createMedicalIncidentReport(input: $input)
}";

            var input = new
            {
                incidentDate = model.IncidentDate?.ToString("yyyy-MM-ddTHH:mm:ss"), // ép về chuỗi
                studentName = model.StudentName,
                severityLevel = model.SeverityLevel,
                description = model.Description,
                doctorInCharge = model.DoctorInCharge,
                isHospitalized = model.IsHospitalized,
                reportedBy = model.ReportedBy,
                createdDate = model.CreatedDate?.ToString("yyyy-MM-ddTHH:mm:ss"),   // ép về chuỗi
                incidentTypeKietLgid = model.IncidentTypeKietLgid
            };

            Console.WriteLine("📤 Sending mutation input:");
            Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(input));
            Console.WriteLine($"📅 IncidentDate Type: {model.IncidentDate?.GetType()}");

            var request = new GraphQLRequest
            {
                Query = mutation,
                Variables = new { input } // 🔥 đúng theo server yêu cầu
            };

            var response = await _graphQLClient.SendMutationAsync<dynamic>(request);

            if (response.Errors != null)
            {
                Console.WriteLine("❌ GraphQL Errors:");
                foreach (var error in response.Errors)
                {
                    Console.WriteLine(error.Message);
                    if (error.Extensions != null)
                    {
                        foreach (var kv in error.Extensions)
                        {
                            Console.WriteLine($"Extension - {kv.Key}: {kv.Value}");
                        }
                    }
                }
                return false; // ✅ nhớ return false khi catch exception

            }
            return true;
        }

        public async Task<bool> DeleteMedicalIncidentReportAsync(int id)
        {
            var mutation = @"
        mutation RemoveMedicalIncidentReport($id: Int!) {
            removeMedicalIncidentReport(id: $id)
        }";
            var request = new GraphQLRequest
            {
                Query = mutation,
                Variables = new { id }
            };
            var response = await _graphQLClient.SendMutationAsync<dynamic>(request);
            return response.Errors == null;
        }

        public async Task<List<IncidentTypeKietLg>> GetIncidentTypesAsync()
        {
            var query = @"
        query {
            incidentTypeKietLg {
                incidentTypeKietLgid
                name
                description
            }
        }";
            var response = await _graphQLClient.SendQueryAsync<IncidentTypeKietLgListResponse>(query);
            return response.Data?.IncidentTypeKietLg ?? new List<IncidentTypeKietLg>();
        }
        public async Task<Login.LoginResult?> LoginAsync(string userName, string password)
        {
            var mutation = @"
mutation Login($input: LoginInput!) {
    login(input: $input) {
        userId
        userName
        email
        role
    }
}";

            var input = new
            {
                UserName = userName,
                Password = password
            };


            var request = new GraphQLRequest
            {
                Query = mutation,
                Variables = new { input }
            };

            try
            {
                var response = await _graphQLClient.SendMutationAsync<Login.LoginResponse>(request);

                if (response.Errors != null && response.Errors.Length > 0)
                {
                    Console.WriteLine("GraphQL login errors:");
                    foreach (var error in response.Errors)
                    {
                        Console.WriteLine(error.Message);
                    }
                    return null;
                }

                return response.Data?.Login;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in LoginAsync: " + ex.Message);
                return null;
            }
        }
    }
}
