using Microsoft.EntityFrameworkCore;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Data;

namespace Uniaraxa.Infra.Repositories;

public class TeacherRepository(AppDbContext context) : ITeacherRepository
{
    public Teacher Inserir(Teacher teacher)
    {
        context.Teachers.Add(teacher);
        context.SaveChanges();
        return teacher;
    }

    public bool Atualizar(Teacher teacher)
    {
        context.Teachers.Update(teacher);
        return context.SaveChanges() > 0;
    }

    public IEnumerable<Teacher> ListarTodos()
        => context.Teachers.AsNoTracking().ToList();

    public Teacher? BuscarPorId(int id)
        => context.Teachers.AsNoTracking().FirstOrDefault(t => t.Id == id);

    public bool Remover(int id)
    {
        var teacher = context.Teachers.Find(id);
        if (teacher is null) return false;
        context.Teachers.Remove(teacher);
        return context.SaveChanges() > 0;
    }
}
