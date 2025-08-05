using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CCL.Core.BusinessEntities
{
    public class Geometry
    {
        [Key]
        public Int32 GeometryID { get; set; }
        [NotMapped]
        public Bounds bounds { get; set; }
        [NotMapped]
        public Location location { get; set; }
        public string location_type { get; set; }
        [NotMapped]
        public Viewport viewport { get; set; }
    }
}
