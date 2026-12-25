namespace api.Models;

public class Weather
{
    public string Conditions { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double Wind { get; set; }
    public double Precipitation { get; set; }
}
