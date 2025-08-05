using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspUsuarioSala : spBase
    {
        public uspUsuarioSala()
        {
            base.Name = "uspUsuarioSala";
        }

        public void Prepare(object Accion, object UsuarioSalaID, object UsuarioID, object SalaID, object Usr,
       object SedeID,
      object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int32, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(UsuarioSalaID))
            {
                Parameters.Add("UsuarioSalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioSalaID", DbType.Int32, UsuarioSalaID));
            }

            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }

            if (F.Text.Input.IsNotNull(SalaID))
            {
                Parameters.Add("SalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaID", DbType.Int16, SalaID));
            }

            if (F.Text.Input.IsNotNull(Usr))
            {
                Parameters.Add("Usr", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usr", DbType.String, Usr));
            }
            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }


            if (F.Text.Input.IsNotNull(UsuarioCaptura))
            {
                Parameters.Add("UsuarioCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioCaptura", DbType.String, UsuarioCaptura));
            }
            if (F.Text.Input.IsNotNull(FechaCaptura))
            {
                Parameters.Add("FechaCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCaptura", DbType.DateTime, FechaCaptura));
            }

            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        public void Prepare(object Accion, object UsuarioSalaID, object UsuarioID, object SalaID,
    object UsuarioCaptura, object FechaCaptura, object UsuarioModifico, object FechaModifico, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int32, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(UsuarioSalaID))
            {
                Parameters.Add("UsuarioSalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioSalaID", DbType.Int32, UsuarioSalaID));
            }

            if (F.Text.Input.IsNotNull(UsuarioID))
            {
                Parameters.Add("UsuarioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioID", DbType.Int64, UsuarioID));
            }

            if (F.Text.Input.IsNotNull(SalaID))
            {
                Parameters.Add("SalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SalaID", DbType.Int16, SalaID));
            }

            if (F.Text.Input.IsNotNull(UsuarioCaptura))
            {
                Parameters.Add("UsuarioCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioCaptura", DbType.String, UsuarioCaptura));
            }
            if (F.Text.Input.IsNotNull(FechaCaptura))
            {
                Parameters.Add("FechaCaptura", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaCaptura", DbType.DateTime, FechaCaptura));
            }

            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }
            if (F.Text.Input.IsNotNull(FechaModifico))
            {
                Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
            }
            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }



        public void Prepare(object Accion, object UsuarioSalaID, object SedeID, object Usr, object Activo)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int32, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(UsuarioSalaID))
            {
                Parameters.Add("UsuarioSalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioSalaID", DbType.Int32, UsuarioSalaID));
            }

            if (F.Text.Input.IsNotNull(Usr))
            {
                Parameters.Add("Usr", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usr", DbType.String, Usr));
            }

            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }

            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

        }


        //public void Prepare(object Accion, object UsuarioModifico, object FechaModifico, object Activo)
        //{

        //    Parameters.Clear();
        //    if (F.Text.Input.IsNotNull(Accion))
        //    {
        //        Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
        //    }

        //    object ResultID = null;
        //    Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int32, ResultID, ParameterDirection.InputOutput));

        //    if (F.Text.Input.IsNotNull(UsuarioModifico))
        //    {
        //        Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
        //    }
        //    if (F.Text.Input.IsNotNull(FechaModifico))
        //    {
        //        Parameters.Add("FechaModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@FechaModifico", DbType.DateTime, FechaModifico));
        //    }

        //    if (F.Text.Input.IsNotNull(Activo))
        //    {
        //        Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
        //    }

        //}

        public void Prepare(object Accion, object Activo,  object UsuarioSalaID, object UsuarioModifico)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int32, ResultID, ParameterDirection.InputOutput));


            if (F.Text.Input.IsNotNull(Activo))
            {
                Parameters.Add("Activo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Activo", DbType.Int16, Activo));
            }

            if (F.Text.Input.IsNotNull(UsuarioSalaID))
            {
                Parameters.Add("UsuarioSalaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioSalaID", DbType.Int32, UsuarioSalaID));
            }

            if (F.Text.Input.IsNotNull(UsuarioModifico))
            {
                Parameters.Add("UsuarioModifico", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@UsuarioModifico", DbType.String, UsuarioModifico));
            }

        }




        public void Prepare(object Accion, object Activo, object Usr)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int32, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(Usr))
            {
                Parameters.Add("Usr", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usr", DbType.String, Usr));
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

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int32, ResultID, ParameterDirection.InputOutput));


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

            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int32, ResultID, ParameterDirection.InputOutput));


        }




    }
}
