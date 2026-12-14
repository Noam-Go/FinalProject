using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PlaylistList : List<Playlist>
    {
        public PlaylistList() { }
        public PlaylistList(IEnumerable<Playlist> list) : base(list) { }
        public PlaylistList(IEnumerable<BaseEntity> list) : base(list.Cast<Playlist>().ToList()) { }
        public PlaylistList OrderAToZ() { return new PlaylistList(this.OrderBy(p => p.Name)); }
    }
}
