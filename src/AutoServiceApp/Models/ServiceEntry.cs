namespace AutoServiceApp.Models;

public class ServiceEntry
{
    public int Id { get; set; }

    public string WorkTitle { get; set; } = string.Empty;

    public int Mileage { get; set; }

    public decimal Cost { get; set; }

    public DateTime ServiceDate { get; set; }
}
