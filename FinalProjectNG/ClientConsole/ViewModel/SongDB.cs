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
        protected override BaseEntity NewEntity() { return new Album(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Song s = entity as Song;
            s.Id = (int)reader["Id"];
            s.Name = reader["Title"].ToString();
            ArtistDB artistDB = new ArtistDB();
            s.Artist = artistDB.SelectById((int)reader["ArtistId"]);
            AlbumDB albumDB = new AlbumDB();
            s.Album = albumDB.SelectById((int)reader["AlbumId"]);
            s.FilePath = reader["FilePath"].ToString();
            s.DurationSeconds = (int)reader["DurationSecs"];
            s.ReleaseDate = DateOnly.FromDateTime((DateTime)reader["ReleaseDate"]);
            return s;
        }
        public SongList SelectAll()
        {
            command.CommandText = "Select * from SongsTbl";
            return new SongList(base.Select());
        }
        public Song SelectById(int id)
        {
            command.CommandText = $"Select * from SongsTbl where Id={id}";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Song : null;
        }
        public Song SelectByName(string name)
        {
            command.CommandText = $"Select * from SongsTbl where Name='{name}'";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Song : null;
        }
        public int Insert(Song song)
        {
            string sqlStr = $"INSERT INTO SongsTbl (Name, ArtistId, AlbumId, FilePath, DurationSecs, ReleaseDate) VALUES (N'{song.Name}', {song.Artist?.Id ?? 0}, {song.Album?.Id ?? 0}, N'{song.FilePath}', {song.DurationSeconds}, '{song.ReleaseDate}')";
            return base.SaveChanges(sqlStr);
        }
        public int Update(Song song)
        {
            string sqlStr = $"UPDATE SongsTbl SET Name = N'{song.Name}', ArtistId = {song.Artist?.Id ?? 0}, AlbumId = {song.Album?.Id ?? 0}, FilePath = N'{song.FilePath}', DurationSecs = {song.DurationSeconds}, ReleaseDate = '{song.ReleaseDate}' WHERE Id = {song.Id}";
            return base.SaveChanges(sqlStr);
        }
        public int Delete(Song song)
        {
            string sqlStr = $"DELETE FROM SongsTbl WHERE Id = {song.Id}; DELETE FROM PlaylistSongsTbl WHERE SongId = {song.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
