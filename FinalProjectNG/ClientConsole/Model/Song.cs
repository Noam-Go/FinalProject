using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Song : BaseEntity
    {
        public string Name { get; set; }
        public Artist Artist { get; set; }
        public Album Album { get; set; }
        public Genre Genre { get; set; }
        public string FilePath { get; set; }
        public int DurationSeconds { get; set; }
        public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public Song(string name, Album album, Genre genre, string filePath, int durationSeconds, DateOnly releaseDate)
        {
            Name = name;
            if (album == null) throw new ArgumentNullException(nameof(album), "Must input valid album.");
            Artist = album.Artist;
            Album = album;
            album.Songs.Add(this);
            if (genre == null) throw new ArgumentNullException(nameof(genre), "Must input valid genre.");
            Genre = genre;
            FilePath = filePath;
            DurationSeconds = durationSeconds;
            ReleaseDate = releaseDate;
        }
    }
}
