using BetterSpotify.Controllers;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BetterSpotify.Controllers;
using Newtonsoft.Json;
using static BetterSpotify.machinelearningalgorithm.Algorithm;

namespace BetterSpotify.machinelearningalgorithm
{
    public class Algorithm
    {
        //Start() get data, compare user data, check similarity in spotify's algorithm data and return the best match 10 top songs
        public async Task<List<string>> Start()
        {
            //Get user data
            var userData = await GetUserData();

            ////print userData artists
            //foreach (var artist in userData.TopArtists)
            //{
            //    Console.WriteLine(artist.Name);
            //}

            //make list of recommendations
            var recommendations = new List<string>();

            //Get data from Spotify's API
            recommendations = await GetSpotifyDataReccomendations(userData);

            ////print recommendations
            //foreach (var recommendation in recommendations)
            //{
            //    Console.WriteLine(recommendation);
            //}

            //Return the best matches
            return recommendations;
        }


        //GetUserData() get user data (last ten songs + user's favorite songs [liked])
        public async Task<UserData> GetUserData()
        {
            var userData = new UserData();

            var recentlyPlayedSongs = await GetRecentlyPlayedSongs();
            var savedTracks = await GetSavedTracks();

            //var topArtists = await GetTopArtists();
            //userData.TopArtists = topArtists;

            var musicData = new List<MusicData>();

            var recentlyPlayedMusicData = recentlyPlayedSongs.Select(song => new MusicData
            {
                Url = song.Url,
                Artist = song.Artist,
                Genre = song.Genre
            });
            musicData.AddRange(recentlyPlayedMusicData);

            var savedTracksMusicData = savedTracks.Select(track => new MusicData
            {
                Url = track.Url,
                Artist = track.Artist,
                Genre = track.Genre
            });
            musicData.AddRange(savedTracksMusicData);

            //Sort music data by artist
            musicData = musicData.OrderBy(music => music.Artist).ToList();

            //Count the number of songs by each artist stored in a Dictionary
            var artistCount = new Dictionary<string, int>();
            foreach (var music in musicData)
            {
                if (artistCount.ContainsKey(music.Artist))
                {
                    artistCount[music.Artist]++;
                }
                else
                {
                    artistCount[music.Artist] = 1;
                }
            }

            //get the top 5 artists
            var topArtists = artistCount.OrderByDescending(pair => pair.Value).Take(5).Select(pair => pair.Key).ToList();

            //add top artists to userData
            userData.TopArtists = topArtists.Select(artist => new Artist
            {
                Name = artist
            }).ToList();

            //Sort music data by genre
            musicData = musicData.OrderBy(music => music.Genre).ToList();

            //print only unique genres
            var uniqueGenres = new HashSet<string>();
            foreach (var music in musicData)
            {
                if (music.Genre != null)
                {
                    foreach (var genre in music.Genre)
                    {
                        uniqueGenres.Add(genre);
                    }
                }
            }

            //get the top 5 genres
            var topGenres = uniqueGenres.OrderByDescending(genre => genre.Length).Take(5).ToList();

            //add top genres to userData
            userData.TopGenres = topGenres;

            return userData;
        }

        private async Task<List<Song>> GetRecentlyPlayedSongs()
        {
            var url = "https://api.spotify.com/v1/me/player/recently-played?limit=50";
            var response = await SendRequest(url);
            var jsonResponse = await response.Content.ReadAsStringAsync();

            dynamic jsonObject = JsonConvert.DeserializeObject(jsonResponse);

            var songs = new List<Song>();

            // Loop through items in the JSON response
            foreach (var item in jsonObject.items)
            {
                // Extract URL and artist information
                string trackUrl = item.track.external_urls.spotify;
                string artist = item.track.artists[0].id;

                List<string> genre = new List<string>();

                //check if genre exists else set to empty list
                if (item.track.artists[0].genres != null)
                {
                    genre = item.track.artists[0].genres.ToObject<List<string>>();
                }
                else
                {
                    genre = null;
                }

                // Create Song object and add to list
                var song = new Song { 
                    Url = trackUrl, 
                    Artist = artist,
                    Genre = genre
                };
                songs.Add(song);
            }

            return songs;
        }

