using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ViewModel;

namespace ClientConsole
{
    internal class Program
    {
        private static int passed, failed;

        // unique suffix so names never clash with existing rows
        private static readonly string Tag = DateTime.Now.ToString("HHmmssfff");

        private static Genre parent, child;
        private static Artist artist;
        private static Listener listener;
        private static Admin admin;
        private static Album album;
        private static Song song, single;
        private static Playlist playlist;

        static void Main(string[] args)
        {
            // show the errors that the DB classes write with Debug.WriteLine
            Trace.Listeners.Add(new ConsoleTraceListener());

            Run("Model: constructors and links", TestModel);
            try
            {
                Run("DB: connection", TestConnection);
                Run("DB: read existing data", TestReadExisting);
                Run("Genre: insert", TestGenres);
                Run("Artist: insert and select", TestArtist);
                Run("Listener: insert and select", TestListener);
                Run("Admin: insert and select", TestAdmin);
                Run("Album: insert and select", TestAlbum);
                Run("Song: insert (with and without album)", TestSongs);
                Run("Playlist: insert and select", TestPlaylist);
                Run("Updates", TestUpdates);
                Run("Async select and save", TestAsync);
                Run("Deletes", TestDeletes);
            }
            finally
            {
                Run("Cleanup", Cleanup);
            }

            Console.WriteLine();
            Console.WriteLine("PASSED: " + passed + "   FAILED: " + failed);
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }

        private static void Run(string name, Action test)
        {
            Console.WriteLine();
            Console.WriteLine("--- " + name + " ---");
            try { test(); }
            catch (Exception e)
            {
                failed++;
                Console.WriteLine("[FAIL] " + name + " crashed: " + e);
            }
        }

        private static void Check(string what, bool ok)
        {
            if (ok) passed++; else failed++;
            Console.WriteLine((ok ? "[ OK ] " : "[FAIL] ") + what);
        }

        private static void TestModel()
        {
            Genre g = new Genre("Root");
            Genre sub = new Genre("Sub", g);
            Check("sub genre linked to parent", g.SubGenres.Contains(sub) && sub.ParentGenre == g);

            Artist a = new Artist("Stage", "Bio", 10, "u", "h", "e", "c", null);
            Album al = new Album("A", ReleaseType.EP, a, new DateOnly(2026, 1, 1));
            Song s = new Song("S", al, g, "f.mp3", 30, new DateOnly(2026, 1, 1));
            Check("album added to artist", a.Albums.Contains(al));
            Check("song added to album", al.Songs.Contains(s) && s.Artist == a);
            Check("small artist approved", a.IsApproved);

            Listener l = new Listener(null, null, "u", "h", "e", "c");
            Playlist p = new Playlist("P", l, new DateOnly(2026, 1, 1));
            Check("playlist added to owner", l.Playlists.Contains(p));
            Check("default roles", new Admin().Role == Role.Admin && new Listener().Role == Role.Listener && new Artist().Role == Role.Artist);

            GenreList list = new GenreList { sub, g };
            Check("OrderAToZ", list.OrderAToZ()[0] == g);
        }

        private static void TestConnection()
        {
            using (SqlConnection con = new SqlConnection(BaseDB.ConnectionString))
            {
                con.Open();
                Check("opened " + con.DataSource, true);
            }
        }

        private static void TestReadExisting()
        {
            Console.WriteLine("genres: " + new GenreDB().SelectAll().Count);
            Console.WriteLine("admins: " + new AdminDB().SelectAll().Count);
            Console.WriteLine("artists: " + new ArtistDB().SelectAll().Count);
            Console.WriteLine("listeners: " + new ListenerDB().SelectAll().Count);
            Console.WriteLine("albums: " + new AlbumDB().SelectAll().Count);
            Console.WriteLine("songs: " + new SongDB().SelectAll().Count);
            Console.WriteLine("playlists: " + new PlaylistDB().SelectAll().Count);
        }

        private static void TestGenres()
        {
            GenreDB db = new GenreDB();
            parent = new Genre("TestParent" + Tag);
            child = new Genre("TestChild" + Tag, parent);
            db.Insert(parent);
            db.Insert(child);
            Check("saved 2 genres", db.SaveChanges() == 2);
            Check("ids assigned", parent.Id > 0 && child.Id > 0);
            Genre read = db.SelectById(child.Id);
            Check("parent linked after reading", read != null && read.ParentGenre != null && read.ParentGenre.Id == parent.Id);
            Check("SelectByParent", db.SelectByParent(parent).Any(x => x.Id == child.Id));
        }

