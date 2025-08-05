using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Root
    {
        [NotMapped]
        public List<Result> results { get; set; }
        public string status { get; set; }
    }
}
