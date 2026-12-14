using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Album : BaseEntity
    {
        public string Name { get; set; }
        public ReleaseType ReleaseType { get; set; }
        public Artist Artist { get; set; }
        public DateOnly ReleaseDate { get; set; } = DateTime.Now;

    }
    public enum ReleaseType { Single, EP, Album }
}
