using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public enum DBAction : int
    {
        INSERT = 1,
        UPDATE = 2,
        DELETE = 3,
        SELECT = 4,
        BUSCAR = 5,
        MASSUPDATE = 6,
        MASSDELETE = 7,
        DELETEPERMANENT = 8,
        BUSCAR_PRIMERA = 9,
        BUSCAR_SEGUNDA = 10,
        BUSCAR_TERCERA = 11,
        BUSCAR_CUARTA = 12,
        BUSCAR_QUINTA = 13,
        BUSCAR_SEXTA = 14,
        BUSCAR_SEPTIMA = 15,
        BUSCAR_OCTAVA = 17,
        BUSCAR_VALIDADO = 16,
        UPDATE_PRIMERA = 22
    }

    public enum DBTipoPersona : int
    {
        FISICA = 1,
        MORAL = 2      

    }

    public enum DBTipoNotificacion : int
    {
        SOLICITANTE = 0,
        PERSONAL = 1,
        ELECTRONICA = 2,
        AMBAS  = 3
        

    }

    public enum DBTipoIdentificacion : int
    {
        INE = 1,
        Pasaporte = 2,
        Cedula_Profesional = 3,
        Licencia = 4,
        IFE = 5,
        Cartilla_militar = 6,
        Permiso_Laboral = 7,
        Certificado_escolar = 8,
        Otro = 9
    }

    public enum DBEstatusNotificacion : int
    {
        NUEVA = 1,
        ASIGNADA = 2,
        NOTIFICADA = 3,
        NO_SE_LOCALIZO = 4,
        CANCELADA = 5,
        REASIGNADA = 6

    }

    public enum DBEstatusAudiencia : int
    {
        NUEVA = 1,
        REAGENDADA = 2,
        CONCILIADA = 3,
        NO_CONCILIADA = 4,
        ARCHIVADA = 5,
        CANCELADA = 6,
        ARCHIVADA_INCOMPETENCIA = 7
    }

    public enum DBEstatusSolicitud : int
    {
        RECEPCION = 1,
        CON_INVITACION = 2,
        NOTIFICADA = 3,
        EN_AUDIENCIA = 4,
        CONVENIO = 5,
        NO_CONCILIACION = 6,
        NO_INTERES = 7,
        CANCELADA = 8,
        ARCHIVADA = 9,
        ARCHIVADA_INCOMPETENCIA = 10,
    }

    public enum DBNombreDocumento : int
    {
        CARATULA = 1,        
        ACUSE_BUZON = 2,
        CITATORIO = 3,
        ACUSE_SOLICITUD = 4,
        ACUSE_NOCOMPETE = 5,
        RECIBO_NOMINA = 6,
        AVISO_PRIVACIDAD = 7,
        IDEN_EMPLEADO = 8,
        PODER_NOTARIAL_EMPLE = 9,
        CARTA_PODER_EMPLEADO =10,
        IDEN_REPRESENTANTE_E = 11,
        PODER_DIRECTO_EMPLEA = 12,
        IDEN_PATRON = 13,
        CARTA_PODER_APODERAD= 14,
        IDEN_APODERADO = 15,
        PODER_NOTARIAL_PATRO = 16,
        CARTA_PODER_PATRON = 17,
        IDEN_REPRESENTANTE_P = 18,
        PODER_DIRECTO_PATRON = 19,
        CONVENIO = 20,
        RATIFICACION_CONVENI = 21,
        ACUSE_CITATORIO = 22,
        ACUERDO = 23,
        CURP =24,
        RFC = 25,
        APOYO_CONCILIATORIO = 26,
        IDEN_TESTIGO =27,
        CONVENIO_NO_CONCILIA = 28,
        ACTA_NOTIFICACION = 29,
        SOLICITUD_EN_LINEA = 31,
        SOLICITUDCONCILIACION =32,
        CITA_RATIFICACIONENL = 33,
        ACTA_AUDIENCIA = 34,
        ACUERDO_AUDIENCIA_2 = 35,
        ACUERDO_AUDIENCIA_3 = 36,
        ACUERDO_AUDIENCIA_4 = 37,
        RATIFICACION_EN_LINE = 39
        //CONVENIO_EFECTIVO = 25, //usar CONVENIO 20
        //CONVENIO_CHEQUE = 26,
        //CONVENIO_DIFERIDO = 27

    }

    //Rol
    public enum DBRolSolicitud : Int16
    {
        ESPECIALISTA_JURIDICO =1,
        NOTIFICADOR =2,
        AUXILIAR_JURIDICO = 3,
        CONCILIADOR = 4,
        DELEGADO_REGIONAL = 5,
        DIRECTOR = 6,
        ADMINISTRADOR = 7,
        PODER_JUDICIAL = 8,
        SUBSECRETARIO = 9

    }

    /// <summary>
    /// 11-ABR-2023
    /// </summary>
    public enum DBTipoIncompetencia : Int16
    {
        EN_SOLICITUD = 1,
        EN_AUDIENCIA = 2
    }

    public enum DBPersonalidad : int
    {
        ACTA_CONSTITUTIVA = 1,       
        CARTA_PODER = 2,
        PODER_DIRECTO = 3      

    }

    public enum DBTipoConvenio : int
    {
        EFECTIVO_FISFIS = 1,
        EFECTIVO_FISMOR = 2,
        CHEQUE_FISFIS = 3,
        CHEQUE_FISMOR = 4,
        DIFERIDO_FISFIS = 5,
        DIFERIDO_FISMOR = 6,
        EN_ESPECIE_FISFIS = 7,
        EN_ESPECIE_FISMOR = 8,
        OTRO_FISFIS = 9,
        OTRO_FISMOR = 10
    }



}
