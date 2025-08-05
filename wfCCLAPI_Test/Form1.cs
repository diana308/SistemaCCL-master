using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using static System.Net.WebRequestMethods;

namespace wfCCLAPI_Test
{
    public partial class Form1 : Form
    {
        private object objItem;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConsultarUsu_Click(object sender, EventArgs e)
        {
            //string PropietarioID = "31aac405-6282-4d8e-8ed7-e5ca0bcedc31";
            //Guid.Parse(PropietarioID);
            //NotificacionBL objItem = new NotificacionBL();
            //List<Notificacion> lstES = new List<Notificacion>();
            //lstES = objItem.GetCatalogByPropietario(PropietarioID);

            // string solicitudID = "4c1f31df-f9d3-4440-88be-3343c1892293";
            //ContraparteBL objItem = new ContraparteBL();
            //Contraparte lstES = new Contraparte();
            ////lstES = objItem.GetCatalog();

            //lstES  = objItem.GetContraparteValidado(solicitudID);

            ////UNO SOLO
            //string Usuario = "PACC891201";
            //string Contrasena = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3";
            //BuzonBL objItem = new BuzonBL();
            ////List<Buzon> lstES = new List<Buzon>();
            //Buzon lstES = new Buzon();
            //lstES = objItem.GetEntityByLogin(Usuario, Contrasena);
            ////lstES = objItem.GetEntityByUsuario(Usuario);



            ////UNO SOLO
            //string Token = "e46336e2-31a5-4b50-a844-0620e7e77425";
            //BuzonBL objItem = new BuzonBL();
            //Buzon lstES = new Buzon();
            //lstES = objItem.GetEntityByToken(Token);

            //update
            //bool result = false;
            //BuzonBL objItem = new BuzonBL();
            //Buzon buzon = new Buzon();
            ////Guid.Parse(buzon.BuzonID = "9BA1F912-76A9-4317-95D9-9171D035BB29");
            //buzon.Usuario = "Diana";
            //buzon.Contrasena = Encrypt.GetSHA256("123");
            //buzon.UsuarioModifico = buzon.Usuario;
            //buzon.FechaModifico = DateTime.Now;
            //buzon.Token = "";
            //buzon.FechaVigencia = new DateTime(1900, 1, 1);
            //result = objItem.UpdateContrasena(buzon);




            //string usuario = "PTPK910826MSRMXL01";
            //BuzonBL lstES = new BuzonBL();
            //lstES = objItem.GetEntityByUsuario(usuario);

            //string PropietarioID = "2";
            //NotificacionBL objItem = new NotificacionBL();
            //List<Notificacion> lstES = new List<Notificacion>();
            //lstES = objItem.GetCatalogByNotificador(PropietarioID);



            //notificacion = new Notificacion();
            //lstNo = await Http.GetJsonAsync<List<Notificacion>>("Notificacion/v1/GetNotificacionCatalog");
            //lstES = objItem.GetCatalog();
            //Guid solicitudID = Guid.Parse("4c1f31df-f9d3-4440-88be-3343c1892293");
            //Int16 TipoDocumentoID = 2;

            //  AudienciaBL uno = new AudienciaBL();
            //  Audiencia audiencia = new Audiencia();

            //  audiencia.AudienciaID = Guid.Parse("36B9E269-6B8E-4BA1-BF99-2E5AFF2E7910");
            //  audiencia.Activo = 1;

            //uno.DeleteLogicEntity(audiencia);







            ////update
            //bool result = false;
            //BuzonBL objItem = new BuzonBL();
            //Buzon buzon = new Buzon();
            //string hola = "9A946F78-5DAE-4C07-9FC9-0333FC146B5B";
            //Guid x = Guid.Parse(hola);
            //buzon.BuzonID = x;
            //buzon.UsuarioModifico = "Diana";
            //buzon.FechaModifico = DateTime.Now;
            //buzon.Activo = 1;
            //result = objItem.UpdateEntity(buzon);


            //Add
            //EmpresaBL objItem = new EmpresaBL();
            //Empresa empresa = new Empresa();
            //empresa.RFC = "AEIO12345678";
            //empresa.UsuarioCaptura = "prueba";
            //empresa.FechaCaptura = DateTime.Now;
            //empresa.FechaModifico = DateTime.Now;
            //empresa.Activo = 1;
            // var result = objItem.AddEntity(empresa);



            //PersonaBL objItem = new PersonaBL();
            // List<Persona> lstES = new List<Persona>();
            // lstES = objItem.GetCatalog();

            ////iNSERT DIGITALIZACIÓN
            //Digitalizacion digitalizacion = new Digitalizacion();
            //DigitalizacionBL objItem = new DigitalizacionBL();
            //digitalizacion.Nombre = "prueba.pdf";
            //var result = objItem.AddEntity(digitalizacion);


