using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    public class uspCP : spBase
    {

        public uspCP()

        {
            base.Name = "uspCP";
        }

        public void Prepare(object Accion, object CveEstado, object MunicipioID, object Asenta, object Codigo, object IdAsentaCPcons)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.String, Accion));
            }
            if (F.Text.Input.IsNotNull(CveEstado))
            {
                Parameters.Add("CveEstado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CveEstado", DbType.String, CveEstado));
            }
            if (F.Text.Input.IsNotNull(MunicipioID))
            {
                Parameters.Add("MunicipioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioID", DbType.String, MunicipioID));
            }
            if (F.Text.Input.IsNotNull(Asenta))
            {
                Parameters.Add("Asenta", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Asenta", DbType.String, Asenta));
            }
            if (F.Text.Input.IsNotNull(Codigo))
            {
                Parameters.Add("Codigo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Codigo", DbType.String, Codigo));
            }
            if (F.Text.Input.IsNotNull(IdAsentaCPcons))
            {
                Parameters.Add("IdAsentaCPcons", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@IdAsentaCPcons", DbType.String, IdAsentaCPcons));
            }
        }


        public void Prepare(object Accion, object CveEstado, object MunicipioID, object Codigo, object IdAsentaCPcons)
        {           

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.String, Accion));
            }
            if (F.Text.Input.IsNotNull(CveEstado))
            {
                Parameters.Add("CveEstado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CveEstado", DbType.String, CveEstado));
            }
            if (F.Text.Input.IsNotNull(MunicipioID))
            {
                Parameters.Add("MunicipioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioID", DbType.String, MunicipioID));
            }
            if (F.Text.Input.IsNotNull(Codigo))
            {
                Parameters.Add("Codigo", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Codigo", DbType.String, Codigo));
            }
            if (F.Text.Input.IsNotNull(IdAsentaCPcons))
            {
                Parameters.Add("IdAsentaCPcons", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@IdAsentaCPcons", DbType.String, IdAsentaCPcons));
            }
        }


        public void Prepare(object Accion, object CveEstado, object MunicipioID, object IdAsentaCPcons)
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.String, Accion));
            }
            if (F.Text.Input.IsNotNull(CveEstado))
            {
                Parameters.Add("CveEstado", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@CveEstado", DbType.String, CveEstado));
            }
            if (F.Text.Input.IsNotNull(MunicipioID))
            {
                Parameters.Add("MunicipioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@MunicipioID", DbType.String, MunicipioID));
            }           
            if (F.Text.Input.IsNotNull(IdAsentaCPcons))
            {
                Parameters.Add("IdAsentaCPcons", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@IdAsentaCPcons", DbType.String, IdAsentaCPcons));
            }
        }


    }
}
