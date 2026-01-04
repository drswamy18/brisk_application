namespace LoginApi.Model
{

     public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<Login> Logins { get; set; } = new();
        public int TotalCount { get; set; }
        public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;
    }
    
    public class Login
    {
        public int Id { get; set; }
        public  string Name { get; set; }=string.Empty;
        public  string password { get; set; }=string.Empty;
    }
    
}