        private async Task<List<Track>> GetSavedTracks()
        {
            var url = "https://api.spotify.com/v1/me/tracks?limit=50";
            var response = await SendRequest(url);
            var jsonResponse = await response.Content.ReadAsStringAsync();

            dynamic jsonObject = JsonConvert.DeserializeObject(jsonResponse);

            var tracks = new List<Track>();

            // Loop through items in the JSON response
            foreach (var item in jsonObject.items)
            {
                // Extract URL and artist information
                string trackUrl = item.track.external_urls.spotify;
                string artist = item.track.artists[0].id;

                List<string> genre = new List<string>();

                //check if genre exists else set to empty list
                if (item.track.artists[0].genres != null)
                {
                    genre = item.track.artists[0].genres.ToObject<List<string>>();
                }
                else
                {
                    genre = null;
                }

                // Create Song object and add to list
                var track = new Track {
                    Url = trackUrl,
                    Artist = artist,
                    Genre = genre
                };
                tracks.Add(track);
            }

            return tracks;
        }



        //private async Task<List<Artist>> GetTopArtists()
        //{
        //    var url = "https://api.spotify.com/v1/me/top/artists";
        //    var response = await SendRequest(url);
        //    var jsonResponse = await response.Content.ReadAsStringAsync();
        //    var responseObject = JsonSerializer.Deserialize<TopArtistsResponse>(jsonResponse);

        //    return responseObject.Items;
        //}


        //make request to spotify's API and get the accessToken from GetAccessToekn() in LibraryController.cs
        private async Task<HttpResponseMessage> SendRequest(string url)
        {
            var response = await LibraryController.RequestforAlgorithm(url);

            return response;
        }

        private async Task<List<string>> GetSpotifyDataReccomendations(UserData userData)
        {
            //get userData artists and make it to a string "seed_artists" and "seed_genres" seperated by commas
            var seedArtists = string.Join(",", userData.TopArtists.Select(artist => artist.Name));
            var seedGenres = string.Join(",", userData.TopGenres);

            //check if seeds are empty and set them to null
            if (seedArtists == "")
            {
                seedArtists = null;
            }

            if (seedGenres == "")
            {
                seedGenres = null;
            }

            //create url for spotify's API with https://api.spotify.com/v1/recommendations?limit=10&seed_artists=&seed_genres=
            var url = "https://api.spotify.com/v1/recommendations?limit=10";
            if (seedArtists != null)
            {
                url += "&seed_artists=" + seedArtists;
            }
            if (seedGenres != null)
            {
                url += "&seed_genres=" + seedGenres;
            }

            //make request to spotify's API
            var response = await LibraryController.RequestforAlgorithm(url);

            //filter response to get only the uri of the songs
            var jsonResponse = await response.Content.ReadAsStringAsync();

            dynamic jsonObject = JsonConvert.DeserializeObject(jsonResponse);

            var recommendations = new List<string>();

            foreach (var track in jsonObject.tracks)
            {
                string uri = track.uri;
                recommendations.Add(uri);
            }

            return recommendations;
        }

        public class UserData
        {
            public List<Song> RecentlyPlayedSongs { get; set; }

            public List<Track> SavedTracks { get; set; }

            public List<Artist> TopArtists { get; set; }

            public List<MusicData> MusicData { get; set; }

            public List<string> TopGenres { get; set; }
        }

        public class Song
        {
            public string Url { get; set; }
            public string Artist { get; set; }
            public List<string> Genre { get; set; }
        }

        public class Track
        {
            public string Url { get; set; }
            public string Artist { get; set; }
            public List<string> Genre { get; set; }
        }

        public class Artist
        {
            public string Name { get; set; }
            public List<string> Genres { get; set; }
        }

        public class MusicData
        {
            public string Url { get; set; }
            public string Artist { get; set; }
            public List<string> Genre { get; set; }
        }
    }
}