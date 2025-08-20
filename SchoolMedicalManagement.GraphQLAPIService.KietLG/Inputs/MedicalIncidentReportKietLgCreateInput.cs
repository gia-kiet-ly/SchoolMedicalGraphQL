
namespace SchoolMedicalManagement.GraphQLAPIService.KietLG.Inputs
{
    public class MedicalIncidentReportKietLgCreateInput
    {
        public string IncidentDate { get; set; } // ✅ đổi từ DateTime => string

        public string StudentName { get; set; }

        public int? SeverityLevel { get; set; }

        public string Description { get; set; }

        public string DoctorInCharge { get; set; }

        public bool? IsHospitalized { get; set; }

        public string ReportedBy { get; set; }

        public string CreatedDate { get; set; } // ✅ đổi từ DateTime => string

        public int? IncidentTypeKietLgid { get; set; }
    }
}
