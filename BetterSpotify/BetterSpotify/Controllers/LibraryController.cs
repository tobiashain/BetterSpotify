using Microsoft.AspNetCore.Mvc;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using static System.Net.WebRequestMethods;
using BetterSpotify.Models;
using BetterSpotify.machinelearningalgorithm;
using Microsoft.VisualBasic;

namespace BetterSpotify.Controllers
{
    public class LibraryController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly Algorithm _algorithmService;

        public LibraryController(IConfiguration configuration, Algorithm algorithmService)
        {
            _configuration = configuration;
            _algorithmService = algorithmService ?? throw new ArgumentNullException(nameof(algorithmService), "AlgorithmService is required.");

        }

        private const string TokenEndpoint = "https://accounts.spotify.com/api/token";
        private const string SpotifyApiBaseUrl = "https://api.spotify.com/v1";

        private static string accessToken = "";
        private static string refreshToken = "";

        private int i = 0;
        private string apiUrl = "";

        private static string[,]? userPlaylists;
        private static string userID;


        public async Task<IActionResult> IndexAsync()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AccessResponseJson")))
            {
                return RedirectToAction("Index", "Home");
            }

            string accessTokenCheck = AccessToken();

            if (string.IsNullOrEmpty(accessTokenCheck))
            {
                return RedirectToAction("Index", "Home");
            }

            await UserData();
            await UserPlaylists();

