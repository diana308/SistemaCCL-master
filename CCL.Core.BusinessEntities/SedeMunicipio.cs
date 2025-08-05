using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CCL.Core.BusinessEntities
{
    public class SedeMunicipio
    {
        [Key]
        public Int16 SedeID { get; set; }
        public string MunicipioID { get; set; }
    }
}