            //Update
            Digitalizacion digitalizacion = new Digitalizacion();
            DigitalizacionBL objItem = new DigitalizacionBL();
            digitalizacion.Activo = 1;
            digitalizacion.DigitalizacionID = 2430;
            digitalizacion.FechaCaptura = DateTime.Now;
            digitalizacion.FechaModifico = DateTime.Now;
            digitalizacion.Nombre = "RATIFICACION_CONVENI_05081120440.pdf";
            digitalizacion.NumeroExpediente = "00184/2021/LN/RCV";
            digitalizacion.Orden = 2;
            digitalizacion.SolicitudID = Guid.Parse("d658a96f-5c67-443a-bbdb-a1222dc70c75");
            digitalizacion.TipoDocumentoID = 21;
            digitalizacion.UsuarioCaptura = "dmolinama";
            digitalizacion.UsuarioModifico = "dmolinama";
            var result = objItem.UpdateEntity(digitalizacion);

            //Contraparte contraparte = new Contraparte();
            //contraparte.SolicitudID = Guid.Parse("4C1F31DF-F9D3-4440-88BE-3343C1892293");
            //contraparte.ContraparteValidadoID = Guid.Parse("86A1A6F3-C818-4AE7-B622-1B1DCAEEAA83");
            //contraparte.UsuarioModifico = "test";//cambiar por localstorage
            //contraparte.FechaModifico = DateTime.Now;
            //bool result = false;
            //ContraparteBL objItem = new ContraparteBL();
            //var result1 = objItem.UpdateEntityContraparteValidadoID(contraparte);

            //DigitalizacionBL obj =  new DigitalizacionBL();
            //Digitalizacion digitalizacion = new Digitalizacion();
            //digitalizacion.TipoDocumentoID = 3;//Tipo de datos
            //digitalizacion.Nombre = "PRUEBA.pdf";
            //var result1 = obj.AddEntity(digitalizacion);

            //PagoDiferidoBL obj = new PagoDiferidoBL();
            //PagoDiferido pagoDiferido = new PagoDiferido();
            //pagoDiferido.RatificacionID = Guid.Parse("4C1F31DF-F9D3-4440-88BE-3343C1892293");
            //pagoDiferido.FechaPago = DateTime.Now;
            //pagoDiferido.Monto = 10;
            //pagoDiferido.UsuarioCaptura = "prueba_test";
            //pagoDiferido.Numero = 1;
            //var qqq = obj.AddEntity(pagoDiferido);

            //RatificacionBL obj = new RatificacionBL();
            //Ratificacion rat = new Ratificacion();
            //string id = "064bab9e-e3c7-4782-9a6c-ba834a7968dd";
            //rat = obj.GetCatalogByID(id);

            ////Insertar contraparte para validar la contraparte y el domicilio
            //ContraparteBL obj = new ContraparteBL();
            //Contraparte contraparte = new Contraparte();
            //contraparte.SolicitudID = Guid.Parse("3a52492c-3fd3-4fb3-b1a8-da2deaa7f6bd");
            //contraparte.ContraparteValidadoID = Guid.Parse("6ecb1fbe-2cc8-4c21-898b-5e61a0b0a2b6");
            //contraparte.UsuarioModifico = "dmolinama";
            //contraparte.FechaModifico = DateTime.Now;
            //contraparte.DomicilioValidadoID = 1;
            //obj.UpdateEntityContraparteValidadoID(contraparte);

            //List<Contraparte> lstCon = new List<Contraparte>();
            //ContraparteBL obj = new ContraparteBL();
            //lstCon = obj.GetCatalogContraparteBySolID("914cf1a3-e7c9-4b61-b1e7-0dee30701cee");

            //Persona lstCon = new Persona();
            // PersonaBL obj = new PersonaBL();
            // lstCon = obj.GetPersonaByID("E4611363-37F1-4F57-8C45-751C6A31BA8B");

            // Empresa lstCon1 = new Empresa();
            // EmpresaBL obj1 = new EmpresaBL();
            // lstCon1 = obj1.GetEmpresaByID("05C4052A-3729-45B4-966F-EC552C8CE65F");

            //Buzon buzon = new Buzon();
            //BuzonBL obj = new BuzonBL();
            ////buzon.BuzonID = Guid.Parse("6FDD21E0-0B54-4FF4-AB2C-01A7D3857164");
            ////buzon.DigitalizacionID = 1109;

            //buzon.PropietarioID = Guid.Parse("00000000-0000-0000-0000-000000000005");
            //buzon.UsuarioID = 1; //cambiar de acuerdo al nivel de usuario que le corresponda
            //buzon.Usuario = "MOMD9312071N7";
            //buzon.Activo = 1;
            //buzon.FechaCreacion = DateTime.Now;
            //buzon.UsuarioCaptura = "system";
            //BuzonBL pass = new BuzonBL();
            //string contrasena = pass.GenerarContrasena("MOMD9312071N7", "La Monita", null, null, 2);
            //Guid result = obj.AddEntity(buzon);

            //Notificacion notificacion = new Notificacion();
            //NotificacionBL obj = new NotificacionBL();
            //notificacion.Acta = "prueba.pdf";
            //notificacion.Activo = 1;
            //notificacion.EstatusNotificacionID = 3;

