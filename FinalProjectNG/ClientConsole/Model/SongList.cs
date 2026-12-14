using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SongList : List<Song>
    {
        public SongList() { }
        public SongList(IEnumerable<Song> list) : base(list) { }
        public SongList(IEnumerable<BaseEntity> list) : base(list.Cast<Song>().ToList()) { }
        public SongList OrderAToZ() { return new SongList(this.OrderBy(c => c.SongName)); }
    }
}
