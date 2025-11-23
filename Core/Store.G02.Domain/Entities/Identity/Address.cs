namespace Store.G02.Domain.Entities.Identity
{
    public class Address
    {
        public int Id { get; set; }
        public string FirstName { get; set; }    
        public string LastName { get; set; }    
        public string street { get; set; }    
        public string city { get; set; }    
        public string country { get; set; }    
        public AppUser appuser { get; set; }    
        public string appuserId { get; set; }    //FK
    }
}