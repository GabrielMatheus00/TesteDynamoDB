using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using TesteNoSQL.Database.Tables;
using TesteNoSQL.DTOs;

namespace TesteNoSQL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CrudController(DynamoDBContext dynamoContext, IMapper mapper) : Controller
    {

        [HttpPost]
        public async Task<IActionResult> CadastroAsync(CadastroDTO dto)
        {
            Usuario usuario = mapper.Map<Usuario>(dto);
            await dynamoContext.SaveAsync(usuario);
            return Created("", usuario.Id);

        }
        [HttpGet("{Id}")]
        public async Task<IActionResult> BuscaAsync(Guid Id)
        {
            Usuario usuario = await dynamoContext.LoadAsync<Usuario>(Id.ToString());
            if (usuario is null)
                return NotFound();
            return Ok(usuario);
        }
        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeletarAsync(Guid Id)
        {
            var usuario = await dynamoContext.LoadAsync<Usuario>(Id.ToString());

            if (usuario is null)
                return NotFound();

            await dynamoContext.DeleteAsync(usuario);
            return NoContent();
        }
        [HttpPatch]
        public async Task<IActionResult> AtualizarAsync(AtualizacaoDTO dto)
        {
            var usuario = await dynamoContext.LoadAsync<Usuario>(dto.Id.ToString());

            if (usuario is null)
                return NotFound();

            mapper.Map(dto, usuario);
            await dynamoContext.SaveAsync(usuario);
            return Ok(usuario);
        }

        [HttpPost("list")]
        public async Task<IActionResult> BuscarVariosAsync( List<Guid> ids)
        {
            var list = dynamoContext.CreateBatchGet<Usuario>();

            foreach (var id in ids)
                list.AddKey(id.ToString());

            await list.ExecuteAsync();

            return Ok(list.Results);
        }
    }
}
