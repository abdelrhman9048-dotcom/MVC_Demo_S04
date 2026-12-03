using MVC_S3.Entites.Enums;

namespace MVC_S3.Entites
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        //Relationship
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
