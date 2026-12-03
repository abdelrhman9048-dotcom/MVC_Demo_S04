using MVC_S3.Entites.Enums;

namespace MVC_S3.Entites
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        //Relationship
        public ICollection<Membership> MemberSubscriptions { get; set; } = default!;
    }
}