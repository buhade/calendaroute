using Calendaroute_Net.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Calendaroute.Controllers
{
    public class MainController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Oneway()
        {
            return View();
        }

        public ActionResult RoundTrip()
        {
            return View();
        }

        public ActionResult VisaCheck()
        {
            AppDbContext appDbContext = new AppDbContext();

            ViewBag.Country = appDbContext.Country.ToList();


            return View();
        }
        public ActionResult History()
        {
            return View();
        }

        public ActionResult SmartTravelPlanner()
        {
            return View();
        }


        [HttpPost]
        public async Task<ActionResult> RoundTrip(string departureId, string arrivalId, string departureDate, string returnDate)
        {  

            var client = new HttpClient();

            // RapidAPI header'ları
            client.DefaultRequestHeaders.Add("x-rapidapi-host", "booking-com18.p.rapidapi.com");
            client.DefaultRequestHeaders.Add("x-rapidapi-key", "4dd8cca916msh8ba4b14db85e0cfp157b48jsn141b6ea0a7e4");

            // Query parametrelerini URL'ye gömelim
            string url = $"https://booking-com18.p.rapidapi.com/flights/v2/min-price-roundtrip" +
                         $"?departId={departureId}" +
                         $"&arrivalId={arrivalId}" +
                         $"&departDate={departureDate}" +
                         $"&returnDate={returnDate}";

            // GET isteği gönderiyoruz (body'siz)
            var response = await client.GetAsync(url);



            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<FlightApiResponse>(responseContent);

                if (apiResponse?.Data == null)
                {
                    ViewBag.Message = "API'den geçerli veri gelmedi.";
                    return View("Error"); // veya başka bir fallback sayfa
                }

                var cheapest = apiResponse.Data.FirstOrDefault(x => x.IsCheapest);

                ViewBag.DepartureDate = cheapest.DepartureDate;
                ViewBag.ReturnDate = cheapest.ReturnDate;
                ViewBag.Price = $"{cheapest.PriceRounded.Units}.{cheapest.PriceRounded.Nanos.ToString("000000000").Substring(0, 2)}";
            }
            else
            {
                ViewBag.Price = "API'den veri alınamadı.";
            }

            // Geçmiş verisi oluştur
            var newEntry = new HistoryItem
            {
                Type = "RoundTrip",
                Departure = departureId,
                Arrival = arrivalId,
                DepartureDate = departureDate,
                ReturnDate = returnDate,
                Price = ViewBag.Price?.ToString() ?? ""
            };

            List<HistoryItem> history = Session["UserHistory"] as List<HistoryItem> ?? new List<HistoryItem>();
            history.Add(newEntry);
            Session["UserHistory"] = history;


            return View();
        }


        [HttpPost]
        public async Task<ActionResult> Oneway(string departureId, string arrivalId, string departureDate)
        {
            var client = new HttpClient();

            // RapidAPI header'ları
            client.DefaultRequestHeaders.Add("x-rapidapi-host", "booking-com18.p.rapidapi.com");
            client.DefaultRequestHeaders.Add("x-rapidapi-key", "574681db1emsh45d200d93fb9f27p196cfejsn71a4f283878e");

            // Query parametrelerini URL'ye gömelim
            string url = $"https://booking-com18.p.rapidapi.com/flights/v2/min-price-oneway" +
                         $"?departId={departureId}" +
                         $"&arrivalId={arrivalId}" +
                         $"&departDate={departureDate}";

            // GET isteği gönderiyoruz (body'siz)
            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<FlightApiResponse>(responseContent);

                if (apiResponse?.Data != null && apiResponse.Data.Any())
                {
                    var cheapest = apiResponse.Data.FirstOrDefault(x => x.IsCheapest);
                    ViewBag.DepartureDate = cheapest.DepartureDate;
                    ViewBag.Price = $"{cheapest.PriceRounded.Units}.{cheapest.PriceRounded.Nanos.ToString("000000000").Substring(0, 2)}";
                }

            }
            else
            {
                ViewBag.Price = "API'den veri alınamadı.";
            }

            var newEntry = new HistoryItem
            {
                Type = "OneWay",
                Departure = departureId,
                Arrival = arrivalId,
                DepartureDate = departureDate,
                Price = ViewBag.Price?.ToString() ?? ""
            };

            List<HistoryItem> history = Session["UserHistory"] as List<HistoryItem> ?? new List<HistoryItem>();
            history.Add(newEntry);
            Session["UserHistory"] = history;



            return View();
        }

        [HttpPost]
        public async Task<ActionResult> VisaCheck(string passportCode, string destination)
        {
            var client = new HttpClient();

            AppDbContext appDbContext = new AppDbContext();
            ViewBag.Country = appDbContext.Country.ToList();

            if (passportCode == destination)
            {
                ViewBag.Error = "You Chose the Same Countries";
                return View();

            }

            client.DefaultRequestHeaders.Add("x-rapidapi-host", "visa-requirement.p.rapidapi.com");
            client.DefaultRequestHeaders.Add("x-rapidapi-key", "574681db1emsh45d200d93fb9f27p196cfejsn71a4f283878e");

            string url = "https://visa-requirement.p.rapidapi.com/";

            var formData = new List<KeyValuePair<string, string>>
        {
        new KeyValuePair<string, string>("passport", passportCode),
        new KeyValuePair<string, string>("destination", destination)
        };

            // Body JSON olarak ayarlanıyor
            var requestBody = new
            {
                passport = passportCode,
                destination = destination
            };

            var content = new FormUrlEncodedContent(formData);

            var response = await client.PostAsync(url, content); // <-- POST isteği yapılıyor

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "API bağlantısı başarısız.";
                return View();
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            var visaInfo = JsonConvert.DeserializeObject<VisaInfo>(responseContent);

            ViewBag.Visa = visaInfo;

            var newEntry = new HistoryItem
            {
                Type = "VisaCheck",
                Passport = passportCode,
                Destination = destination,
                Result = visaInfo.visa ?? "Unknown"
            };

            List<HistoryItem> history = Session["UserHistory"] as List<HistoryItem> ?? new List<HistoryItem>();
            history.Add(newEntry);
            Session["UserHistory"] = history;


            return View();
        }
    }

}