        private static void TestArtist()
        {
            ArtistDB db = new ArtistDB();
            artist = new Artist("Stage" + Tag, "bio", 5, "art" + Tag, "hash", "art" + Tag + "@t.com", "Israel", null);
            db.Insert(artist);
            Check("saved (users + artists rows)", db.SaveChanges() == 2);
            Check("id assigned", artist.Id > 0);
            Artist read = db.SelectById(artist.Id);
            Check("SelectById", read != null && read.StageName == artist.StageName && read.Role == Role.Artist);
            Check("SelectByUsername", db.SelectByUsername(artist.Username) != null);
        }

        private static void TestListener()
        {
            ListenerDB db = new ListenerDB();
            listener = new Listener(null, null, "lis" + Tag, "hash", "lis" + Tag + "@t.com", "Israel");
            db.Insert(listener);
            Check("saved (users + listeners rows)", db.SaveChanges() == 2);
            Listener read = db.SelectById(listener.Id);
            Check("SelectById", read != null && read.Username == listener.Username);
            Check("SelectByUsername", db.SelectByUsername(listener.Username) != null);
        }

        private static void TestAdmin()
        {
            AdminDB db = new AdminDB();
            admin = new Admin("adm" + Tag, "hash", "adm" + Tag + "@t.com", "Israel");
            db.Insert(admin);
            Check("saved (users + admins rows)", db.SaveChanges() == 2);
            Check("SelectById", db.SelectById(admin.Id) != null);
            Check("SelectByUsername", db.SelectByUsername(admin.Username) != null);
            Check("listener is not returned as admin", db.SelectByUsername(listener.Username) == null);
            db.Delete(admin);
            Check("deleting an admin is refused", db.SaveChanges() == 0 && db.SelectById(admin.Id) != null);
        }

        private static void TestAlbum()
        {
            AlbumDB db = new AlbumDB();
            album = new Album("Album" + Tag, ReleaseType.EP, artist, new DateOnly(2026, 1, 1));
            db.Insert(album);
            Check("saved", db.SaveChanges() == 1);
            Album read = db.SelectById(album.Id);
            Check("SelectById with artist", read != null && read.Artist != null && read.Artist.Id == artist.Id);
            Check("SelectByTitle", db.SelectByTitle(album.Name) != null);
            Check("SelectByArtist", db.SelectByArtist(artist).Count == 1);
        }

        private static void TestSongs()
        {
            SongDB db = new SongDB();
            song = new Song("Song" + Tag, album, child, "clips/a.mp3", 30, new DateOnly(2026, 1, 1));
            single = new Song { Name = "Single" + Tag, Artist = artist, Genre = child, FilePath = "clips/b.mp3", DurationSeconds = 20 };
            db.Insert(song);
            db.Insert(single);
            Check("saved 2 songs", db.SaveChanges() == 2);
            Song read = db.SelectById(song.Id);
            Check("song links", read != null && read.Album != null && read.Artist != null && read.Genre != null);
            Song readSingle = db.SelectById(single.Id);
            Check("song without album", readSingle != null && readSingle.Album == null);
        }

        private static void TestPlaylist()
        {
            PlaylistDB db = new PlaylistDB();
            playlist = new Playlist("List" + Tag, listener, new DateOnly(2026, 1, 1));
            db.Insert(playlist);
            Check("saved", db.SaveChanges() == 1);
            Playlist read = db.SelectById(playlist.Id);
            Check("SelectById with owner", read != null && read.Owner != null && read.Owner.Id == listener.Id);
            Check("SelectByOwner", db.SelectByOwner(listener).Count == 1);
        }

