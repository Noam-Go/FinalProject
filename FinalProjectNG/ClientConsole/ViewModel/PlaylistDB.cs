using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Playlist playlist = entity as Playlist;
            if (playlist == null) return;
            cmd.CommandText = "INSERT INTO PlaylistsTbl (Name, CreationDate, OwnerId) " +
                              "VALUES (@Name, @CreationDate, @OwnerId)";
            cmd.Parameters.AddWithValue("@Name", playlist.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@CreationDate", playlist.CreationDate.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@OwnerId", playlist.Owner.Id);
        }
        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Playlist playlist = entity as Playlist;
            if (playlist == null) return;
            cmd.CommandText = "UPDATE PlaylistsTbl SET Name = @Name, CreationDate = @CreationDate, " +
                              "OwnerId = @OwnerId WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Name", playlist.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@CreationDate", playlist.CreationDate.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@OwnerId", playlist.Owner.Id);
            cmd.Parameters.AddWithValue("@Id", playlist.Id);
        }
        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Playlist playlist = entity as Playlist;
            if (playlist == null) return;
            cmd.CommandText =
                "DELETE FROM PlaylistSongsTbl WHERE PlaylistId = @Id; " +
                "DELETE FROM PlaylistsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", playlist.Id);
        }
    }
}
