using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class CP
    {

        public CP()
        {
        }
        [Key]
        public string Codigo { get; set; }

        public string Asenta { get; set; }

        public string DescTipoAsenta { get; set; }

        public int TipoAs { get; set; }

        public string DescMnpio { get; set; }

        public string DescEstado { get; set; }

        public string Ciudad { get; set; }

        //cp
        public string CodPos { get; set; }

        public string CveEstado { get; set; }

        public string Oficina { get; set; }

        public string CveTipoAsenta { get; set; }

        public string CveMnpio { get; set; }

        public string CveCiudad { get; set; }

        public string idAsentaCPcons { get; set; }
        public String MunicipioID { get; set; }
        [NotMapped]
        public Municipio Municipio { get; set; }

        public string Zona { get; set; }

        public string UsuarioCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public DateTime? FechaModifico { get; set; }





    }
}
