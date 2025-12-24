using System.ComponentModel.DataAnnotations;

namespace MVC_EF.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }

        public ICollection<MovieActor>? MovieActors { get; set; }
    }
}
