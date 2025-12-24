using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CitiesManager.Core.DTO
{
    public class AuthenticationResponce
    {
        public string? PersonName { get; set; }
        public string? Email { get; set; }
        public string? Token  { get; set; }
        public string? RefreshToken  { get; set; }
        public DateTime Expiration  { get; set; }
        public DateTime RefreshTokenExpirationDateTime { get; set; }
    }
}
