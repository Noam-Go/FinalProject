using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
            albumIds[s.Id] = (int)reader["AlbumId"];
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
        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Song song = entity as Song;
            if (song == null) return;
            cmd.CommandText = "INSERT INTO SongsTbl (Name, FilePath, DurationSecs, ReleaseDate, ArtistId, AlbumId, GenreId) " +
                              "VALUES (@Name, @FilePath, @DurationSecs, @ReleaseDate, @ArtistId, @AlbumId, @GenreId)";
            cmd.Parameters.AddWithValue("@Name", song.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@FilePath", song.FilePath ?? string.Empty);
            cmd.Parameters.AddWithValue("@DurationSecs", song.DurationSeconds);
            cmd.Parameters.AddWithValue("@ReleaseDate", song.ReleaseDate.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@ArtistId", song.Artist.Id);
            cmd.Parameters.AddWithValue("@AlbumId", (object)song.Album?.Id ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GenreId", song.Genre.Id);
        }
        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Song song = entity as Song;
            if (song == null) return;
            cmd.CommandText = "UPDATE SongsTbl SET Name = @Name, FilePath = @FilePath, DurationSecs = @DurationSecs, " +
                "ReleaseDate = @ReleaseDate, ArtistId = @ArtistId, AlbumId = @AlbumId, GenreId = @GenreId WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Name", song.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@FilePath", song.FilePath ?? string.Empty);
            cmd.Parameters.AddWithValue("@DurationSecs", song.DurationSeconds);
            cmd.Parameters.AddWithValue("@ReleaseDate", song.ReleaseDate.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@ArtistId", song.Artist.Id);
            cmd.Parameters.AddWithValue("@AlbumId", (object)song.Album?.Id ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GenreId", song.Genre.Id);
            cmd.Parameters.AddWithValue("@Id", song.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Song song = entity as Song;
            if (song == null) return;
            cmd.CommandText = "DELETE FROM PlaylistSongsTbl WHERE SongId = @Id; DELETE FROM SongsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", song.Id);
        }
    }
}
