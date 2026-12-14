using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Album : BaseEntity
    {
        public string Name { get; set; }
        public ReleaseType ReleaseType { get; set; } = ReleaseType.Album;
        public Artist Artist { get; set; }
        public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public SongList Songs { get; set; } = new SongList();
        public Album(string name, ReleaseType releaseType, Artist artist, DateOnly releaseDate)
        {
            Name = name;
            ReleaseType = releaseType;
            if (artist == null) throw new ArgumentNullException(nameof(artist), "Must input valid artist.");
            Artist = artist;
            artist.Albums.Add(this);
            ReleaseDate = releaseDate;
        }
    }
    public enum ReleaseType { Single, EP, Album }
}
