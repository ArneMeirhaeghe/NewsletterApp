using Microsoft.AspNetCore.Mvc;
using NewsletterApp.Data;
using NewsletterApp.Models;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace NewsletterApp.Controllers
{
    public class NewsletterController : Controller
    {
        private readonly NewsletterContext _db;
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<NewsletterController> _logger; 

        public NewsletterController(
            NewsletterContext db,
            IHttpClientFactory httpFactory,
            IConfiguration config,
            ILogger<NewsletterController> logger) 
        {
            _db = db;
            _httpFactory = httpFactory;
            _config = config;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        public class SubscribeRequest
        {
            public string? Email { get; set; }
        }

        [HttpPost]
        [Route("newsletter/subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest req)
        {
            if (req?.Email == null)
                return BadRequest(new { success = false, message = "No email provided." });

            var email = req.Email.Trim().ToLowerInvariant();

            if (email.Length > 320)
                return BadRequest(new { success = false, message = "Email too long (max 320 chars)." });

            var emailAttr = new System.ComponentModel.DataAnnotations.EmailAddressAttribute();
            if (!emailAttr.IsValid(email))
                return BadRequest(new { success = false, message = "Invalid email format." });

            // ------------------------------
            // AbstractAPI Email Reputation check
            // ------------------------------
            var apiKey = _config.GetValue<string>("AbstractApi:ApiKey");
            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                try
                {
                    var client = _httpFactory.CreateClient();
                    var url = $"https://emailreputation.abstractapi.com/v1/?api_key={apiKey}&email={Uri.EscapeDataString(email)}";
                    var res = await client.GetAsync(url);

                    if (res.IsSuccessStatusCode)
                    {
                        var payload = await res.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(payload);
                        var root = doc.RootElement;

                        int score = root.GetProperty("reputation").GetProperty("score").GetInt32();
                        bool suspectedSpam = root.GetProperty("risk").GetProperty("is_suspected_spam").GetBoolean();
                        bool blocklisted = root.GetProperty("risk").GetProperty("is_blocklisted").GetBoolean();

                        if (score < 50)
                            return BadRequest(new { success = false, message = "Email has low reputation score." });

                        if (suspectedSpam)
                            return BadRequest(new { success = false, message = "Email is suspected as spam." });

                        if (blocklisted)
                            return BadRequest(new { success = false, message = "Email domain is blocklisted." });
                    }
                    else
                    {
                        _logger.LogWarning("AbstractAPI returned non-success status: {StatusCode}", res.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to call AbstractAPI reputation service.");
                }
            }

            var exists = await _db.Subscribers.AnyAsync(s => s.Email == email);
            if (exists)
                return Conflict(new { success = false, message = "This email is already subscribed." });

            var subscriber = new Subscriber { Email = email, CreatedAt = DateTime.UtcNow };
            _db.Subscribers.Add(subscriber);
            await _db.SaveChangesAsync();

            return Ok(new { success = true, message = "Thanks! You are subscribed." });
        }
    }
}
