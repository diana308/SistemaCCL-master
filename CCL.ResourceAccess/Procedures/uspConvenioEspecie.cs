using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspConvenioEspecie : spBase
    {
        public uspConvenioEspecie()
        {
            base.Name = "uspConvenioEspecie";
        }

        public void Prepare(object Accion, object ConvenioEspecieID, object ConvenioID, object CantidadXIncumplimiento, object Descripcion,
            object FechaPago, object Cantidad, object Activo) 
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(ConvenioEspecieID))
            {
                Parameters.Add("ConvenioEspecieID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioEspecieID", DbType.Int64, ConvenioEspecieID));
            }

            if (F.Text.Input.IsNotNull(ConvenioID))
            {
                Parameters.Add("ConvenioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioID", DbType.Int64, ConvenioID));
            }

            if (F.Text.Input.IsNotNull(CantidadXIncumplimiento))
            {
                Parameters.Add("CantidadXIncumplimiento", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CantidadXIncumplimiento", DbType.Decimal, CantidadXIncumplimiento));
            }

            if (F.Text.Input.IsNotNull(FechaPago))
            {
                Parameters.Add("FechaPago", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaPago", DbType.DateTime, FechaPago));
            }
            if (F.Text.Input.IsNotNull(Cantidad))
            {
                Parameters.Add("Cantidad", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Cantidad", DbType.Decimal, Cantidad));
            }

            if (F.Text.Input.IsNotNull(Descripcion))
            {
                Parameters.Add("Descripcion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Descripcion", DbType.String, Descripcion));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        public void Prepare(object Accion, object ConvenioID, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(ConvenioID))
            {
                Parameters.Add("ConvenioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioID", DbType.Int64, ConvenioID));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }

        public void Prepare(object Accion, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }


            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }

        public void Prepare(object Accion)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }



        }



    }
}
