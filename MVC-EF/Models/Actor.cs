namespace MVC_EF.Models
{
    public class Actor
    {
        public int ActorId { get; set; }
        public string ActorName { get; set; }
        public ICollection<MovieActor>? MovieActors { get; set; }
    }
}
