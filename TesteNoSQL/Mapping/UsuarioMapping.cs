using Mapster;
using TesteNoSQL.Database.Tables;
using TesteNoSQL.DTOs;

namespace TesteNoSQL.Mapping
{
    public class UsuarioMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CadastroDTO, Usuario>()
            .Map(dest => dest.Id, src => Guid.NewGuid().ToString())
            .Map(dest => dest.Nome, src => src.Nome)
            .Map(dest => dest.Email, src => src.Email);

            config.NewConfig<AtualizacaoDTO, Usuario>().IgnoreNullValues(true);



        }
    }
}
