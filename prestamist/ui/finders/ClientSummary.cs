using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.ui.finders
{
    public class ClientSummary
    {
        public int Id {  get; set; }
        public string Name { get; set; } = "";
        public string Document { get; set; } = "";
        public string Phone { get; set; } = "";
        public string? Email { get; set; }
        public string? Address { get; set; }
    }
}
