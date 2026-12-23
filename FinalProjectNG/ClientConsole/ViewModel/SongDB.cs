using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class SongDB : BaseDB
    {
        private Dictionary<int, int> artistIds = new Dictionary<int, int>();
        private Dictionary<int, int> albumIds = new Dictionary<int, int>();
        private Dictionary<int, int> genreIds = new Dictionary<int, int>();

        protected override BaseEntity NewEntity() { return new Song(); }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Song s = entity as Song;
            s.Id = (int)reader["Id"];
            s.Name = reader["Name"].ToString();
            s.FilePath = reader["FilePath"].ToString();
            s.DurationSeconds = (int)reader["DurationSecs"];
            s.ReleaseDate = DateOnly.FromDateTime((DateTime)reader["ReleaseDate"]);
            artistIds[s.Id] = (int)reader["ArtistId"];
            genreIds[s.Id] = (int)reader["GenreId"];
            if (reader["AlbumId"] != DBNull.Value)
            {
                albumIds[s.Id] = (int)reader["AlbumId"];
            }
            return s;
        }

        private void ClearDicts()
        {
            artistIds.Clear();
            albumIds.Clear();
            genreIds.Clear();
        }

        private void LinkObjects(SongList list)
        {
            ArtistDB artistDB = new ArtistDB();
            AlbumDB albumDB = new AlbumDB();
            GenreList allGenres = new GenreDB().SelectAll();

            foreach (Song s in list)
            {
                if (artistIds.ContainsKey(s.Id))
                {
                    s.Artist = artistDB.SelectByIdBasic(artistIds[s.Id]);
                }
                if (albumIds.ContainsKey(s.Id))
                {
                    s.Album = albumDB.SelectByIdBasic(albumIds[s.Id]);
                }
                if (genreIds.ContainsKey(s.Id))
                {
                    s.Genre = allGenres.Find(g => g.Id == genreIds[s.Id]);
                }
            }
        }

        public SongList SelectAll()
        {
            ClearDicts();
            command.CommandText = "Select * from SongsTbl";
            SongList list = new SongList(base.Select());
            LinkObjects(list);
            return list;
        }

        public Song SelectById(int id)
        {
            return SelectAll().Find(s => s.Id == id);
        }

        public SongList SelectByPlaylist(int playlistId)
        {
            ClearDicts();
            command.CommandText = $"Select * from SongsTbl where Id in (Select SongId from PlaylistSongsTbl where PlaylistId={playlistId})";
            SongList list = new SongList(base.Select());
            LinkObjects(list);
            return list;
        }
        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Song song = entity as Song;
            string albumId = song.Album != null ? song.Album.Id.ToString() : "NULL";
            return $"INSERT INTO SongsTbl (Name, FilePath, DurationSecs, ReleaseDate, ArtistId, AlbumId, GenreId) " +
                   $"VALUES (N'{song.Name}', N'{song.FilePath}', {song.DurationSeconds}, '{song.ReleaseDate:yyyy-MM-dd}', {song.Artist.Id}, {albumId}, {song.Genre.Id})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Song song = entity as Song;
            string albumId = song.Album != null ? song.Album.Id.ToString() : "NULL";
            return $"UPDATE SongsTbl SET Name = N'{song.Name}', FilePath = N'{song.FilePath}', DurationSecs = {song.DurationSeconds}, " +
                   $"ReleaseDate = '{song.ReleaseDate:yyyy-MM-dd}', ArtistId = {song.Artist.Id}, AlbumId = {albumId}, GenreId = {song.Genre.Id} WHERE Id = {song.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Song song = entity as Song;
            return $"DELETE FROM PlaylistSongsTbl WHERE SongId = {song.Id}; " +
                   $"DELETE FROM SongsTbl WHERE Id = {song.Id}";
        }
    }
}
