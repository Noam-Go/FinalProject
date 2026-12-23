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
            base.CreateModel(a);
            a.StageName = reader["StageName"].ToString();
            a.Bio = reader["Bio"].ToString();
            a.ListenerCount = (int)reader["ListenerCount"];
            a.IsApproved = (bool)reader["IsApproved"];
            return a;
        }

        public new ArtistList SelectAll()
        {
            command.CommandText =
                "Select UsersTbl.*, ArtistsTbl.StageName, ArtistsTbl.Bio, ArtistsTbl.ListenerCount, ArtistsTbl.IsApproved " +
                "from UsersTbl inner join ArtistsTbl on UsersTbl.Id = ArtistsTbl.Id";
            ArtistList list = new ArtistList(base.Select());

            AlbumDB albumDB = new AlbumDB();
            foreach (Artist a in list)
            {
                a.Albums = albumDB.SelectByArtist(a);
            }
            return list;
        }

        public Artist SelectByIdBasic(int id)
        {
            command.CommandText =
                "Select UsersTbl.*, ArtistsTbl.StageName, ArtistsTbl.Bio, ArtistsTbl.ListenerCount, ArtistsTbl.IsApproved " +
                $"from UsersTbl inner join ArtistsTbl on UsersTbl.Id = ArtistsTbl.Id where UsersTbl.Id={id}";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Artist : null;
        }

        public new Artist SelectById(int id)
        {
            return SelectAll().Find(a => a.Id == id);
        }

        public new Artist SelectByUsername(string uname)
        {
            command.CommandText =
                "Select UsersTbl.*, ArtistsTbl.StageName, ArtistsTbl.Bio, ArtistsTbl.ListenerCount, ArtistsTbl.IsApproved " +
                $"from UsersTbl inner join ArtistsTbl on UsersTbl.Id = ArtistsTbl.Id where UsersTbl.Username='{uname}'";
            List<BaseEntity> l = base.Select();
            if (l.Count == 1)
            {
                Artist a = l[0] as Artist;
                AlbumDB albumDB = new AlbumDB();
                a.Albums = albumDB.SelectByArtist(a);
                return a;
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
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, entity));
            }
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Artist artist = entity as Artist;
            return $"INSERT INTO ArtistsTbl (Id, StageName, Bio, ListenerCount, IsApproved) " +
                   $"VALUES ({artist.Id}, N'{artist.StageName}', N'{artist.Bio}', {artist.ListenerCount}, {(artist.IsApproved ? 1 : 0)})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Artist artist = entity as Artist;
            return $"UPDATE ArtistsTbl SET StageName = N'{artist.StageName}', Bio = N'{artist.Bio}', " +
                   $"ListenerCount = {artist.ListenerCount}, IsApproved = {(artist.IsApproved ? 1 : 0)} WHERE Id = {artist.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Artist artist = entity as Artist;
            return $"DELETE FROM PlaylistSongsTbl WHERE SongId IN (SELECT Id FROM SongsTbl WHERE ArtistId = {artist.Id} OR AlbumId IN (SELECT Id FROM AlbumsTbl WHERE ArtistId = {artist.Id})); " +
                   $"DELETE FROM SongsTbl WHERE ArtistId = {artist.Id} OR AlbumId IN (SELECT Id FROM AlbumsTbl WHERE ArtistId = {artist.Id}); " +
                   $"DELETE FROM AlbumsTbl WHERE ArtistId = {artist.Id}; " +
                   $"DELETE FROM ArtistsTbl WHERE Id = {artist.Id}; " +
                   $"DELETE FROM UsersTbl WHERE Id = {artist.Id}";
        }
    }
}
