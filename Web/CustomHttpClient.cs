using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Web
{


    public class CustomHttpClient : HttpClient
    {
        string BaseUri = "https://sistemaconciliaciongto.guanajuato.gob.mx/API.CCL/";
        //string BaseUri = "https://ccl.guanajuato.gob.mx/api.ccl/";
        // string BaseUri = "http://201.116.233.81:8080/api.ccl/";
        //string BaseUri = "http://10.254.119.135/API.CCL/";
        //string BaseUri = "http://localhost/API.CCL/";
        public async Task<T> GetJsonAsync<T>(string requestUri)
        {
            HttpClient httpClient = new HttpClient();
            var httpContent = await httpClient.GetAsync(BaseUri + requestUri);
            string jsonContent = httpContent.Content.ReadAsStringAsync().Result;
            T obj = JsonConvert.DeserializeObject<T>(jsonContent);
            httpContent.Dispose();
            httpClient.Dispose();
            return obj;
        }

        public async Task<HttpResponseMessage> PostJsonAsync<T>(string requestUri, T content)
        {
            HttpClient httpClient = new HttpClient();
            string myContent = JsonConvert.SerializeObject(content);
            StringContent stringContent = new StringContent(myContent, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(BaseUri + requestUri, stringContent);
            httpClient.Dispose();
            return response;
        }

        public async Task<HttpResponseMessage> PutJsonAsync<T>(string requestUri, T content)
        {
            HttpClient httpClient = new HttpClient();
            string myContent = JsonConvert.SerializeObject(content);
            StringContent stringContent = new StringContent(myContent, Encoding.UTF8, "application/json");
            var response = await httpClient.PutAsync(BaseUri + requestUri, stringContent);
            httpClient.Dispose();
            return response;
        }
    }
}
