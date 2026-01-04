using System.ComponentModel.DataAnnotations;

namespace LoginApi.Model
{
    public class LoginDto
    {
        [Required]
        [StringLength(1000,MinimumLength =3)]
        public  string Name{get;set;}=string.Empty;
        public string password{get;set;}=string.Empty;
    }
}
