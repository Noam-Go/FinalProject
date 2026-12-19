using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Playlist : BaseEntity
    {
        public string Name { get; set; }
        public Listener Owner { get; set; }
        public SongList Songs { get; set; } = new SongList();
        public DateOnly CreationDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public Playlist(string name, Listener owner, DateOnly creationDate)
        {
            Name = name;
            Owner = owner ?? throw new ArgumentNullException(nameof(owner), "Must input valid user.");
            CreationDate = creationDate;
            owner.Playlists.Add(this);
        }
        public Playlist() { }
    }
}
