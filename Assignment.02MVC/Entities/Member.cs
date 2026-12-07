
namespace Assignment._02MVC.Entities
{
    public class Member:GymUser
    {

        public string ? photo { get; set; }
        public ICollection<Membership> MembershipSubscriptions { get; set; } = new HashSet<Membership>();
    }
}
