namespace PpeOrdersIvanovo.Models
{
    internal class ClientEntry
    {
        public int ClientId { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;

        public string FullName
        {
            get { return (LastName + " " + FirstName + " " + MiddleName).Trim(); }
        }

        public string DisplayText
        {
            get { return FullName + " (№ " + ClientId + ")"; }
        }
    }
}
