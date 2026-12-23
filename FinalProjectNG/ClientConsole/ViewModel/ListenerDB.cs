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
        public ListenerList SelectAll()
        {
            command.CommandText = "Select * from ListenersTbl where Id in (Select Id from ListenersTbl)";
            ListenerList list = new ListenerList(base.Select());
            foreach (Listener l in list) LoadLists(l);
            return list;
        }
        public new Listener SelectById(int id)
        {
            command.CommandText = $"Select * from ListenersTbl where Id={id} and Id in (Select Id from ListenersTbl)";
            List<BaseEntity> lis = base.Select();
            if (lis.Count == 1) { Listener l = lis[0] as Listener; LoadLists(l); return l; }
            return null;
        }
        public new Listener SelectByUsername(string uname)
        {
            command.CommandText = $"Select * from ListenersTbl where Username='{uname}' and Id in (Select Id from ListenersTbl)";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1) { Listener l = list[0] as Listener; LoadLists(l); return l; }
            return null;
        }
        private void LoadLists(Listener l)
        {
            GenreDB gdb = new GenreDB();
            PlaylistDB pdb = new PlaylistDB();
            l.FavGenres = gdb.SelectByListener(l.Id);
            l.Playlists = pdb.SelectByOwner(l);
        }
        public int Insert(Listener listener)
        {
            string sqlStr = $"INSERT INTO ListenersTbl (Id) VALUES ({listener.Id})";
            return base.SaveChanges(sqlStr);
        }
        public int Delete(Listener listener)
        {
            string sqlStr = $"DELETE FROM ListenersTbl WHERE Id = {listener.Id}; Delete from ListenerFavGenresTbl where ListenerId = {listener.Id}; Delete from PlaylistsTbl where OwnerId = {listener.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
