using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaDeTarefasAPI2026.Integracao.Interfaces;
using SistemaDeTarefasAPI2026.Integracao.Response;

namespace SistemaDeTarefasAPI2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CepController : ControllerBase
    {
        private readonly IViaCepIntegracao _viaCepIntegracao;

        public CepController(IViaCepIntegracao viaCepIntegracao)
        {
            _viaCepIntegracao = viaCepIntegracao;     
        }

        [HttpGet("{cep}")]
        public async Task<ActionResult<ViaCepResponse>> ListarDadosDoEndereco(string cep)
        {
            var responseData =  await _viaCepIntegracao.ObterDadosViaCep(cep);

            if(responseData== null)
            {
                return BadRequest("Cep não encontrado");
            }

            return Ok(responseData);
        }
    }
}
