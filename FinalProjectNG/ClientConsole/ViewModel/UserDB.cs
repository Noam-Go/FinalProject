using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class UserDB : BaseDB
    {
        protected override BaseEntity NewEntity() { return new User(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User u = entity as User;
            u.Id = (int)reader["Id"];
            u.Role = (Role)Enum.Parse(typeof(Role), reader["Role"].ToString());
            u.Username = reader["Username"].ToString();
            u.PasswordHash = reader["PasswordHash"].ToString();
            u.Email = reader["Email"].ToString();
            u.Country = reader["Country"].ToString();
            return u;
        }
        public UserList SelectAll()
        {
            command.CommandText = "Select * from UsersTbl";
            return new UserList(base.Select());
        }
        public User SelectById(int id)
        {
            command.CommandText = $"Select * from UsersTbl where Id={id}";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as User : null;
        }
        public User SelectByUsername(string uname)
        {
            command.CommandText = $"Select * from UsersTbl where Username='{uname}'";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as User : null;
        }
        protected override string CreateInsertSQL(BaseEntity entity)
        {
            User user = entity as User;
            return $"INSERT INTO UsersTbl (Role, Username, PasswordHash, Email, Country) " +
                   $"VALUES ({(int)user.Role}, N'{user.Username}', N'{user.PasswordHash}', N'{user.Email}', N'{user.Country}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            User user = entity as User;
            return $"UPDATE UsersTbl SET Role = {(int)user.Role}, Username = N'{user.Username}', " +
                   $"PasswordHash = N'{user.PasswordHash}', Email = N'{user.Email}', Country = N'{user.Country}' WHERE Id = {user.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            User user = entity as User;
            switch (user.Role)
            {
                case Role.Admin:
                    throw new ArgumentException("Can't delete an Admin.");
                case Role.Listener:
                    return $"DELETE FROM ListenerFavGenresTbl WHERE ListenerId = {user.Id}; " +
                           $"DELETE FROM PlaylistSongsTbl WHERE PlaylistId IN (SELECT Id FROM PlaylistsTbl WHERE OwnerId = {user.Id}); " +
                           $"DELETE FROM PlaylistsTbl WHERE OwnerId = {user.Id}; " +
                           $"DELETE FROM ListenersTbl WHERE Id = {user.Id}; " +
                           $"DELETE FROM UsersTbl WHERE Id = {user.Id}";
                case Role.Artist:
                    return $"DELETE FROM PlaylistSongsTbl WHERE SongId IN (SELECT Id FROM SongsTbl WHERE ArtistId = {user.Id} OR AlbumId IN (SELECT Id FROM AlbumsTbl WHERE ArtistId = {user.Id})); " +
                           $"DELETE FROM SongsTbl WHERE ArtistId = {user.Id} OR AlbumId IN (SELECT Id FROM AlbumsTbl WHERE ArtistId = {user.Id}); " +
                           $"DELETE FROM AlbumsTbl WHERE ArtistId = {user.Id}; " +
                           $"DELETE FROM ArtistsTbl WHERE Id = {user.Id}; " +
                           $"DELETE FROM UsersTbl WHERE Id = {user.Id}";
                default:
                    throw new ArgumentException("Invalid role");
            }
        }
    }
}
