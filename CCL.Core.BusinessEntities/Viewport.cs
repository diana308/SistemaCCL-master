using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Viewport
    {
        [NotMapped]
        public Northeast northeast { get; set; }
        [NotMapped]
        public Southwest southwest { get; set; }
    }
}
