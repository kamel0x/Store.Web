using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Excaptions.BadrequestExcaptions
{
    public abstract class Badrequestexcaptions (string msg) : Exception (msg)
    {
    }
}
