using CCL.BusinessLogic;
using CCL.BusinessEntities;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;


namespace SistemaCCL.Helpers
{
    public static class SolicitudHelper
    {

        public static async Task AsignarBuzon(Solicitud sol, string PassBuzon)
        {
            if (sol.Solicitantes != null && sol.Solicitantes.Count > 0)
            {
                if (sol.Solicitantes[0].Persona != null && sol.Solicitantes[0].Persona.Buzon != null)
                {
                    //Al generar buzon se genera PassBuzon
                    sol.Solicitantes[0].Persona.Buzon.Psw = PassBuzon;
                }
                if (sol.Solicitantes[0].Empresa != null && sol.Solicitantes[0].Empresa.Buzon != null)
                {
                    sol.Solicitantes[0].Empresa.Buzon.Psw = PassBuzon;
                }
            }
        }



    }
}
