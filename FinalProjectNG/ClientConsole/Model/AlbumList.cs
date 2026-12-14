using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AlbumList : List<Album>
    {
        public AlbumList() { }
        public AlbumList(IEnumerable<Album> list) : base(list) { }
        public AlbumList(IEnumerable<BaseEntity> list) : base(list.Cast<Album>().ToList()) { }
        public AlbumList OrderAToZ() { return new AlbumList(this.OrderBy(a => a.Name)); }
    }
}
