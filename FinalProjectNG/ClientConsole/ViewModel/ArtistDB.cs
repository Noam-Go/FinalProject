using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class ArtistDB : UserDB
    {
        protected override BaseEntity NewEntity() { return new Artist(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Artist a = entity as Artist;

            return a;
        }
        public ArtistList SelectAll()
        {
            command.CommandText = "Select * from UsersTbl";
            return new ArtistList(base.Select());
        }
        public Artist SelectById(int id)
        {
            command.CommandText = $"Select * from UsersTbl where Id={id}";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Artist : null;
        }
        public Artist SelectByUsername(string uname)
        {
            command.CommandText = $"Select * from UsersTbl where Username='{uname}'";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Artist : null;
        }
        public int Insert(Artist artist)
        {
            string sqlStr = $"INSERT INTO ArtistsTbl (StageName, Bio) VALUES (N'{artist.StageName}', N'{artist.Bio}')";
            return base.SaveChanges(sqlStr);
        }
        public int Update(Artist artist)
        {
            string sqlStr = $"UPDATE ArtistsTbl SET StageName = N'{artist.StageName}', Bio = N'{artist.Bio}' WHERE Id = {artist.Id}";
            return base.SaveChanges(sqlStr);
        }
        public int Delete(Artist artist)
        {
            string sqlStr = $"DELETE FROM ArtistsTbl WHERE Id = {artist.Id}; Delete from AlbumsTbl where ArtistId = {artist.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
