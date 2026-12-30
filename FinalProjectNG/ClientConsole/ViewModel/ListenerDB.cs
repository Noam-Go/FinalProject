using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class ListenerDB : UserDB
    {
        protected override BaseEntity NewEntity() { return new Listener(); }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Listener l = entity as Listener;
            base.CreateModel(l);
            return l;
        }

        private void LoadLists(Listener l)
        {
            GenreDB genreDB = new GenreDB();
            PlaylistDB playlistDB = new PlaylistDB();
            l.FavGenres = genreDB.SelectByListener(l.Id);
            l.Playlists = playlistDB.SelectByOwner(l);
        }

        public new ListenerList SelectAll()
        {
            command.CommandText = "SELECT UsersTbl.* FROM UsersTbl INNER JOIN ListenersTbl ON UsersTbl.Id = ListenersTbl.Id";
            ListenerList list = new ListenerList(base.Select());
            foreach (Listener l in list) { LoadLists(l); }
            return list;
        }
        public async Task<ListenerList> SelectAllAsync()
        {
            command.CommandText = "SELECT *, UsersTbl.Id AS Id FROM (UsersTbl INNER JOIN ListenersTbl ON UsersTbl.Id = ListenersTbl.Id)";
            return new ListenerList(await base.SelectAsync());
        }
        public Listener SelectByIdBasic(int id)
        {
            command.CommandText = $"Select * from UsersTbl where Id={id} and Id in (Select Id from ListenersTbl)";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Listener : null;
        }

        public new Listener SelectById(int id)
        {
            Listener l = SelectByIdBasic(id);
            if (l != null) LoadLists(l);
            return l;
        }

        public new Listener SelectByUsername(string uname)
        {
            command.CommandText = $"Select * from UsersTbl where Username='{uname}' and Id in (Select Id from ListenersTbl)";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
            {
                Listener l = list[0] as Listener;
                LoadLists(l);
                return l;
            }
            return null;
        }
        public override void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                inserted.Add(new ChangeEntity(base.CreateInsertSQL, entity));
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, entity));
            }
        }

        public override void Update(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                updated.Add(new ChangeEntity(base.CreateUpdateSQL, entity));
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Listener listener = entity as Listener;
            if (listener == null) return;
            cmd.CommandText = "INSERT INTO ListenersTbl (Id) VALUES (@Id)";
            cmd.Parameters.AddWithValue("@Id", listener.Id);
        }
        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        { base.CreateUpdateSQL(entity, cmd); }
        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Listener listener = entity as Listener;
            if (listener == null) return;
            cmd.CommandText =
                "DELETE FROM ListenerFavGenresTbl WHERE ListenerId = @Id; " +
                "DELETE FROM PlaylistSongsTbl WHERE PlaylistId IN (SELECT Id FROM PlaylistsTbl WHERE OwnerId = @Id); " +
                "DELETE FROM PlaylistsTbl WHERE OwnerId = @Id; " +
                "DELETE FROM ListenersTbl WHERE Id = @Id; " +
                "DELETE FROM UsersTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", listener.Id);
        }
    }
}
