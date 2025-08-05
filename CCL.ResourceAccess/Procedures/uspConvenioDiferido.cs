using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspConvenioDiferido : spBase
    {
        public uspConvenioDiferido()
        {
            base.Name = "uspConvenioDiferido";
        }            

        public void Prepare(object Accion, object ConvenioDiferidoID, object ConvenioID, object CantidadXIncumplimiento, object FechaPago, object CantidadPago,
           object Activo) //object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico,
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(ConvenioDiferidoID))
            {
                Parameters.Add("ConvenioDiferidoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioDiferidoID", DbType.Int64, ConvenioDiferidoID));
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
            if (F.Text.Input.IsNotNull(CantidadPago))
            {
                Parameters.Add("CantidadPago", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CantidadPago", DbType.Decimal, CantidadPago));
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
