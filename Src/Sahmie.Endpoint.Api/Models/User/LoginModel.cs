using System.ComponentModel.DataAnnotations;

namespace Sahmie.Endpoint.Api.Models.User
{
    public class LoginModel
    {
        [Required]
        [MaxLength(10)]
        public string NationalCode { get; set; }
    }
}
