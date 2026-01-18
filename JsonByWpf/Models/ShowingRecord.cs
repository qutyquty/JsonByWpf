using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JsonByWpf.Models
{
    public class ShowingRecord
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<string> Videos { get; set; }
    }
}
