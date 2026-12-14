using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Listener : User
    {
        public GenreList FavGenres { get; set; }
        public Listener(GenreList favGenres, string username, string password, string email, string country)
            : base(Role.Listener, username, password, email, country)
        { FavGenres = favGenres; }
    }
}
