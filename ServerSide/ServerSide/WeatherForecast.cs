namespace ServerSide
{
    public class WeatherForecast
    {
        public int id { get; set; }
        public string Date { get; set; } = string.Empty;

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        public string? Summary { get; set; }
    }
}
