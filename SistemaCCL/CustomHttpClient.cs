using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace SistemaCCL
{

    
    public class CustomHttpClient : HttpClient
    {
        //API Servidor Productivo //192.168.101.150
        //string BaseUri = "https://sistemaconciliaciongto.guanajuato.gob.mx/API.CCL/";        
        //string BaseUri = "http://10.254.119.135/API.CCL/";
        //http://10.254.119.12/
        //string BaseUri = "http://localhost/API.CCL/";

        //Conexión Local
        static string BaseUri = "http://127.0.0.1/API.CCL/";  //Sistema Conciliación

        //Conexión Productivo
        //static string BaseUri = "https://sistemaconciliaciongto.guanajuato.gob.mx/API.CCL/";        




        public static string Token { get; set; }
        public static DateTime ValidTo { get; set; }
        public static string Usr { get; set; }
        public static string Pwd { get; set; }

        public async Task<T> GetJsonAsync<T>(string requestUri)
        {
            string jsonContent = "";
            
            using (HttpClient httpClient = new HttpClient()) {
                
                httpClient.MaxResponseContentBufferSize = 2147483647;
                httpClient.Timeout = TimeSpan.FromHours(1);
                var httpContent = await httpClient.GetAsync(BaseUri + requestUri);//
                jsonContent = httpContent.Content.ReadAsStringAsync().Result;                
                   
                }
            T obj = JsonConvert.DeserializeObject<T>(jsonContent);         
            
            return obj;
        }


       
        public async Task<T> GetJsonAsyncUri<T>(string requestUri)
        {
            string jsonContent = "";

            using (HttpClient httpClient = new HttpClient())
            {
                //HttpClient httpClient = new HttpClient();
            httpClient.MaxResponseContentBufferSize = 2147483647;
            httpClient.Timeout = TimeSpan.FromHours(1);
            var httpContent = await httpClient.GetAsync(requestUri);
            jsonContent = httpContent.Content.ReadAsStringAsync().Result;

            }
            T obj = JsonConvert.DeserializeObject<T>(jsonContent);
            
            return obj;
        }

        public async Task<HttpResponseMessage> PostJsonAsync<T>(string requestUri, T content)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.MaxResponseContentBufferSize = 2147483647;
            httpClient.Timeout = TimeSpan.FromHours(1);
            string myContent = JsonConvert.SerializeObject(content);
            StringContent stringContent = new StringContent(myContent, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(BaseUri + requestUri, stringContent);

            httpClient.Dispose();
            return response;
        }

        public async Task<HttpResponseMessage> PutJsonAsync<T>(string requestUri, T content)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.MaxResponseContentBufferSize = 2147483647;
            httpClient.Timeout = TimeSpan.FromHours(1);
            string myContent = JsonConvert.SerializeObject(content);
            StringContent stringContent = new StringContent(myContent, Encoding.UTF8, "application/json");
            var response = await httpClient.PutAsync(BaseUri + requestUri, stringContent);
            httpClient.Dispose();
            return response;
        }

        private async static Task SetToken(HttpClient client)
        {


            if (!String.IsNullOrWhiteSpace(Token))
            {
                if (DateTime.Now >= ValidTo)
                {
                    var tk = await RefreshToken(new CCL.BusinessEntities.AuthorizeData() { Clave = Pwd, Usuario = Usr });
                    if (tk != null && !String.IsNullOrWhiteSpace(tk.Token))
                    {
                        Token = tk.Token;
                        ValidTo = DateTime.Now + new TimeSpan(1, 0, 0);
                    }

                }



                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                            "Bearer", Token
                    );
            }
        }

        public static async Task<CCL.BusinessEntities.AuthorizeData> RefreshToken(CCL.BusinessEntities.AuthorizeData content)
        {
            CCL.BusinessEntities.AuthorizeData response = new CCL.BusinessEntities.AuthorizeData();
            string uri = "LoginWeb";
            try
            {
                System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
                client.MaxResponseContentBufferSize = 2147483647; 
                client.Timeout = TimeSpan.FromHours(1);
                client.BaseAddress = new Uri(BaseUri);

                string jsonbody = Newtonsoft.Json.JsonConvert.SerializeObject(content);
                StringContent contenthttp = new StringContent(jsonbody, Encoding.UTF8, "application/json");
                var r = await client.PutAsync(uri, contenthttp);

                if (r.IsSuccessStatusCode)
                {
                    string json = await r.Content.ReadAsStringAsync();

                    response = Newtonsoft.Json.JsonConvert.DeserializeObject<CCL.BusinessEntities.AuthorizeData>(json);
                    Token = response.Token;
                }


            }
            catch
            {
                response.Token = string.Empty;
            }

            return response;
        }

        public static bool IsTokenExpired(string token)
        {
            bool output = false;

            try
            {
                string s = CCL.BusinessLogic.UtileriasBL.UUID;
                SymmetricSecurityKey symmetricSecurityKey = GenerateSymmetricSecurityKey(CCL.BusinessLogic.UtileriasBL.Base64Encode(s));
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

                TokenValidationParameters tokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = symmetricSecurityKey
                };

                tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);

                DateTime tokenExpiresAt = validatedToken.ValidTo;

                output = DateTime.Now >= tokenExpiresAt;

            }
            catch (Exception exs)
            {
                output = false;
            }
            return output;
        }

        private static SymmetricSecurityKey GenerateSymmetricSecurityKey(string base64Secret)
        {
            byte[] symmetricKey = Convert.FromBase64String(base64Secret);
            return new SymmetricSecurityKey(symmetricKey);
        }



    }
}
