namespace Assignment._02MVC.Entities
{
    public abstract class BaseEntity
    {
        public int id { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAd { get; set; }
    }
}