            // Continue with the rest of the action logic
            return View("Index");
        }

        public async Task<string> UserData()
        {
            apiUrl = "https://api.spotify.com/v1/me";
            var result = await MakeRequest(apiUrl, HttpMethod.Get);

            var spotifyUserData = JsonConvert.DeserializeObject<UserData.SpotifyUserData>(result);

            // Access individual properties
            string country = spotifyUserData.Country;
            string displayName = spotifyUserData.Display_Name;
            string email = spotifyUserData.Email;

            int totalFollowers = spotifyUserData.Followers.Total;

            userID = spotifyUserData.Id;

            // Access the first image in the list
            string imageUrl = spotifyUserData.Images?.FirstOrDefault()?.Url;

            string product = spotifyUserData.Product;
            string userType = spotifyUserData.Type;
            string userUri = spotifyUserData.Uri;

            //add user data to ViewData
            ViewData["Country"] = country;
            ViewData["DisplayName"] = displayName;
            ViewData["Email"] = email;
            ViewData["TotalFollowers"] = totalFollowers;
            ViewData["UserId"] = userID;
            ViewData["ImageUrl"] = imageUrl;
            ViewData["Product"] = product;
            ViewData["UserType"] = userType;
            ViewData["UserUri"] = userUri;

            return null;
        }

        public async Task<string> UserPlaylists()
        {
            apiUrl = "https://api.spotify.com/v1/me/playlists";
            var result = await MakeRequest(apiUrl, HttpMethod.Get);

            var userPlaylistsData = JsonConvert.DeserializeObject<UserPlaylists.SpotifyUserPlaylists>(result);

            userPlaylists = new string[userPlaylistsData.total, 5];

            i = 0;
            foreach (UserPlaylists.Item playlist in userPlaylistsData.items)
            {
                if (i < userPlaylists.GetLength(0))
                {
                    userPlaylists[i, 0] = playlist.name;
                    userPlaylists[i, 1] = playlist.owner.display_name;
                    userPlaylists[i, 2] = playlist.images?.FirstOrDefault()?.url;
                    userPlaylists[i, 3] = playlist.id;
                    userPlaylists[i, 4] = playlist.uri;
                    i++;
                }
            }

            ViewData["userPlaylists"] = userPlaylists;
            return null;
        }

        public async Task<IActionResult> ShowPlaylistContent(string playlistID)
        {
            apiUrl = $"https://api.spotify.com/v1/playlists/{playlistID}?fields=description,images.url,name,owner.display_name,tracks.total,tracks.items.track.album.images.url,tracks.items.track.artists.name,tracks.items.track.name,tracks.items.track.uri,tracks.items.track.id,uri";
            var result = await MakeRequest(apiUrl, HttpMethod.Get);
            var playlist = JsonConvert.DeserializeObject<PlaylistData.SpotifyPlaylistData>(result);
            string[,]? playlistBody = new string[50, 10];
            string[]? likedTracks = new string[50];
            List<string> playlistHeader = new List<string>
            {
                playlist.name,
                playlist.owner.display_name,
                playlist.description,
                playlist.images?.FirstOrDefault()?.url,
                playlist.uri
            };
            ViewData["playlistHeader"] = playlistHeader;
            i = 0;
            foreach (PlaylistData.Item value in playlist.tracks.items)
            {
                //Limiting because of optimization
                if (i < 50)
                {
                    playlistBody[i, 0] = value.track.name;
                    playlistBody[i, 1] = value.track.artists[0].name;
                    playlistBody[i, 2] = value.track.album.images?.FirstOrDefault()?.url;
                    playlistBody[i, 3] = value.track.uri;
                    likedTracks[i] = value.track.id;
                    playlistBody[i, 5] = value.track.id;

                    i++;
                }
                else
                {
                    break;
                }
            }
            await GetLikeState(playlistBody, likedTracks, i);
            ViewData["SearchOrPlaylist"] = "Playlist";
            return View("SearchResults");
        }

        public async Task GetLikeState(string[,] searchTracks, string[] likedTracks, int i)
        {

            if (i == 0)
            {
                ViewData["searchTracks"] = "no_tracks";
            }
            else
            {
                apiUrl = "https://api.spotify.com/v1/me/tracks/contains?ids=";
                for (i = 0; i < likedTracks.GetLength(0); i++)
                {
                    if (i == 0)
                    {
                        apiUrl = apiUrl + likedTracks[i];
                    }
                    else
                    {
                        apiUrl = apiUrl + "," + likedTracks[i];
                    }
                }

                var result = await MakeRequest(apiUrl, HttpMethod.Get);
                string[] boolArray = JsonConvert.DeserializeObject<string[]>(result);
                for (i = 0; i < boolArray.GetLength(0); i++)
                {
                    searchTracks[i, 4] = boolArray[i];
                }
                ViewData["searchTracks"] = searchTracks;
            }

        }
        public async Task<IActionResult> Search(string searchTerm)
        {
            if (searchTerm == null || searchTerm == "")
            {
                ViewData["searchTracks"] = null;
                return View("SearchResults");
            }

            apiUrl = "https://api.spotify.com/v1/search?q=" + searchTerm + "&type=track&limit=50";

            var result = await MakeRequest(apiUrl, HttpMethod.Get);
            var searchTracksData = JsonConvert.DeserializeObject<TrackSearch.SpotifySearchTrack>(result);
            string[,]? searchTracks = new string[50, 6];
            string[]? likedTracks = new string[50];
            i = 0;
            foreach (TrackSearch.Item tracks in searchTracksData.tracks.items)
            {
                searchTracks[i, 0] = tracks.name;
                searchTracks[i, 1] = tracks.artists[0].name;
                searchTracks[i, 2] = tracks.album.images?.FirstOrDefault()?.url;
                searchTracks[i, 3] = tracks.uri;
                searchTracks[i, 5] = tracks.id;
                likedTracks[i] = tracks.id;

                i++;
            }

            await GetLikeState(searchTracks, likedTracks, i);
            ViewData["SearchOrPlaylist"] = "Search";
            return PartialView("SearchResults");
        }

        public async Task<string> ChangeCurrentTrack(string trackUri, int? position = null)
        {
            object? requestData = null;
            if (trackUri.StartsWith("spotify:track:"))
            {
                requestData = new
                {
                    uris = new[] { $"{trackUri}" }
                };
            }
            else
            {
                requestData = new
                {
                    context_uri = trackUri,
                };
                apiUrl = "https://api.spotify.com/v1/me/player/shuffle?state=false";
                await MakeRequest(apiUrl, HttpMethod.Put);
            }
            apiUrl = "https://api.spotify.com/v1/me/player/play";
            var requestBody = JsonConvert.SerializeObject(requestData);
            var result = await MakeRequest(apiUrl, HttpMethod.Put, requestBody);
            return null;
        }

        public async Task<string> ChangeLikeState(string state, string id)
        {
            apiUrl = $"https://api.spotify.com/v1/me/tracks?ids={id}";
            if (state == "false")
            {
                //Like if if not liked
                var result = await MakeRequest(apiUrl, HttpMethod.Put);
            }
            else
            {
                //Unlike if not liked
                var result = await MakeRequest(apiUrl, HttpMethod.Delete);
            }
            return "Success";
        }

        public async Task<IActionResult> CreatePlaylist()
        {
            string playlistName = "Playlist";
            string playlistID = "";

            bool playlistExists = false;
            for (i = 0; i < userPlaylists.GetLength(0); i++)
            {
                if (userPlaylists[i, 0] == playlistName)
                {
                    playlistExists = true;
                    playlistID = userPlaylists[i, 3];
                    break;
                }
            }

            if (!playlistExists)
            {
                apiUrl = $"https://api.spotify.com/v1/users/{userID}/playlists";
                var rData = new
                {
                    name = playlistName,
                    description = "Automated Playlist"
                };
                var rBody = JsonConvert.SerializeObject(rData);
                var re = await MakeRequest(apiUrl, HttpMethod.Post, rBody);
            }

            apiUrl = $"https://api.spotify.com/v1/playlists/{playlistID}/tracks?uris=";
            Algorithm algorithm = new Algorithm();
            List<string> data = await algorithm.Start();
            for (i = 0; i < data.Count; i++)
            {
                if (i == 0)
                {
                    apiUrl = apiUrl + data[i];
                }
                else
                {
                    apiUrl = apiUrl + "," + data[i];
                }
            }
            await MakeRequest(apiUrl, HttpMethod.Post);
            await UserPlaylists();
            return PartialView("UserPlaylist");
        }

        private async Task<string> MakeRequest(string apiUrl, HttpMethod method, string? requestBody = null)
        {
            using (HttpClient client = new HttpClient())
            {
                // Set the authorization header
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                try
                {
                    // Create the request message
                    HttpRequestMessage request = new HttpRequestMessage(method, apiUrl);

                    if (requestBody != null)
                    {
                        request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                    }

                    // Make the request
                    HttpResponseMessage response = await client.SendAsync(request);

                    // Check if the request was successful (HTTP status code 2xx)
                    if (response.IsSuccessStatusCode)
                    {
                        // Parse and display the user data
                        string responseData = await response.Content.ReadAsStringAsync();
                        return responseData;
                    }
                    else
                    {
                        Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                }
                return null;
            }
        }


        public static async Task<HttpResponseMessage> RequestforAlgorithm(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                // Set the authorization header
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                try
                {
                    // Create the request message
                    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);

                    // Make the request
                    HttpResponseMessage response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        return response;
                    }
                    else
                    {
                        Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                }
                return null;
            }
        }


        public string AccessToken()
        {
            // Retrieve the access token and refresh token from session
            string accessResponseJson = HttpContext.Session.GetString("AccessResponseJson");

            JObject jsonResponse = JsonConvert.DeserializeObject<JObject>(accessResponseJson);

            //if null then return to home
            if (jsonResponse["access_token"] == null)
            {
                return accessToken = null;
            }

            //try catch to get the access token and refresh token
            try
            {
                accessToken = jsonResponse["access_token"].ToString();
                refreshToken = jsonResponse["refresh_token"].ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");

                return accessToken = null;
            }


            //set the access token in session var
            HttpContext.Session.SetString("AccessToken", accessToken);

            //set the refresh token in session var
            HttpContext.Session.SetString("RefreshToken", refreshToken);

            // Check if the access token is not available or has expired
            if (string.IsNullOrEmpty(accessToken) || IsAccessTokenExpired())
            {
                // Attempt to refresh the access token using the refresh token
                if (!string.IsNullOrEmpty(refreshToken))
                {
                    accessToken = RefreshAccessToken(refreshToken);
                    if (!string.IsNullOrEmpty(accessToken))
                    {
                        // Update the session with the new access token
                        HttpContext.Session.SetString("AccessToken", accessToken);
                    }
                }

                // If refresh fails or there is no refresh token, redirect to the home page
            }

            //SessionVars to ViewData
            ViewData["AccessToken"] = HttpContext.Session.GetString("AccessToken");

            return accessToken;
        }

        //REFRESH TOKEN METHODS

        private bool IsAccessTokenExpired()
        {
            // Add logic to check if the access token has expired
            // You can compare the current time with the expiration time stored in the session
            // For simplicity, assume the token is expired if it's not present
            return string.IsNullOrEmpty(HttpContext.Session.GetString("AccessToken"));
        }

        private string RefreshAccessToken(string refreshToken)
        {
            using (var httpClient = new HttpClient())
            {
                var authOptions = new
                {
                    grant_type = "refresh_token",
                    refresh_token = refreshToken,
                    client_id = _configuration["SpotifyAPIConfig:ClientId"],
                    client_secret = _configuration["SpotifyAPIConfig:ClientSecret"]
                };

                var content = new StringContent(JsonConvert.SerializeObject(authOptions), Encoding.UTF8, "application/json");

                var response = httpClient.PostAsync(TokenEndpoint, content).Result;
                var responseContent = response.Content.ReadAsStringAsync().Result;

                if (response.IsSuccessStatusCode)
                {
                    var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(responseContent);
                    return tokenResponse?.access_token;
                }

                // Handle the case when refresh token fails (log error, etc.)
                return null;
            }
        }


        // Action method to handle the shuffle state sent from JavaScript
        // get the shuffle state and handle algoritm class
        [HttpPost]
        public async Task<IActionResult> ShuffleInRecommendations([FromBody] ShuffleRequest request)
        {
            try
            {
                if (request.ShuffleState)
                {
                    // Start the algorithm service
                    await _algorithmService.Start();
                }

                // Return to the Index
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Log the exception or handle it appropriately
                return StatusCode(500, "An error occurred while processing the request.");
            }
        }

        // Model class to represent the JSON data sent from JavaScript
        public class ShuffleRequest
        {
            public bool ShuffleState { get; set; }
        }

        private class TokenResponse
        {
            public string access_token { get; set; }
            public string token_type { get; set; }
            public int expires_in { get; set; }
            public string refresh_token { get; set; }
        }
    }
}