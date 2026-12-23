using Model;
using System;
using System.Collections.Generic;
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
            command.CommandText = "Select * from UsersTbl where Id in (Select Id from ListenersTbl)";
            ListenerList list = new ListenerList(base.Select());
            foreach (Listener l in list)
            {
                LoadLists(l);
            }
            return list;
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
        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Listener listener = entity as Listener;
            return $"INSERT INTO ListenersTbl (Username, Email) VALUES (N'{listener.Username}', N'{listener.Email}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity) { return ""; }
        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Listener listener = entity as Listener;
            return $"DELETE FROM ListenersTbl WHERE Id = {listener.Id}; Delete from ListenerFavGenresTbl where ListenerId = {listener.Id}";
        }
    }
}
