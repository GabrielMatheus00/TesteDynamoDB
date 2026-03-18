using Mapster;
using MapsterMapper;

namespace TesteNoSQL.Mapping
{
    public static class IniatilizeMapster
    {
        public static void AddMapping(this IServiceCollection services)
        {
            var mapsterConfig = TypeAdapterConfig.GlobalSettings;
            mapsterConfig.Scan(typeof(UsuarioMapping).Assembly); // descobre todos os IRegister automaticamente

            services.AddSingleton(mapsterConfig);
            services.AddScoped<IMapper, ServiceMapper>();
        }
    }
}
