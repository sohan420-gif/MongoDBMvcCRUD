namespace MongoDbMvc.Models
{
    public class MongoDbAppSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
    }
}
