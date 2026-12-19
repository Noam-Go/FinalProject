using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ListenerList : List<Listener>
    {
        public ListenerList() { }
        public ListenerList(IEnumerable<Listener> list) : base(list) { }
        public ListenerList(IEnumerable<BaseEntity> list) : base(list.Cast<Listener>().ToList()) { }
        public ListenerList OrderAToZ() { return new ListenerList(this.OrderBy(l => l.Username)); }
    }
}
