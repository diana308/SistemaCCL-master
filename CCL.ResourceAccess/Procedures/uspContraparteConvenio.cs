using ResourceAccess.SQL;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.ResourceAccess.Procedures
{
    public class uspContraparteConvenio : spBase
    {
        public uspContraparteConvenio()
        {
            base.Name = "uspContraparteConvenio";
        }

        public void Prepare(object Accion, object ContraparteConvenioID, object ConvenioID, object ContraparteValidadoID, object TipoPersonaID,
             object Activo) 
        {

            Parameters.Clear();
            if (F.Text.Input.IsNotNull(Accion))
            {
                Parameters.Add("Accion", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@Accion", DbType.Int16, Accion));
            }

            if (F.Text.Input.IsNotNull(ContraparteConvenioID))
            {
                Parameters.Add("ContraparteConvenioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteConvenioID", DbType.Int64, ContraparteConvenioID));
            }

            if (F.Text.Input.IsNotNull(ConvenioID))
            {
                Parameters.Add("ConvenioID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ConvenioID", DbType.Int64, ConvenioID));
            }

            if (F.Text.Input.IsNotNull(ContraparteValidadoID))
            {
                Parameters.Add("ContraparteValidadoID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@ContraparteValidadoID", DbType.Guid, ContraparteValidadoID));
            }

            if (F.Text.Input.IsNotNull(TipoPersonaID))
            {
                Parameters.Add("TipoPersonaID", F.Data.Common.DataObjectsHelper.CreateSqlParameter("@TipoPersonaID", DbType.Int16, TipoPersonaID));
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
