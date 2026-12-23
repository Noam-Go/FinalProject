using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ViewModel;

namespace ClientConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            PrintHeader("בדיקת שכבת ה-ViewModel (שלב האִחזור - Select) | פרויקט OpenMic");

            // =========================================================================
            // 1. בדיקת טבלת הז'אנרים ומבנה העץ (GenreDB)
            // =========================================================================
            PrintSection("1. ז'אנרים והיררכיית אב/תת-ז'אנר (GenreDB)");
            GenreDB genreDB = new GenreDB();
            GenreList genres = genreDB.SelectAll();
            WriteHebrew($"נמצאו {genres.Count} ז'אנרים במערכת:");
            foreach (Genre g in genres)
            {
                string parentText = g.ParentGenre != null ? g.ParentGenre.Name : "ז'אנר ראשי (NULL)";
                WriteHebrew($"  - [{g.Id}] {g.Name} | ז'אנר אב: {parentText} | תת-ז'אנרים: {g.SubGenres.Count}");
            }

            Genre hipHop = genreDB.SelectById(1);
            WriteHebrew($"בדיקת SelectById(1): {(hipHop != null ? hipHop.Name : "לא נמצא")}");
            if (hipHop != null)
            {
                GenreList subGenres = genreDB.SelectByParent(hipHop);
                WriteHebrew($"תת-ז'אנרים תחת {hipHop.Name} (SelectByParent): {subGenres.Count}");
                foreach (Genre sub in subGenres)
                {
                    WriteHebrew($"    * {sub.Name}");
                }
            }

            GenreList noaGenres = genreDB.SelectByListener(2);
            WriteHebrew($"ז'אנרים מועדפים עבור מאזין 2 (SelectByListener): {noaGenres.Count}");

            // =========================================================================
            // 2. בדיקת שליפת מאזינים, ז'אנרים מועדפים ופלייליסטים (ListenerDB)
            // =========================================================================
            PrintSection("2. שליפת כל המאזינים (ListenerDB.SelectAll)");
            ListenerDB listenerDB = new ListenerDB();
            ListenerList listeners = listenerDB.SelectAll();
            WriteHebrew($"נמצאו {listeners.Count} מאזינים:");
            foreach (Listener l in listeners)
            {
                string favsText = l.FavGenres.Count > 0
                    ? string.Join(", ", l.FavGenres.Select(g => g.Name))
                    : "ללא ז'אנרים מועדפים";
                WriteHebrew($"  - מזהה: {l.Id} | משתמש: {l.Username} | אימייל: {l.Email} | מדינה: {l.Country}");
                WriteHebrew($"    ז'אנרים מועדפים: {favsText} | פלייליסטים: {l.Playlists.Count}");
            }

            // בדיקת SelectByUsername ו-SelectById
            PrintSection("2ב. בדיקת חיפוש מאזין לפי שם משתמש (ListenerDB.SelectByUsername)");
            Listener noa = listenerDB.SelectByUsername("noa_beats");
            WriteHebrew($"תוצאת חיפוש עבור 'noa_beats': {(noa != null ? $"נמצא (Id={noa.Id}, פלייליסטים={noa.Playlists.Count})" : "לא נמצא")}");

            // =========================================================================
            // 3. בדיקת אמנים ואלבומים (ArtistDB & AlbumDB)
            // =========================================================================
            PrintSection("3. שליפת אמנים ואלבומים (ArtistDB & AlbumDB)");
            ArtistDB artistDB = new ArtistDB();
            ArtistList artists = artistDB.SelectAll();
            WriteHebrew($"נמצאו {artists.Count} אמנים:");
            foreach (Artist a in artists)
            {
                string approvedText = a.IsApproved ? "מאושר" : "לא מאושר";
                WriteHebrew($"  [אמן] {a.StageName} ({a.Username}) | מאזינים: {a.ListenerCount} | סטטוס: {approvedText} | אלבומים: {a.Albums.Count}");
            }

            Artist kai = artistDB.SelectByUsername("kai_sound");
            WriteHebrew($"בדיקת ArtistDB.SelectByUsername('kai_sound'): {(kai != null ? kai.StageName : "לא נמצא")}");

            AlbumDB albumDB = new AlbumDB();
            AlbumList albums = albumDB.SelectAll();
            WriteHebrew($"\nנמצאו {albums.Count} אלבומים/סינגלים:");
            foreach (Album al in albums)
            {
                WriteHebrew($"  [אלבום] {al.Name} | סוג: {al.ReleaseType} | אמן: {al.Artist?.StageName} | תאריך יציאה: {al.ReleaseDate:dd/MM/yyyy}");
            }

            Album midnightTape = albumDB.SelectByTitle("Midnight Tape");
            WriteHebrew($"בדיקת AlbumDB.SelectByTitle('Midnight Tape'): {(midnightTape != null ? $"נמצא (Id={midnightTape.Id})" : "לא נמצא")}");

            if (kai != null)
            {
                AlbumList kaiAlbums = albumDB.SelectByArtist(kai);
                WriteHebrew($"אלבומים של {kai.StageName} (SelectByArtist): {kaiAlbums.Count}");
            }

            // =========================================================================
            // 4. בדיקת משתמשי מערכת והרשאות / Role (UserDB)
            // =========================================================================
            PrintSection("4. בדיקת כל משתמשי המערכת (UserDB)");
            UserDB userDB = new UserDB();
            UserList users = userDB.SelectAll();
            WriteHebrew($"סה\"כ משתמשים ב-UsersTbl: {users.Count}");
            foreach (User u in users)
            {
                WriteHebrew($"  - [{u.Id}] משתמש: {u.Username} | תפקיד: {u.Role} | מדינה: {u.Country} | טיפוס מחלקה: {u.GetType().Name}");
            }

            User adminUser = userDB.SelectById(1);
            WriteHebrew($"בדיקת מנהל מערכת (UserDB.SelectById(1)): {(adminUser != null ? $"{adminUser.Username} ({adminUser.Role})" : "לא נמצא")}");

            // =========================================================================
            // 5. בדיקת פלייליסטים ושירים (כולל AlbumId=NULL) (PlaylistDB & SongDB)
            // =========================================================================
            PrintSection("5. בדיקת פלייליסטים ושירים (PlaylistDB & SongDB)");
            PlaylistDB playlistDB = new PlaylistDB();
            PlaylistList playlists = playlistDB.SelectAll();
            WriteHebrew($"סה\"כ פלייליסטים ב-PlaylistsTbl: {playlists.Count}");
            foreach (Playlist p in playlists)
            {
                WriteHebrew($"  - [{p.Id}] {p.Name} | בעלים: {p.Owner?.Username} | נוצר: {p.CreationDate:dd/MM/yyyy} | שירים: {p.Songs.Count}");
            }

            if (noa != null)
            {
                PlaylistList noaPlaylists = playlistDB.SelectByOwner(noa);
                WriteHebrew($"פלייליסטים של {noa.Username} (SelectByOwner): {noaPlaylists.Count}");
            }

            SongDB songDB = new SongDB();
            SongList allSongs = songDB.SelectAll();
            WriteHebrew($"\nסה\"כ שירים ב-SongsTbl: {allSongs.Count}");
            foreach (Song s in allSongs)
            {
                string albumText = s.Album != null ? s.Album.Name : "ללא אלבום (NULL)";
                WriteHebrew($"  - [{s.Id}] {s.Name} | אמן: {s.Artist?.StageName} | אלבום: {albumText} | ז'אנר: {s.Genre?.Name} | אורך: {s.DurationSeconds} שנ'");
            }


            PrintHeader("הבדיקה הסתיימה בהצלחה! לחץ על מקש כלשהו ליציאה...");
            Console.ReadKey();
        }

        // =========================================================================
        // פונקציות עזר להדפסת עברית תקינה בחלון Console הקלאסי (F5)
        // =========================================================================
        private static void WriteHebrew(string text)
        {
            string[] lines = text.Split('\n');
            foreach (string line in lines)
            {
                // הופך רק רצפים בעברית ומותיר מילים באנגלית, מספרים וסימני פיסוק בכיוון תקין
                string reversed = Regex.Replace(line, @"[\u0590-\u05FF][\u0590-\u05FF\s""'\-]*[\u0590-\u05FF]|[\u0590-\u05FF]",
                    m => new string(m.Value.Reverse().ToArray()));
                Console.WriteLine(reversed);
            }
        }

        private static void PrintHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n======================================================================");
            WriteHebrew($"  {title}");
            Console.WriteLine("======================================================================");
            Console.ResetColor();
        }

        private static void PrintSection(string title)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            WriteHebrew($"\n--- {title} ---");
            Console.ResetColor();
        }
    }
}

