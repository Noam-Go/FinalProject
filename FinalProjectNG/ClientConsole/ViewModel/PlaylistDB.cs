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
        private Dictionary<int, int> ownerIds = new Dictionary<int, int>();

        protected override BaseEntity NewEntity() { return new Playlist(); }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Playlist p = entity as Playlist;
            p.Id = (int)reader["Id"];
            p.Name = reader["Name"].ToString();
            p.CreationDate = DateOnly.FromDateTime((DateTime)reader["CreationDate"]);
            ownerIds[p.Id] = (int)reader["OwnerId"];
            return p;
        }

        private void LoadSongs(Playlist p)
        {
            SongDB songDB = new SongDB();
            p.Songs = songDB.SelectByPlaylist(p.Id);
        }

        public PlaylistList SelectAll()
        {
            ownerIds.Clear();
            command.CommandText = "Select * from PlaylistsTbl";
            PlaylistList list = new PlaylistList(base.Select());

            ListenerDB listenerDB = new ListenerDB();
            foreach (Playlist p in list)
            {
                if (ownerIds.ContainsKey(p.Id))
                {
                    p.Owner = listenerDB.SelectByIdBasic(ownerIds[p.Id]);
                }
                LoadSongs(p);
            }
            return list;
        }

        public Playlist SelectById(int id)
        {
            ownerIds.Clear();
            command.CommandText = $"Select * from PlaylistsTbl where Id={id}";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
            {
                Playlist p = list[0] as Playlist;
                if (ownerIds.ContainsKey(p.Id))
                {
                    ListenerDB listenerDB = new ListenerDB();
                    p.Owner = listenerDB.SelectByIdBasic(ownerIds[p.Id]);
                }
                LoadSongs(p);
                return p;
            }
            return null;
        }

        public PlaylistList SelectByOwner(Listener owner)
        {
            ownerIds.Clear();
            command.CommandText = $"Select * from PlaylistsTbl where OwnerId={owner.Id}";
            PlaylistList list = new PlaylistList(base.Select());
            foreach (Playlist p in list)
            {
                p.Owner = owner;
                LoadSongs(p);
            }
            return list;
        }
        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Playlist playlist = entity as Playlist;
            return $"INSERT INTO PlaylistsTbl (Name, CreationDate, OwnerId) " +
                   $"VALUES (N'{playlist.Name}', '{playlist.CreationDate:yyyy-MM-dd}', {playlist.Owner.Id})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Playlist playlist = entity as Playlist;
            return $"UPDATE PlaylistsTbl SET Name = N'{playlist.Name}', CreationDate = '{playlist.CreationDate:yyyy-MM-dd}', " +
                   $"OwnerId = {playlist.Owner.Id} WHERE Id = {playlist.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Playlist playlist = entity as Playlist;
            return $"DELETE FROM PlaylistSongsTbl WHERE PlaylistId = {playlist.Id}; " +
                   $"DELETE FROM PlaylistsTbl WHERE Id = {playlist.Id}";
        }
    }
}
