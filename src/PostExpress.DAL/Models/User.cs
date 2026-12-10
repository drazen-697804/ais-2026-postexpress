namespace PostExpress.DAL.Models;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    // Posiljke koje je korisnik poslao
    public ICollection<Shipment> SentShipments { get; set; } = new List<Shipment>();
    // Posiljke dodeljene kuriru
    public ICollection<Shipment> AssignedShipments { get; set; } = new List<Shipment>();
}
