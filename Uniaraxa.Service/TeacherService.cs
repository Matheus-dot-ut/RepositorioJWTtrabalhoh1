using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository repository;

    public TeacherService(ITeacherRepository repository)
    {
        this.repository = repository;
    }

    public Teacher Inserir(Teacher teacher)
    {
        return repository.Inserir(teacher);
    }

    public bool Atualizar(int id, Teacher teacher)
    {
        if (repository.BuscarPorId(id) is null)
            return false;

        teacher.Id = id;
        return repository.Atualizar(teacher);
    }

    public IEnumerable<Teacher> ListarTodos()
    {
        return repository.ListarTodos();
    }

    public Teacher? BuscarPorId(int id)
    {
        return repository.BuscarPorId(id);
    }

    public bool Remover(int id)
    {
        return repository.Remover(id);
    }
}
