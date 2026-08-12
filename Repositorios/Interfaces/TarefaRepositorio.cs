using Microsoft.EntityFrameworkCore;
using SistemaDeTarefasAPI2026.Data;
using SistemaDeTarefasAPI2026.Models;

namespace SistemaDeTarefasAPI2026.Repositorios.Interfaces
{
    public class TarefaRepositorio : ITarefaRepositorio
    {
        private readonly SistemaTarefasDbContext _sistemaTarefasDbContext;

        public TarefaRepositorio(SistemaTarefasDbContext sistemaTarefasDbContext)
        {
            _sistemaTarefasDbContext = sistemaTarefasDbContext;
        }
        public async Task<TarefaModel> Adicionar(TarefaModel tarefa)
        {
            await _sistemaTarefasDbContext.Tarefas.AddAsync(tarefa);
            await _sistemaTarefasDbContext.SaveChangesAsync();
            return tarefa;
        }

        public async Task<bool> Apagar(int id)
        {
            TarefaModel tarefaPorId = await BuscarPorId(id);

            if (tarefaPorId == null)
            {
                throw new Exception($"Tarefa para o Id: {id} não foi localizada no banco de dados.");
            }

            _sistemaTarefasDbContext.Tarefas.Remove(tarefaPorId);
            await _sistemaTarefasDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<TarefaModel> Atualizar(TarefaModel tarefa, int id)
        {
            TarefaModel tarefaPorId = await BuscarPorId(id);

            if(tarefaPorId == null)
            {
                throw new Exception($"Tarefa para o Id: {id} não foi localizada no banco de dados.");
            }

            
            tarefaPorId.Nome = tarefa.Nome;
            tarefaPorId.Descricao = tarefa.Descricao;
            tarefaPorId.Status = tarefa.Status;
            tarefaPorId.UsuarioId = tarefa.UsuarioId;

            _sistemaTarefasDbContext.Update(tarefaPorId);
            await _sistemaTarefasDbContext.SaveChangesAsync();
            return tarefaPorId;
        }

        public async Task<TarefaModel> BuscarPorId(int id)
        {
            return await _sistemaTarefasDbContext.Tarefas
                .Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<TarefaModel>> BuscarTodasTarefas()
        {
            return await _sistemaTarefasDbContext.Tarefas
                .Include (x => x.Usuario)
                .ToListAsync();
        }
    }
}
