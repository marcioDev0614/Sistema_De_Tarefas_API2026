using SistemaDeTarefasAPI2026.Integracao.Response;

namespace SistemaDeTarefasAPI2026.Integracao.Interfaces
{
    public interface IViaCepIntegracao
    {
        Task<ViaCepResponse> ObterDadosViaCep(string cep);
    }
}
