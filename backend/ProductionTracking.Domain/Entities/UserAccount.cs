namespace ProductionTracking.Domain.Entities;

public class UserAccount
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public byte RoleId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
