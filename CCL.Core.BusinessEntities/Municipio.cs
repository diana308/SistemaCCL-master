using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Municipio
    {
        public Municipio()
        {

        }

        public Municipio(string MunID, string MunNombre)
        {
            MunicipioID = MunID;
            Nombre = MunNombre;
        }

        public string MunicipioID { get; set; }

        public string EntidadID { get; set; }

        public string Nombre { get; set; }

        public string CabID { get; set; }

        public string Cabecera { get; set; }

        public int? PTot { get; set; }

        public int? PMas { get; set; }

        public int? PFem { get; set; }

        public int? VTot { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public int? VersionRegistro { get; set; }

        public bool? EstatusRegistro { get; set; }
        [NotMapped]
        public SedeMunicipio SedeMunicipio { get; set; }

    }
}
