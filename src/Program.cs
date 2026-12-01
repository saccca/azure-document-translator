using Azure.Storage.Blobs;
using Newtonsoft.Json;
using System.Text;

namespace TranslatorApp
{
    public class Translation
    {
        public List<TranslationItem> translations {  get; set; }
    }

    public class TranslationItem
    {
        public string text { get; set; }        
        public string to { get; set; }          //célnyelv
    }

    internal class Program
    {
        private static readonly string blobConnectionString = Environment.GetEnvironmentVariable("AZURE_STORAGE_CONNECTION_STRING") ?? throw new Exception("Hiányzó Storage connection string.");

        private static readonly string containername = "output-documents";

        private static readonly string translatorapikey =Environment.GetEnvironmentVariable("AZURE_TRANSLATOR_KEY")?? throw new Exception("Hiányzó Translator API key.");
        private static readonly string translatorregion = "swedencentral";
        private static readonly string translatorendpoint = "https://api.cognitive.microsofttranslator.com/";


        static async Task Main(string[] args)
        {
            Console.WriteLine("--- Azure AI Translator ---");
            Console.Write("Add meg a lefordítandó szöveget:  ");            
            string totranslate = Console.ReadLine();

            if (string.IsNullOrEmpty(totranslate))
            {
                totranslate = "Automatikus üzenet";
                Console.WriteLine(totranslate);
            }


            Console.Write("Milyen nyelvre fordítsuk? (pl. hu = magyar, en = angol, de = német, fr = francia): ");
            string targetlanguage = Console.ReadLine();
            
            if (string.IsNullOrEmpty(targetlanguage))
            {
                targetlanguage = "hu";
                Console.WriteLine($"Alapértelmezett célnyelv kiválasztva: magyar {targetlanguage} ");
            }

            try
            {
                Console.WriteLine($"\nFordítás folyamatban '{targetlanguage}' nyelvre.");
                string translatedtext =  await TranslateTextAsync(totranslate, targetlanguage);
                Console.WriteLine($"\nEredmény '({targetlanguage})' nyelven: ");
                Console.WriteLine(translatedtext);

                string filename = $"forditas_{targetlanguage}_{DateTime.Now:yyyyMMdd}.txt";
                Console.WriteLine("Fájl feltöltése Azure Blob Storage-ba");
                await UploadToBlobStorage(filename,translatedtext);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nHiba a folyamat során: {ex.Message}");
            }

            Console.WriteLine("\nNyomj egy gombot a kilépéshez!");
            Console.ReadKey();
        }
        private static async Task<string> TranslateTextAsync(string totranslate, string targetlanguage)
        {
            string fullurl = $"{translatorendpoint}translate?api-version=3.0&to={targetlanguage}";

            object[] body = new object[] 
            { 
                new 
                { Text = totranslate } 
            };
            string requestbody = JsonConvert.SerializeObject(body);

            using (var client = new HttpClient())
            using (var request = new HttpRequestMessage())
            {
                request.Method = HttpMethod.Post;
                request.RequestUri = new Uri(fullurl);
                request.Content = new StringContent(requestbody, Encoding.UTF8, "application/json" );
                request.Headers.Add("Ocp-Apim-Subscription-Key", translatorapikey);
                request.Headers.Add("Ocp-Apim-Subscription-Region", translatorregion);

                HttpResponseMessage responseMessage = await client.SendAsync(request);
                string result = await responseMessage.Content.ReadAsStringAsync();

                if (!responseMessage.IsSuccessStatusCode)
                {
                    throw new Exception($"Translator API hiba: {responseMessage.StatusCode} : {result}");
                }

                List<Translation> list = JsonConvert.DeserializeObject<List<Translation>>(result);
                return list[0].translations[0].text;
                
            }
        }

        private static async Task UploadToBlobStorage(string filename, string translatedtext)
        {
            BlobServiceClient blobServiceClient = new BlobServiceClient(blobConnectionString);
            BlobContainerClient blobContainerClient = blobServiceClient.GetBlobContainerClient(containername);
            BlobClient blobClient = blobContainerClient.GetBlobClient(filename);

            await blobClient.UploadAsync(BinaryData.FromString(translatedtext), overwrite: true);
        }

        
    }
}
