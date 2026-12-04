using System.Collections.Generic;

namespace ProjetoSOLID.dados
{
    public interface IRepository<T>
    {
        int ProximoId();
        void Adicionar(T entidade);
        T BuscarPorId(int id);
        IEnumerable<T> ListarTodos();
        bool Atualizar(T entidade);
        bool Remover(int id);
    }
}
