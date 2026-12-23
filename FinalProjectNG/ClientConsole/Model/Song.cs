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
            Album = album ?? throw new ArgumentNullException(nameof(album), "Must input valid album.");
            Artist = album.Artist;
            album.Songs.Add(this);
            Genre = genre ?? throw new ArgumentNullException(nameof(genre), "Must input valid genre.");
            FilePath = filePath;
            DurationSeconds = durationSeconds;
            ReleaseDate = releaseDate;
        }
        public Song() { }
    }
}
