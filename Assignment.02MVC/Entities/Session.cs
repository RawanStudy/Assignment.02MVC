namespace Assignment._02MVC.Entities
{
    public class Session:BaseEntity 
    {
        public string Description { get; set; }
        public int Capacity { get;set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Trainer trainer { get; set; } = default;
        public int TrainerId { get; set; } 

    }
}
