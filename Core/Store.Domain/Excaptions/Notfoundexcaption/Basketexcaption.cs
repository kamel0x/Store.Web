using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Excaptions.Notfoundexcaption
{
    public class Basketexcaption (string id ) : Notfoundexcaption($"not found {id}")
    {
    }
}
