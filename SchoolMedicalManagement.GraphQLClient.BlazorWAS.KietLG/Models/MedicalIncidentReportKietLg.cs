using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolMedicalManagement.GraphQLClient.BlazorWAS.KietLG.Models
{
    public partial class MedicalIncidentReportKietLg
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MedicalIncidentReportKietLgid { get; set; }

        [Required(ErrorMessage = "Ngày xảy ra sự cố là bắt buộc.")]
        [DisplayName("Ngày xảy ra sự cố")]
        [DataType(DataType.DateTime)]
        public DateTime? IncidentDate { get; set; }

        [Required(ErrorMessage = "Tên học sinh là bắt buộc.")]
        [StringLength(100, ErrorMessage = "Tên học sinh không quá 100 ký tự.")]
        [DisplayName("Tên học sinh")]
        public string StudentName { get; set; }

        [Range(1, 5, ErrorMessage = "Mức độ nghiêm trọng phải từ 1 đến 5.")]
        [DisplayName("Mức độ nghiêm trọng")]
        public int? SeverityLevel { get; set; }

        [StringLength(500)]
        [DisplayName("Mô tả sự cố")]
        public string Description { get; set; }

        [StringLength(100)]
        [DisplayName("Bác sĩ phụ trách")]
        public string DoctorInCharge { get; set; }

        [DisplayName("Đã nhập viện?")]
        public bool? IsHospitalized { get; set; }

        [StringLength(100)]
        [DisplayName("Người báo cáo")]
        public string ReportedBy { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayName("Ngày tạo báo cáo")]
        public DateTime? CreatedDate { get; set; }

        [DisplayName("Loại sự cố")]
        public int? IncidentTypeKietLgid { get; set; }

        public virtual IncidentTypeKietLg IncidentTypeKietLg { get; set; }
    }
    public partial class MedicalIncidentReportKietLgsGraphQLResponse
    {
        public List<MedicalIncidentReportKietLg> HealthRecords
        { get; set; }
    }
    public partial class MedicalIncidentReportKietLgGraphQLResponse
    {
        public MedicalIncidentReportKietLg HealthRecordById
        { get; set; }
    }
}
