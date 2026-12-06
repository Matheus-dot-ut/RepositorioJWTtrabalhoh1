using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class TeacherRepository(DbContext context) : ITeacherRepository
{
    public Teacher Inserir(Teacher teacher)
    {
        using var conn = context.CreateConnection();
        teacher.Id = conn.ExecuteScalar<int>(
            @"INSERT INTO Teachers (Name, Email, UrlLattes, DataAdmissao)
              VALUES (@Name, @Email, @UrlLattes, @DataAdmissao);
              SELECT last_insert_rowid();", teacher);
        return teacher;
    }

    public bool Atualizar(Teacher teacher)
    {
        using var conn = context.CreateConnection();
        return conn.Execute(
            @"UPDATE Teachers
              SET Name = @Name, Email = @Email, UrlLattes = @UrlLattes, DataAdmissao = @DataAdmissao
              WHERE Id = @Id", teacher) > 0;
    }

    public IEnumerable<Teacher> ListarTodos()
    {
        using var conn = context.CreateConnection();
        return conn.Query<Teacher>("SELECT Id, Name, Email, UrlLattes, DataAdmissao FROM Teachers");
    }

    public Teacher? BuscarPorId(int id)
    {
        using var conn = context.CreateConnection();
        return conn.QueryFirstOrDefault<Teacher>(
            "SELECT Id, Name, Email, UrlLattes, DataAdmissao FROM Teachers WHERE Id = @id", new { id });
    }

    public bool Remover(int id)
    {
        using var conn = context.CreateConnection();
        return conn.Execute("DELETE FROM Teachers WHERE Id = @id", new { id }) > 0;
    }
}