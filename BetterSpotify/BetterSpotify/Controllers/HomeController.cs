using BetterSpotify.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace BetterSpotify.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        
        private const string RedirectUri = "https://127.0.0.1:8081/";
        private const string Scope = "user-read-private user-read-email streaming user-read-playback-state user-modify-playback-state playlist-read-private playlist-modify-public playlist-modify-private user-library-read user-library-modify user-top-read user-read-recently-played ";
        private const string AuthorizeEndpoint = "https://accounts.spotify.com/authorize";
        private const string TokenEndpoint = "https://accounts.spotify.com/api/token";


        public async Task<IActionResult> Index()
        {
            string AccessResponseJson = HttpContext.Session.GetString("AccessResponseJson");

            // Check if the authorization code is present in the query parameters
            string code = HttpContext.Request.Query["code"];
            if (!string.IsNullOrEmpty(code))
            {
                // Authorization code is present, proceed with exchanging it for an access token
                string codeVerifier = HttpContext.Session.GetString("CodeVerifier");
                AccessResponseJson = await ExchangeCodeForAccessToken(code, codeVerifier);

                // Store the access token in session
                HttpContext.Session.SetString("AccessResponseJson", AccessResponseJson);

                // Redirect to remove the authorization code from the URL
                return RedirectToAction("Index", "Home");

            }

            // Check if accessToken is available and not empty
            if (!string.IsNullOrEmpty(AccessResponseJson))
            {
                // Redirect to the Library controller and pass the accessToken as a query parameter
                return RedirectToAction("Index", "Library");
            }

            return View("Index", AccessResponseJson);
        }


        public ActionResult Authorize()
        {
            Console.WriteLine("Authorize");

            // Step 1: Code Verifier generation
            string codeVerifier = GenerateRandomString(64);

            // Step 2: Code Challenge generation
            string codeChallenge = GenerateCodeChallenge(codeVerifier).Result;

            // Store code verifier locally for later use
            HttpContext.Session.SetString("CodeVerifier", codeVerifier);

            // Step 3: Redirect to Spotify authorization page
            var authUrl = new UriBuilder(AuthorizeEndpoint);
            var queryParams = System.Web.HttpUtility.ParseQueryString(string.Empty);

            queryParams["response_type"] = "code";
            queryParams["client_id"] = _configuration["SpotifyAPIConfig:ClientId"];
            queryParams["scope"] = Scope;
            queryParams["code_challenge_method"] = "S256";
            queryParams["code_challenge"] = codeChallenge;
            queryParams["redirect_uri"] = RedirectUri;

            authUrl.Query = queryParams.ToString();

            return Redirect(authUrl.Uri.ToString());
        }

        private string GenerateRandomString(int length)
        {
            const string possible = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            var stringBuilder = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                stringBuilder.Append(possible[random.Next(possible.Length)]);
            }

            return stringBuilder.ToString();
        }

        private async Task<string> GenerateCodeChallenge(string codeVerifier)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(codeVerifier));
                string base64Encoded = Base64UrlEncode(hashedBytes);
                return base64Encoded.TrimEnd('=');
            }
        }

        private string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }

        private async Task<string> ExchangeCodeForAccessToken(string code, string codeVerifier)
        {
            using (var httpClient = new HttpClient())
            {
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("client_id", _configuration["SpotifyAPIConfig:ClientId"]),
                    new KeyValuePair<string, string>("grant_type", "authorization_code"),
                    new KeyValuePair<string, string>("code", code),
                    new KeyValuePair<string, string>("redirect_uri", RedirectUri),
                    new KeyValuePair<string, string>("code_verifier", codeVerifier),
                });

                var response = await httpClient.PostAsync(TokenEndpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                // Parse the responseContent to extract the access token
                // Handle errors appropriately
                return responseContent;
            }
        }

        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}

        //public IActionResult Index()
        //{
        //    return View();
        //}

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}