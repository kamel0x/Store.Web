using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Shared
{
    public class JwtOptions
    {
        public string issuer {  get; set; }
        public string audience {  get; set; }
        public string SecurityKey {  get; set; }
        public double DurationInDays {  get; set; }

    }
}
