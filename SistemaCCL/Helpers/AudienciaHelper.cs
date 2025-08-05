using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessLogic;
using CCL.BusinessEntities;


namespace SistemaCCL.Helpers
{
    public static class AudienciaHelper
    {
        public static async Task<Audiencia> AsignarEstatusAudiencia(Audiencia Audi, string UsuModifico, Int16 EstatusAud)
        {           
            Audi.UsuarioModifico =  UsuModifico;
            Audi.FechaModifico = DateTime.Now;
            Audi.Activo = 0;
            Audi.EstatusAudiencia = Audi.EstatusAudiencia != null ? Audi.EstatusAudiencia : new EstatusAudiencia();
            Audi.EstatusAudiencia.EstatusAudienciaID = EstatusAud;
                       
            return Audi;
        }


    }
}
