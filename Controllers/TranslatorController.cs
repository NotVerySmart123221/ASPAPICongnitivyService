using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace TranslatorService.Controllers
{
    [ApiController]
    [Route("api")]  
    public class TranslatorController : ControllerBase
    {
        private readonly IConfiguration _config;
        public TranslatorController(IConfiguration config) => _config = config;

        [HttpGet("{to}/{text}")]
        public async Task<IActionResult> Translate(string to, string text)
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post,
                _config["AzureTranslator:Endpoint"] + $"/translate?api-version=3.0&to={to}");

            var body = new object[] { new { Text = text } };
            request.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

            request.Headers.Add("Ocp-Apim-Subscription-Key", _config["AzureTranslator:Key"]);
            request.Headers.Add("Ocp-Apim-Subscription-Region", _config["AzureTranslator:Region"]);

            var response = await client.SendAsync(request);
            var jsonString = await response.Content.ReadAsStringAsync();
                
            dynamic? data = JsonConvert.DeserializeObject(jsonString);
            string translatedText = data?[0].translations[0].text ?? "error";

            string htmlContent = $@"
                <h2>result:</h2>
                <p'>{translatedText}</p>
                <p>languague: {to}</p>";
            return Content(htmlContent, "text/html", Encoding.UTF8);
        }


        // route format: api/{language}/{text to translate}
    }
}