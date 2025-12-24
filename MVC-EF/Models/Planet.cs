using System.ComponentModel.DataAnnotations;

namespace MVC_EF.Models
{
    public class Planet
    {
        [Key]
        public int position { get; set; }
        public string PName { get; set; }
        public double Diameter { get; set; }



    }
}
