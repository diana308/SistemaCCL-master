using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class Bounds
    {
        [NotMapped]
        public Northeast northeast { get; set; }
        [NotMapped]
        public Southwest southwest { get; set; }
    }
}
