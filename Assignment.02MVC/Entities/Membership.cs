using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment._02MVC.Entities
{
    public class Membership : BaseEntity
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Member Member { get; set; } = default;
        public int MemberId { get; set; } = default;
        public Plan Plan { get; set; } = default;
        public int PlanId { get; set; } = default;
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing" : EndDate > DateTime.Now ? "Active" : "Expired";
    }
}