        private static void TestUpdates()
        {
            ArtistDB artists = new ArtistDB();
            artist.Bio = "it's updated";
            artist.Country = "UK";
            artists.Update(artist);
            Check("artist save", artists.SaveChanges() == 2);
            Artist a = artists.SelectById(artist.Id);
            Check("artist values changed", a != null && a.Bio == "it's updated" && a.Country == "UK");

            ListenerDB listeners = new ListenerDB();
            listener.Country = "France";
            listeners.Update(listener);
            Check("listener save", listeners.SaveChanges() == 1);

            AlbumDB albums = new AlbumDB();
            album.Name = "New" + Tag;
            albums.Update(album);
            Check("album save", albums.SaveChanges() == 1);

            SongDB songs = new SongDB();
            song.DurationSeconds = 99;
            songs.Update(song);
            Check("song save", songs.SaveChanges() == 1);
            Song s = songs.SelectById(song.Id);
            Check("song value changed", s != null && s.DurationSeconds == 99);

            PlaylistDB playlists = new PlaylistDB();
            playlist.Name = "Renamed" + Tag;
            playlists.Update(playlist);
            Check("playlist save", playlists.SaveChanges() == 1);

            GenreDB genres = new GenreDB();
            child.Name = "Child2" + Tag;
            genres.Update(child);
            Check("genre save", genres.SaveChanges() == 1);
        }

        private static void TestAsync()
        {
            Check("artists async", new ArtistDB().SelectAllAsync().GetAwaiter().GetResult().Any(a => a.Id == artist.Id));
            Check("listeners async", new ListenerDB().SelectAllAsync().GetAwaiter().GetResult().Any(l => l.Id == listener.Id));
            Check("admins async", new AdminDB().SelectAllAsync().GetAwaiter().GetResult().Any(a => a.Id == admin.Id));

            album.Name = "Async" + Tag;
            new AlbumDB().Update(album);
            Check("SaveChangesAsync", BaseDB.SaveChangesAsync().GetAwaiter().GetResult() == 1);
        }

        private static void TestDeletes()
        {
            PlaylistDB playlists = new PlaylistDB();
            playlists.Delete(playlist);
            playlists.SaveChanges();
            Check("playlist deleted", playlists.SelectById(playlist.Id) == null);

            SongDB songs = new SongDB();
            songs.Delete(single);
            songs.SaveChanges();
            Check("song deleted", songs.SelectById(single.Id) == null);

            AlbumDB albums = new AlbumDB();
            albums.Delete(album);
            albums.SaveChanges();
            Check("album and its song deleted", albums.SelectById(album.Id) == null && songs.SelectById(song.Id) == null);

            ArtistDB artists = new ArtistDB();
            artists.Delete(artist);
            artists.SaveChanges();
            Check("artist deleted", artists.SelectById(artist.Id) == null);

            ListenerDB listeners = new ListenerDB();
            listeners.Delete(listener);
            listeners.SaveChanges();
            Check("listener deleted", listeners.SelectById(listener.Id) == null);

            GenreDB genres = new GenreDB();
            genres.Delete(child);
            genres.Delete(parent);
            genres.SaveChanges();
            Check("genres deleted", genres.SelectById(child.Id) == null && genres.SelectById(parent.Id) == null);
        }

        // Removes only the rows this run created (matched by the unique tag),
        // so it also works when a test failed half way. Admins can't be deleted
        // through AdminDB, so this is done with plain SQL.
        private static void Cleanup()
        {
            string users = "SELECT Id FROM UsersTbl WHERE Username LIKE '%" + Tag + "'";
            string songs = "SELECT Id FROM SongsTbl WHERE ArtistId IN (" + users + ")";
            string sql =
                "DELETE FROM PlaylistSongsTbl WHERE SongId IN (" + songs + ") OR PlaylistId IN (SELECT Id FROM PlaylistsTbl WHERE OwnerId IN (" + users + "));" +
                "DELETE FROM PlaylistsTbl WHERE OwnerId IN (" + users + ");" +
                "DELETE FROM SongsTbl WHERE ArtistId IN (" + users + ");" +
                "DELETE FROM AlbumsTbl WHERE ArtistId IN (" + users + ");" +
                "DELETE FROM ArtistsTbl WHERE Id IN (" + users + ");" +
                "DELETE FROM ListenerFavGenresTbl WHERE ListenerId IN (" + users + ");" +
                "DELETE FROM ListenersTbl WHERE Id IN (" + users + ");" +
                "DELETE FROM AdminsTbl WHERE Id IN (" + users + ");" +
                "DELETE FROM UsersTbl WHERE Username LIKE '%" + Tag + "';" +
                "UPDATE GenresTbl SET ParentId = NULL WHERE Name LIKE '%" + Tag + "';" +
                "DELETE FROM GenresTbl WHERE Name LIKE '%" + Tag + "';";
            using (SqlConnection con = new SqlConnection(BaseDB.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
                Check("test data removed", true);
            }
        }

    }
}

