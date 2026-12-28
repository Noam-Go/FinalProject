using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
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
        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            User user = entity as User;
            cmd.CommandText = "INSERT INTO UsersTbl (Role, Username, PasswordHash, Email, Country) " +
                   "VALUES (@Role, @Username, @PasswordHash, @Email, @Country)";
            cmd.Parameters.AddWithValue("@Role", (int)user.Role);
            cmd.Parameters.AddWithValue("@Username", user.Username ?? string.Empty);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash ?? string.Empty);
            cmd.Parameters.AddWithValue("@Email", user.Email ?? string.Empty);
            cmd.Parameters.AddWithValue("@Country", user.Country ?? string.Empty);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            User user = entity as User;
            cmd.CommandText = $"UPDATE UsersTbl SET Role = {(int)user.Role}, Username = N'{user.Username}', " +
                   $"PasswordHash = N'{user.PasswordHash}', Email = N'{user.Email}', Country = N'{user.Country}' WHERE Id = {user.Id}";
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            User user = entity as User;
            switch (user.Role)
            {
                case Role.Admin:
                    throw new ArgumentException("Can't delete an Admin.");
                case Role.Listener:
                    cmd.CommandText = $"DELETE FROM ListenerFavGenresTbl WHERE ListenerId = {user.Id}; " +
                           $"DELETE FROM PlaylistSongsTbl WHERE PlaylistId IN (SELECT Id FROM PlaylistsTbl WHERE OwnerId = {user.Id}); " +
                           $"DELETE FROM PlaylistsTbl WHERE OwnerId = {user.Id}; " +
                           $"DELETE FROM ListenersTbl WHERE Id = {user.Id}; " +
                           $"DELETE FROM UsersTbl WHERE Id = {user.Id}";
                    break;
                case Role.Artist:
                    cmd.CommandText = $"DELETE FROM PlaylistSongsTbl WHERE SongId IN (SELECT Id FROM SongsTbl WHERE ArtistId = {user.Id} OR AlbumId IN (SELECT Id FROM AlbumsTbl WHERE ArtistId = {user.Id})); " +
                           $"DELETE FROM SongsTbl WHERE ArtistId = {user.Id} OR AlbumId IN (SELECT Id FROM AlbumsTbl WHERE ArtistId = {user.Id}); " +
                           $"DELETE FROM AlbumsTbl WHERE ArtistId = {user.Id}; " +
                           $"DELETE FROM ArtistsTbl WHERE Id = {user.Id}; " +
                           $"DELETE FROM UsersTbl WHERE Id = {user.Id}";
                    break;
                default:
                    throw new ArgumentException("Invalid role");
            }
        }
    }
}
