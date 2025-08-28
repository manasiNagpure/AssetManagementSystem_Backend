namespace AssetManagementSystem.Models
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public string Role { get; set; } = "Employee";
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }
}
