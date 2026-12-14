namespace ShopList.Maui.Configuration
{
    public static class Constance
    {
        public const string DatabaseFileName = "ShopList.db3";
        public static string DatabasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
    }
}
