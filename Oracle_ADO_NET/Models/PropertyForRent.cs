
namespace Oracle_ADO_NET.Models
{
    /// <summary>
    /// PropertyForRent entity class
    /// </summary>
    
    public class PropertyForRent
    {

        public string PropertyNo { get; set; } = string.Empty;

        public string Street  { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Postcode { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public int Rooms { get; set; } = 0;

        public decimal Rent { get; set; } = 0;

        public string OwnerNo { get; set; } = string.Empty;

        public string? StaffNo { get; set; } = null;

        public string BranchNo { get; set; } = string.Empty;     
        
    }
}
