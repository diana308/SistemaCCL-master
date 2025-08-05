using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
   
        public enum DBAction : int
        {
            INSERT = 1,
            UPDATE = 2,
            DELETE = 3,
            SELECT = 4,
            BUSCAR = 5,
            MASSUPDATE = 6,
            MASSDELETE = 7,
            BUSCAR_PRIMERA = 9,
            BUSCAR_SEGUNDA = 8,
            BUSCAR_TERCERA = 10,
            BUSCAR_CUARTA = 11,
            BUSCAR_QUINTA = 12,
            BUSCAR_SEXTA = 13,
            BUSCAR_SEPTIMA = 14
        }

        public enum DBTipoFiltroUUID : int
        {
            AREA_NOMINA = 1,
            NUM_EMPLEADO = 2,
            NUM_EMPLEADO_FOLIO = 3

        }

        public enum DBEstatus : int
        {
            PROCESADO = 1,
            TIMBRADO = 2,
            ERROR = 3,
            CANCELADO = 4

        }
    
}
