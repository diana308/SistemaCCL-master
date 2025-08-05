using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspConvenioCheque : spBase
    {
        public uspConvenioCheque()
        {
            base.Name = "uspConvenioCheque";
        }

        public void Prepare(object Accion, object ConvenioChequeID, object ConvenioID, object NumeroCheque, object CuentaCheque, object BancoCheque,
           object Activo) //object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico,
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(ConvenioChequeID))
            {
                Parameters.Add("ConvenioChequeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioChequeID", DbType.Int64, ConvenioChequeID));
            }

            if (F.Text.Input.IsNotNull(ConvenioID))
            {
                Parameters.Add("ConvenioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioID", DbType.Int64, ConvenioID));
            }

            if (F.Text.Input.IsNotNull(NumeroCheque))
            {
                Parameters.Add("NumeroCheque", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@NumeroCheque", DbType.String, NumeroCheque));
            }

            if (F.Text.Input.IsNotNull(CuentaCheque))
            {
                Parameters.Add("CuentaCheque", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CuentaCheque", DbType.String, CuentaCheque));
            }
            if (F.Text.Input.IsNotNull(BancoCheque))
            {
                Parameters.Add("BancoCheque", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BancoCheque", DbType.String, BancoCheque));
            }
           
            //if (F.Text.Input.IsNotNull(UsuarioCaptura))
            //{
            //    Parameters.Add("UsuarioCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioCaptura", DbType.String, UsuarioCaptura));
            //}
            //if (F.Text.Input.IsNotNull(FechaCaptura))
            //{
            //    Parameters.Add("FechaCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCaptura", DbType.DateTime, FechaCaptura));
            //}

            //if (F.Text.Input.IsNotNull(UsuarioModifico))
            //{
            //    Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            //}
            //if (F.Text.Input.IsNotNull(FechaModifico))
            //{
            //    Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            //}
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
