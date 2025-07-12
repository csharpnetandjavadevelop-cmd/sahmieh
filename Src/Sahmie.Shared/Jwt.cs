using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Shared
{
    public class Jwt
    {
        public bool CheckJwtValidation { get; set; }
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int TokenTimeInMintue { get; set; }
    }
}
