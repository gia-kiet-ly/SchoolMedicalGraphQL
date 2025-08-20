namespace SchoolMedicalManagement.GraphQLClient.BlazorWAS.KietLG.Models
{
    public class Login
    {
        public class LoginResponse
        {
            public LoginResult? Login { get; set; }
        }

        public class LoginResult
        {
            public int UserId { get; set; }
            public string UserName { get; set; } = "";
            public string Email { get; set; } = "";
            public int Role { get; set; }
        }

    }
}
