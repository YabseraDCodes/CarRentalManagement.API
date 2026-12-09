namespace CarRentalManagment.API.Models
{
    public class Renter
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int NationalID { get; set; }

        //possible feature to add in future
        //public ICollection<Rent> Rents { get; set; } = new List<Rent>();
    }
}
