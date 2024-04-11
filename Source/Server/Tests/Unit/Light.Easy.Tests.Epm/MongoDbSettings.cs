namespace Light.Easy.Tests.Epm
{
    public class MongoDbSettings
    {
        public static string ConnectionString => "mongodb://local:1234@localhost:27017/easy4_local?authSource=admin";
        public string DatabaseName { get; set; } = "easy4_local";
    }
}
