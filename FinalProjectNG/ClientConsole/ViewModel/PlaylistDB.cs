using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class PlaylistDB : BaseDB
    {
        protected override BaseEntity NewEntity() { return new Playlist(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Playlist p = entity as Playlist;
            p.Id = (int)reader["Id"];
            p.Name = reader["Name"].ToString();
            p.CreationDate = DateOnly.FromDateTime((DateTime)reader["CreationDate"]);
            ListenerDB listenerDB = new ListenerDB();
            p.Owner = listenerDB.SelectById((int)reader["OwnerId"]);
            return p;
        }
        public PlaylistList SelectAll()
        {
            command.CommandText = "Select * from PlaylistsTbl";
            PlaylistList list = new PlaylistList(base.Select());
            return list;
        }
        public PlaylistList SelectByOwner(Listener owner)
        {
            command.CommandText = $"Select * from PlaylistsTbl where OwnerId={owner.Id}";
            PlaylistList list = new PlaylistList(base.Select());
            return list;
        }
        public int Insert(Playlist playlist)
        {
            string sqlStr = $"INSERT INTO PlaylistsTbl (Name, CreationDate, OwnerId) VALUES (N'{playlist.Name}', '{playlist.CreationDate}', {playlist.Owner?.Id ?? 0})";
            return base.SaveChanges(sqlStr);
        }
        public int Update(Playlist playlist)
        {
            string sqlStr = $"UPDATE PlaylistsTbl SET Name = N'{playlist.Name}', CreationDate = '{playlist.CreationDate}', OwnerId = {playlist.Owner?.Id ?? 0} WHERE Id = {playlist.Id}";
            return base.SaveChanges(sqlStr);
        }
        public int Delete(Playlist playlist)
        {
            string sqlStr = $"DELETE FROM PlaylistsTbl WHERE Id = {playlist.Id}; DELETE FROM PlaylistSongsTbl WHERE PlaylistId = {playlist.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
