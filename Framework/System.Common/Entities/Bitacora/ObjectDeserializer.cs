using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace System.Common.Entities
{
   public class ObjectDeserializer
   {
       #region private_members
       private Object _EntidadOriginal;
       private Object _EntidadNueva;
       private String _Usuario;
       private DateTime _Fecha;
       #endregion

       # region public_members
       public Object EntidadOriginal {
           get { return _EntidadOriginal; }
           set { _EntidadOriginal = value; }
       }

       public Object EntidadNueva
       {
           get { return _EntidadNueva; }
           set { _EntidadNueva = value; }
       }

       public String Usuario
       {
           get { return _Usuario; }
           set { _Usuario = value; }
       }

       public DateTime Fecha {
           get { return _Fecha; }
           set { _Fecha = value; }
       }

       #endregion


   }
}
