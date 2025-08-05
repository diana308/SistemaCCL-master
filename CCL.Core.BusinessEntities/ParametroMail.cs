using System;
using System.Text;
using System.Data;
using System.Collections;
using System.Collections.Generic;


namespace CCL.Core.BusinessEntities
{
    public class ParametroMail
    {
        
        #region Properties and privates


        ///PARAMETROID
        //[Attributes.EditableGridColumn(Caption = "ID", Order = 100, IsKey = true)]
        //[Attributes.IsPrimaryKey]

        public Int32? PARAMETROID
        {
            get; set;
        }
        ///CLAVE
        //[Attributes.IsUsedToExport(Orden = 1)]
        //[Attributes.EditableGridColumn(Caption = "Clave", Order = 1)]
        public String CLAVE
        {
            get; set;
        }
        ///DESCRIPCION
        //[Attributes.IsUsedToExport(Orden = 3)]
        //[Attributes.EditableGridColumn(Caption = "Descripcion", Order = 3)]
        //[Attributes.IsEntityDescription]

        public String DESCRIPCION
        {
            get; set;
        }
        ///ELIMINADO
        public Boolean? ELIMINADO
        {
            get; set;
        }
        ///EMPRESAID
        public Int32? EMPRESAID
        {
            get; set;
        }
        ///ESTATUS
        //[Attributes.IsUsedToExport(Orden = 11)]
        //[Attributes.EditableGridColumn(Caption = "Estatus", Order = 11, IsChekBox = true)]
        public Int16? ESTATUS
        {
            get; set;
        }
        ///FECHACREACION
        public DateTime? FECHACREACION
        {
            get; set;
        }
        ///FECHAELIMINACION
        public DateTime? FECHAELIMINACION
        {
            get; set;
        }
        ///FECHAMODIFICACION
        public DateTime? FECHAMODIFICACION
        {
            get; set;
        }
        ///NOMBRE
        //[Attributes.IsUsedToExport(Orden = 2)]
        //[Attributes.EditableGridColumn(Caption = "Nombre", Order = 2)]
        //[Attributes.IsEntityName]

        public String NOMBRE
        {
            get; set;
        }
        ///USUARIOCREACION
        public String USUARIOCREACION
        {
            get; set;
        }
        ///USUARIOELIMINACION
        public String USUARIOELIMINACION
        {
            get; set;
        }
        ///USUARIOMODIFICACION
        public String USUARIOMODIFICACION
        {
            get; set;
        }
        ///VALOR1
        //[Attributes.IsUsedToExport(Orden = 4)]
        //[Attributes.EditableGridColumn(Caption = "Valor 1", Order = 4)]
        public String VALOR1
        {
            get; set;
        }
        ///VALOR2
        //[Attributes.IsUsedToExport(Orden = 5)]
        //[Attributes.EditableGridColumn(Caption = "Valor 2", Order = 5)]
        public String VALOR2
        {
            get; set;
        }
        ///VALOR3
        //[Attributes.IsUsedToExport(Orden = 6)]
        //[Attributes.EditableGridColumn(Caption = "Valor 3", Order = 6)]
        public String VALOR3
        {
            get; set;
        }
        ///VALOR4
        //[Attributes.IsUsedToExport(Orden = 7)]
        //[Attributes.EditableGridColumn(Caption = "Valor 4", Order = 7)]
        public String VALOR4
        {
            get; set;
        }
        ///VALOR5
        //[Attributes.IsUsedToExport(Orden = 8)]
        //[Attributes.EditableGridColumn(Caption = "Valor 5", Order = 8)]
        public String VALOR5
        {
            get; set;
        }
        ///VALOR6
        //[Attributes.IsUsedToExport(Orden = 9)]
        //[Attributes.EditableGridColumn(Caption = "Valor 6", Order = 9)]
        public String VALOR6
        {
            get; set;
        }
        ///VALOR7
        //[Attributes.IsUsedToExport(Orden = 10)]
        //[Attributes.EditableGridColumn(Caption = "Valor 7", Order = 10)]
        public String VALOR7
        {
            get; set;
        }

        #endregion
        
        #region Constructors
        public ParametroMail()
        {

        }


        #endregion
    }
}
