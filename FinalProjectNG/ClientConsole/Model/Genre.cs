using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Genre : BaseEntity
    {
        public string Name { get; set; }
        public Genre ParentGenre { get; set; }
        public GenreList SubGenres { get; set; } = new GenreList();
        public Genre(string name, Genre parentGenre = null)
        {
            Name = name;
            ParentGenre = parentGenre;
            if (parentGenre != null)
            {
                parentGenre.SubGenres.Add(this);
            }
        }
    }
}
