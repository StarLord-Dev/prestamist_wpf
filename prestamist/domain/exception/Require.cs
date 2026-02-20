using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.domain.exception
{
    public static class Require
    {

        public static void That(bool condition, string message) { if (!condition) throw new DomainException(message); }


    }
}
