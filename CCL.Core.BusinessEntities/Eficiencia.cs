using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Eficiencia
    {
        public Int64 EficienciaID { get; set; }
        
        public string NumeroExpediente { get; set; }
        public string Servicio { get; set; }

        [NotMapped]
        public Int16 SedeID { get; set; }

        [NotMapped]
        public string NombreSede { get; set; }

        [NotMapped]
        public string Resueltos { get; set; }

        [NotMapped]
        public string Universo { get; set; }
        [NotMapped]
        public string Conciliadas { get; set; }

        [NotMapped]
        public string Ratificaciones { get; set; }

        [NotMapped]
        public string NoConciliadas { get; set; }

        [NotMapped]
        //Por Incomparecencia del citado a pesar de haber sido legalmente citado
        public string NoConciliadas_Citados { get; set; }

        [NotMapped]
        // Por Incomparecencia del citado en virtud de imposibilidad de la notificacion
        public string NoConciliadas_NoCitados { get; set; }

        [NotMapped]
        // Por Incomparecencia del citado en virtud de imposibilidad de la notificacion
        public string NoConciliadas_FaltaAcuerdo { get; set; }
        

        [NotMapped]
        public string Archivadas { get; set; }

        [NotMapped]
        public string ArchivadasIncompetencia { get; set; }

        [NotMapped]
        public string Reagendadas { get; set; }

        [NotMapped]
        public string Pendientes { get; set; }



        [NotMapped]
        public string PendientesPeriodo { get; set; }

        [NotMapped]
        public string EficaciaXRangoFechas { get; set; }

        [NotMapped]
        // Por Incomparecencia del citado en virtud de imposibilidad de la notificacion
        public string Total_Recibidos { get; set; }

        [NotMapped]       
        public string Total_Convenidos { get; set; }


        [NotMapped]
        
        public string EficaciaSede { get; set; }


    }
}
