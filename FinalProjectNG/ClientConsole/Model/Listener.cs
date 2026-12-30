using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Listener : User
    {
        public GenreList FavGenres { get; set; } = new GenreList();
        public PlaylistList Playlists { get; set; } = new PlaylistList();
        public Listener(GenreList favGenres, PlaylistList playlists, string username, string password, string email, string country)
            : base(Role.Listener, username, password, email, country)
        { if (favGenres != null) FavGenres = new GenreList(favGenres); if (playlists != null) Playlists = new PlaylistList(playlists); }
        public Listener(Listener l) : base(Role.Listener, l.Username, l.PasswordHash, l.Email, l.Country)
        {
            Id = l.Id;
            if (l.FavGenres != null) FavGenres = new GenreList(l.FavGenres);
            if (l.Playlists != null) Playlists = new PlaylistList(l.Playlists);
        }
        public Listener() : base() { Role = Role.Listener; }
    }
}
