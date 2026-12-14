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
        public bool IsApproved { get; set; }
        public Artist(Artist a) : base(Role.Artist, a.Username, a.PasswordHash, a.Email, a.Country)
        { StageName = a.StageName; Bio = a.Bio; ListenerCount = a.ListenerCount; IsApproved = a.IsApproved; }
        public Artist(string stageName, string bio, int listenerCount, bool isApproved, string username, string password, string email, string country)
            : base(Role.Artist, username, password, email, country)
        {
            StageName = stageName;
            Bio = bio;
            ListenerCount = listenerCount;
            if (ListenerCount < 100000) IsApproved = true;
            else IsApproved = false;
        }
    }
}
