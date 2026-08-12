using Refit;
using SistemaDeTarefasAPI2026.Integracao.Response;

namespace SistemaDeTarefasAPI2026.Integracao.Refit
{
    public interface IViaCepIntegracaoRefit
    {
        [Get("/ws/{cep}/json")]
        Task<ApiResponse<ViaCepResponse>> ObterDadosViaCep(string cep);
    }
}
