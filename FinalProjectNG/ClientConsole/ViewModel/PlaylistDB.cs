using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class PlaylistDB : BaseDB
    {
        private Dictionary<int, int> owners = new Dictionary<int, int>();
        protected override BaseEntity NewEntity() { return new Playlist(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Playlist p = entity as Playlist;
            p.Id = (int)reader["Id"];
            p.Name = reader["Name"].ToString();
            p.CreationDate = DateOnly.FromDateTime((DateTime)reader["CreationDate"]);
            owners[p.Id] = (int)reader["OwnerId"];
            return p;
        }
    }
}
