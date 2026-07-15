using SistemaDeTarefasAPI2026.Models;
using SistemaDeTarefasAPI2026.Data;
using Microsoft.EntityFrameworkCore;

namespace SistemaDeTarefasAPI2026.Repositorios.Interfaces
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {

        private readonly SistemaTarefasDbContext _sistemaTarefasDbContext;

        public UsuarioRepositorio(SistemaTarefasDbContext sistemaTarefasDbContext)
        {
            _sistemaTarefasDbContext = sistemaTarefasDbContext;
        }
        public async Task<UsuarioModel> BuscarPorId(int id)
        {
            return await _sistemaTarefasDbContext.Usuarios.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<UsuarioModel>> BuscarTodosUsuarios()
        {
            return await _sistemaTarefasDbContext.Usuarios.ToListAsync();
        }

        public async Task<UsuarioModel> Adicionar(UsuarioModel usuario)
        {
            await _sistemaTarefasDbContext.Usuarios.AddAsync(usuario);
            await _sistemaTarefasDbContext.SaveChangesAsync();
            return usuario;
        }

        public async Task<bool> Apagar(int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);

            if (usuarioPorId == null)
            {
                throw new Exception($"Usuário para o Id: {id} não foi localizado no banco de dados.");
            }

            _sistemaTarefasDbContext.Usuarios.Remove(usuarioPorId);
            await _sistemaTarefasDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<UsuarioModel> Atualizar(UsuarioModel usuario, int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);

            if (usuarioPorId == null)
            {
                throw new Exception($"Usuário para o Id: {id} não foi localizado no banco de dados.");
            }

            usuarioPorId.Nome = usuario.Nome;
            usuarioPorId.Email = usuario.Email;
            _sistemaTarefasDbContext.Usuarios.Update(usuarioPorId);
            await _sistemaTarefasDbContext.SaveChangesAsync();
            return usuarioPorId;
        }


    }
}
