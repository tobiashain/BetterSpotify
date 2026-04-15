#region "User Playlists"

namespace UserPlaylists
{
    public class SpotifyUserPlaylists
    {
        public string href { get; set; }
        public int limit { get; set; }
        public object next { get; set; }
        public int offset { get; set; }
        public object previous { get; set; }
        public int total { get; set; }
        public Item[] items { get; set; }
    }

    public class Item
    {
        public bool collaborative { get; set; }
        public string description { get; set; }
        public External_Urls external_urls { get; set; }
        public string href { get; set; }
        public string id { get; set; }
        public Image[] images { get; set; }
        public string name { get; set; }
        public Owner owner { get; set; }
        public bool _public { get; set; }
        public string snapshot_id { get; set; }
        public Tracks tracks { get; set; }
        public string type { get; set; }
        public string uri { get; set; }
        public object primary_color { get; set; }
    }

    public class External_Urls
    {
        public string spotify { get; set; }
    }

    public class Owner
    {
        public External_Urls1 external_urls { get; set; }
        public string href { get; set; }
        public string id { get; set; }
        public string type { get; set; }
        public string uri { get; set; }
        public string display_name { get; set; }
    }

    public class External_Urls1
    {
        public string spotify { get; set; }
    }

    public class Tracks
    {
        public string href { get; set; }
        public int total { get; set; }
    }

    public class Image
    {
        public string url { get; set; }
        public int? height { get; set; }
        public int? width { get; set; }
    }
}

#endregion
#region "Playlist Data"

namespace PlaylistData
{

    public class SpotifyPlaylistData
    {
        public string description { get; set; }
        public PlaylistImage[] images { get; set; }
        public string name { get; set; }
        public Owner owner { get; set; }
        public Tracks tracks { get; set; }
        public string uri { get; set; }
    }

    public class Owner
    {
        public string display_name { get; set; }
    }

    public class Tracks
    {
        public Item[] items { get; set; }
        public int total { get; set; }
    }

    public class Item
    {
        public Track track { get; set; }
    }

    public class Track
    {
        public Album album { get; set; }
        public Artist[] artists { get; set; }
        public string name { get; set; }
        public string uri { get; set; }
        public string id { get; set; }
    }

    public class Album
    {
        public AlbumImage[] images { get; set; }
    }

    public class AlbumImage
    {
        public string url { get; set; }
    }

    public class Artist
    {
        public string name { get; set; }
    }

    public class PlaylistImage
    {
        public string url { get; set; }
    }

}
#endregion
#region "User Data"
namespace UserData
{
    public class SpotifyUserData
    {
        public string Country { get; set; }
        public string Display_Name { get; set; }
        public string Email { get; set; }

        public ExplicitContent Explicit_Content { get; set; }

        public ExternalUrls External_Urls { get; set; }

        public Followers Followers { get; set; }

        public string Href { get; set; }
        public string Id { get; set; }

        public List<ImageObject> Images { get; set; }

        public string Product { get; set; }
        public string Type { get; set; }
        public string Uri { get; set; }
    }

    public class ExplicitContent
    {
        public bool Filter_Enabled { get; set; }
        public bool Filter_Locked { get; set; }
    }

    public class ExternalUrls
    {
        public string Spotify { get; set; }
    }

    public class Followers
    {
        public string Href { get; set; }
        public int Total { get; set; }
    }

    public class ImageObject
    {
        public string Url { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
    }
}

#endregion
#region "Search"
namespace TrackSearch
{

    public class SpotifySearchTrack
    {
        public Tracks tracks { get; set; }
    }

    public class Tracks
    {
        public string href { get; set; }
        public int limit { get; set; }
        public string next { get; set; }
        public int offset { get; set; }
        public object previous { get; set; }
        public int total { get; set; }
        public Item[] items { get; set; }
    }

    public class Item
    {
        public Album album { get; set; }
        public Artist1[] artists { get; set; }
        public string[] available_markets { get; set; }
        public int disc_number { get; set; }
        public int duration_ms { get; set; }
        public bool _explicit { get; set; }
        public External_Ids external_ids { get; set; }
        public External_Urls2 external_urls { get; set; }
        public string href { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public int popularity { get; set; }
        public string preview_url { get; set; }
        public int track_number { get; set; }
        public string type { get; set; }
        public string uri { get; set; }
        public bool is_local { get; set; }
    }

    public class Album
    {
        public string album_type { get; set; }
        public int total_tracks { get; set; }
        public string[] available_markets { get; set; }
        public External_Urls external_urls { get; set; }
        public string href { get; set; }
        public string id { get; set; }
        public Image[] images { get; set; }
        public string name { get; set; }
        public string release_date { get; set; }
        public string release_date_precision { get; set; }
        public string type { get; set; }
        public string uri { get; set; }
        public Artist[] artists { get; set; }
    }

    public class External_Urls
    {
        public string spotify { get; set; }
    }

    public class Image
    {
        public string url { get; set; }
        public int height { get; set; }
        public int width { get; set; }
    }

    public class Artist
    {
        public External_Urls1 external_urls { get; set; }
        public string href { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string uri { get; set; }
    }

    public class External_Urls1
    {
        public string spotify { get; set; }
    }

    public class External_Ids
    {
        public string isrc { get; set; }
    }

    public class External_Urls2
    {
        public string spotify { get; set; }
    }

    public class Artist1
    {
        public External_Urls3 external_urls { get; set; }
        public string href { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string uri { get; set; }
    }

    public class External_Urls3
    {
        public string spotify { get; set; }
    }

}

#endregion