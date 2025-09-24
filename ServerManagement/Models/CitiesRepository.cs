namespace ServerManagement.Models
{
    public static class CitiesRepository
    {
        private static List<string> cities = new List<string>()
        {
            "BeiJing",
            "ShangHai",
            "SuZHou",
            "GuangZhou",
            "ChangSha"
        };

        public static List<string> GetCities() => cities;
    }
}
