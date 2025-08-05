using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessLogic;
using CCL.Core.BusinessEntities;

namespace SistemaCCL.Helpers
{
    public static class BitacoraAudienciaCoreHelper
    {
        public static async Task<BitacoraAudiencia> AsignarBitacoraAudiencia(BitacoraAudiencia BA, string UsuModifico, string Justificacion, Guid AudID, Int16 EstatusAud, Int16 EstatusAudNue, Int16 ConciliadorID)
        {
            BA.UsuarioModifico = UsuModifico;
            BA.FechaModifico = DateTime.Now;
            BA.Activo = 1;
            BA.Justificacion = Justificacion;
            BA.AudienciaID = AudID;
            BA.EstatusID = EstatusAud;
            BA.EstatusNuevoID = EstatusAudNue;
            BA.ConciliadorID = ConciliadorID;
            
            return BA;
        }
    }
}
