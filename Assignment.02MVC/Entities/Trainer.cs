namespace Assignment._02MVC.Entities
{
    public class Trainer:GymUser

    {
        public DateTime HireDate { get; set; }
        public Specilaties Speclilaties { get; set; }
        public ICollection <Session> Sessions { get; set; }
    }
}
