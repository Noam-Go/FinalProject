using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Artist : User
    {
        public string StageName { get; set; }
        public string Bio { get; set; }
        public int ListenerCount { get; set; }
        public bool IsApproved { get; set; } = false;
        public AlbumList Albums { get; set; } = new AlbumList();
        public Artist(Artist a) : base(Role.Artist, a.Username, a.PasswordHash, a.Email, a.Country)
        {
            StageName = a.StageName; Bio = a.Bio; ListenerCount = a.ListenerCount;
            IsApproved = a.IsApproved; if (a.Albums != null) Albums = new AlbumList(a.Albums);
        }
        public Artist(string stageName, string bio, int listenerCount, string username,
            string password, string email, string country, AlbumList albums)
            : base(Role.Artist, username, password, email, country)
        {
            StageName = stageName;
            Bio = bio;
            ListenerCount = listenerCount;
            if (ListenerCount < 100000) IsApproved = true;
            else IsApproved = false;
            if (albums != null) Albums = new AlbumList(albums);
        }
        public Artist() : base() { }
    }
}
