namespace SchoolMedicalManagement.GraphQLAPIService.KietLG.Inputs
{
    public class LoginResult
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public int Role { get; set; }
    }
}
