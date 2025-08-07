namespace PRELIM_LAB2_AMBA.Models
{
    public class Customer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Title { get; set; } // "Mr", "Ms.", "Mrs.", "Sir"
        public string Email { get; set; }

        // Read-only property that combines FirstName and LastName
        public string FullName => $"{FirstName} {LastName}";
    }
}