            //notificacion.FechaAsignacion = new DateTime(01/01/0001);
            //notificacion.FechaNotificacion = DateTime.Now;
            //notificacion.NotificacionID = Guid.Parse("4e0fe243-e2dd-4541-89da-1c11f8d60f4d");
            //notificacion.ObservacionActa = "prueba";
            //notificacion.UsuarioModifico = "dmolinama";
            //UsuarioModifico: null
            //        notificacion.FechaNotificacion = DateTime.Now;
            //        notificacion.NotificacionID = Guid.Parse("e3d5615f-b4fa-4181-b818-06474d277d4b");
            //        notificacion.ObservacionActa = "TEST";
            //var result = obj.UpdateEntity(notificacion);

            //RatificacionBL obj = new RatificacionBL();
            //Ratificacion pd = new Ratificacion();
            //pd.PatronID = Guid.Parse("05c4052a-3729-45b4-966f-ec552c8ce65f");
            //pd.EmpleadoID = Guid.Parse("fda250d3-7447-4765-8558-0a8bbdc14d5f");
            //pd.FechaPago = DateTime.Now;
            //pd.FechaModifico = DateTime.Now;
            //pd.FechaCaptura = DateTime.Now;
            //pd.SedeCompetenciaID = 1;
            //pd.Monto = 10;
            //pd.TipoPagoID = 1;
            //pd.UsuarioCaptura = "TEST";
            //pd.TipoPersonaPatron = 1;
            //pd.TipoPersonaEmpleado = 1;
            ////pd.Acta = "Observacion";
            ////string ac = "true";
            //var qwe = obj.AddEntity(pd);



        }

        //    private void btnConsultaUsuarios_Click(object sender, EventArgs e)
        //    {
        //        //UsuarioBL objItem = new UsuarioBL();
        //        //List<Usuario> lstU = new List<Usuario>();
        //        //lstU = objItem.GetCatalog();

        //        EstatusSolicitudBL objItem = new EstatusSolicitudBL();
        //        List<EstatusSolicitud> lstES = new List<EstatusSolicitud>();
        //        lstES = objItem.GetCatalog();
        //        //RegimenJuridicoBL objItem = new RegimenJuridicoBL();
        //        //List<RegimenJuridico> lstES = new List<RegimenJuridico>();
        //        lstES = objItem.GetCatalog();

        //    }

        //    private void btnSave_Click(object sender, EventArgs e)
        //    {
        //        UsuarioBL objItem = new UsuarioBL();

        //        Usuario user = new Usuario();

        //        user.Activo = 1;
        //        user.CentroID = 1;
        //        user.ConfirmPsw = "";
        //        user.Usr = "cromeropi";
        //        user.UsuarioCaptura = "system";
        //        user.Password = "cromeropi";
        //        user.FechaCaptura = DateTime.Now;
        //        user.UsuarioModifico = "system";
        //        user.FechaModifico = DateTime.Now;
        //        user.Correo = "cromeropi@guanajuato.gob.mx";
        //        user.RolID = 1;


        //        bool res = objItem.AddEntity(user);

        //    }



        //    private void btnDeleteLogic_Click(object sender, EventArgs e)
        //    {
        //        UsuarioBL objItem = new UsuarioBL();

        //        Usuario user = new Usuario();

        //        user.UsuarioID = 8;

        //        bool res = objItem.DeleteLogicEntity(user);
        //    }

        //    private void btnConsultarUsu_Click(object sender, EventArgs e)
        //    {
        //        List<Usuario> u = new List<Usuario>();
        //        UsuarioBL objItem = new UsuarioBL();

        //        u = objItem.GetCatalog();

        //        if (u != null)
        //        {

        //        }
        //        else
        //        {

        //        }
        //    }
        //}
        //    private void button1_Click(object sender, EventArgs e)
        //{
        //    QrEncoder qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
        //    QrCode qrCode = new QrCode();
        //    qrEncoder.TryEncode(txtvalor.Text, out qrCode);

        //    GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(400, QuietZoneModules.Zero), Brushes.Black, Brushes.White);

        //    MemoryStream ms = new MemoryStream();

        //    renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
        //    var imageTemporal = new Bitmap(ms);
        //    var imagen = new Bitmap(imageTemporal, new Size(new Point(200, 200)));
        //    panel1.BackgroundImage = imagen;

        //    // Guardar en el disco duro la imagen (Carpeta del proyecto)
        //    imagen.Save("imagen.png", ImageFormat.Png);
        //    button2.Enabled = true;
        //}
        //codigo para button Guardar.
        //private void button2_Click(object sender, EventArgs e)
        //    {
        //        Image imgFinal = (Image)panel1.BackgroundImage.Clone();

        //        SaveFileDialog CajaDeDiaologoGuardar = new SaveFileDialog();
        //        CajaDeDiaologoGuardar.AddExtension = true;
        //        CajaDeDiaologoGuardar.Filter = "Image PNG (*.png)|*.png";
        //        CajaDeDiaologoGuardar.ShowDialog();
        //        if (!string.IsNullOrEmpty(CajaDeDiaologoGuardar.FileName))
        //        {
        //            imgFinal.Save(CajaDeDiaologoGuardar.FileName, ImageFormat.Png);
        //        }
        //        imgFinal.Dispose();
        //    }
    }
}
