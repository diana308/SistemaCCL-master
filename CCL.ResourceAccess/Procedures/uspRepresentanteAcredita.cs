using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;
using System.Data;

namespace CCL.ResourceAccess.Procedures
{
    //uspRepresentante
    public class uspRepresentanteAcredita : spBase
    {
        public uspRepresentanteAcredita()
        {
            base.Name = "uspRepresentanteAcredita";
        }

        //Guardar un Representante
        public void Prepare(object Accion, object RepresentanteID, object EmpresaID)
        {
            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }
            object ResultID = null;
            Parameters.Add("ResultID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ResultID", DbType.Int64, ResultID, ParameterDirection.InputOutput));

            if (F.Text.Input.IsNotNull(RepresentanteID))
            {
                Parameters.Add("RepresentanteID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@RepresentanteID", DbType.Int64, RepresentanteID));
            }

            if (F.Text.Input.IsNotNull(EmpresaID))
            {
                Parameters.Add("EmpresaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@EmpresaID", DbType.Guid, EmpresaID));
            }
        }
    }
}
