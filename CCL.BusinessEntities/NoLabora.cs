using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;


namespace CCL.BusinessEntities
{
    public class NoLabora
    {
        public NoLabora()
        {
        }
        public Int64 NoLaboraID { get; set; }
        public Int16 ConciliadorID { get; set; }
        public DateTime Fecha { get; set; }
        public String Motivo { get; set; }
        public Boolean Agenda { get; set; }

        public Boolean Reagenda { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
        public Int16 Activo { get; set; }  
        public Conciliador Conciliador { get; set; }
        public Sede Sede { get; set; }
        public Sala Sala { get; set; }
    }
}