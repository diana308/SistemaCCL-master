using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.Core.BusinessEntities;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;

namespace ApiCCL.Core.Services.Helpers
{
    public static class DigitalizacionHelper
    {
        private static readonly CCLContext _context ;

        public static async Task<bool> EsFechaDisponible(Int16 SedeID, DateTime Fecha)
        {

            bool EsInhabil = true;

            try
            {
                //FECHA MENOR A LA ACTUAL
                if (Fecha <= DateTime.Now.Date)
                {
                    DiaInhabil DI = new DiaInhabil();

                    //DI = await Http.GetJsonAsync<DiaInhabil>("DiaInhabil/v1/GetDiaInhabilCatalogPorSedeFecha/" + SedeID.ToString() + "/" + Fecha.Year.ToString() + "/" + Fecha.Month.ToString() + "/" + Fecha.Day.ToString());
                    var dias = from DIA in _context.DiaInhabil
                               join SED in _context.Set<Sede>() on DIA.SedeID equals SED.SedeID
                               where DIA.SedeID == SedeID && DIA.Activo == 1
                               where DIA.Fecha.Value.Year == Fecha.Year && DIA.Fecha.Value.Month == Fecha.Month && DIA.Fecha.Value.Day == Fecha.Day
                               select new DiaInhabil()
                               {
                                   SedeID = DIA.SedeID,
                                   Fecha = DIA.Fecha,
                                   Activo = DIA.Activo,
                                   Observaciones = DIA.Observaciones,
                                   UsuarioCaptura = DIA.UsuarioCaptura,
                                   FechaCaptura = DIA.FechaCaptura

                               };

                    if (dias.Any())
                    {
                        var lstcon = await dias.ToListAsync();
                        DI = lstcon.FirstOrDefault();

                    }


                    //Verifica Día Audiencia
                    EsInhabil = VerificaDiaAudiencia(Fecha, DI);
                    Fecha = EsInhabil ? Fecha.AddDays(1) : Fecha;


                    if ((Fecha.DayOfWeek == DayOfWeek.Saturday) || (Fecha.DayOfWeek == DayOfWeek.Sunday))
                    {
                        EsInhabil = true;
                    }

                }

            }
            catch (Exception ex) { }
            return !EsInhabil;

        }

        public static bool VerificaDiaAudiencia(DateTime FechaAud, DiaInhabil DI)
        {
            bool EsInhabil = false;
            try
            {
                EsInhabil = false; //si no regresa fecha inhabil, se da por día habil
                if (DI != null && DI.Sede != null)
                {
                    FechaAud = FechaAud.AddDays(1);
                    EsInhabil = true;
                }

                if ((FechaAud.DayOfWeek == DayOfWeek.Saturday) || (FechaAud.DayOfWeek == DayOfWeek.Sunday))
                {
                    EsInhabil = true;
                }
            }
            catch (Exception ex) { }

            return EsInhabil;
        }

    }
}
