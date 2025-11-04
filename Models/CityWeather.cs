namespace section8_mvc_razor_views.Models
{
    public class CityWeather
    {
        public string CityName { get; set; }
        public int CityUniqueCode { get; set; }
         

       public   DateTime DateAndTime { get; set; }
       public int TemperatureFahrenheit { get; set; }
    }
}
