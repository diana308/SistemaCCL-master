using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspBitacora : spBase
    {
        public uspBitacora()
        {
            base.Name = "uspBitacora";
        }

        public void Prepare(object Accion, object BitacoraID, object Fecha, object PaginaVisitada,
            object SolicitudID, object Usuario, object Observaciones, object SedeID)
        {
           
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(BitacoraID))
            {
                Parameters.Add("BitacoraID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BitacoraID", DbType.Int64, BitacoraID));
            }
            if (F.Text.Input.IsNotNull(Fecha))
            {
                Parameters.Add("Fecha", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Fecha", DbType.DateTime, Fecha));
            }

            if (F.Text.Input.IsNotNull(PaginaVisitada))
            {
                Parameters.Add("PaginaVisitada", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@PaginaVisitada", DbType.String, PaginaVisitada));
            }

            if (F.Text.Input.IsNotNull(Usuario))
            {
                Parameters.Add("Usuario", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Usuario", DbType.String, Usuario));
            }

            if (F.Text.Input.IsNotNull(Observaciones))
            {
                Parameters.Add("Observaciones", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Observaciones", DbType.String, Observaciones));
            }

            if (F.Text.Input.IsNotNull(SolicitudID))
            {
                Parameters.Add("SolicitudID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SolicitudID", DbType.Guid, SolicitudID));
            }

            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }

        }


        public void Prepare(object Accion, object BitacoraID, object SedeID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(BitacoraID))
            {
                Parameters.Add("BitacoraID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BitacoraID", DbType.Int64, BitacoraID));
            }

            if (F.Text.Input.IsNotNull(SedeID))
            {
                Parameters.Add("SedeID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@SedeID", DbType.Int16, SedeID));
            }

        }



        public void Prepare(object Accion, object BitacoraID)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(BitacoraID))
            {
                Parameters.Add("BitacoraID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@BitacoraID", DbType.Int64, BitacoraID));
            }


        }


    }
}
