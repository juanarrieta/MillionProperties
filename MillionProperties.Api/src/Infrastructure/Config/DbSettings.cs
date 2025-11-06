//Guarda la configuracion tecnica de las conexiones
namespace MillionProperties.Api.Infrastructure.Config
{
    public class DbSettings
    {
        public string ConnectionString { get; set; }
        public string Database { get; set; }
    }
}