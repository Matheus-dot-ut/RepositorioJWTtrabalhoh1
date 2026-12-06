using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service;

public class TeacherService(ITeacherRepository repository) : ITeacherService
{
    public Teacher Inserir(Teacher teacher) => repository.Inserir(teacher);

    public bool Atualizar(int id, Teacher teacher)
    {
        if (repository.BuscarPorId(id) is null) return false;
        teacher.Id = id;
        return repository.Atualizar(teacher);
    }

    public IEnumerable<Teacher> ListarTodos() => repository.ListarTodos();
    public Teacher? BuscarPorId(int id) => repository.BuscarPorId(id);
    public bool Remover(int id) => repository.Remover(id);
}