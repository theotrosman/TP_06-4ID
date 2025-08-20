using Microsoft.Data.SqlClient;
using Dapper;
using System.Data;

namespace TP06;

public class BD
{
    private static string _connectionString = @"Server=localhost;DataBase=BD06;Integrated Security=True;TrustServerCertificate=True;";

    public static Users LevantarUsuario(string PasswordIngresada, string Username)
    {
        Users UserActual = null;
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Users WHERE Password = @PPassword AND Username = @PUsername";
            UserActual = connection.QueryFirstOrDefault<Users>(query, new{PPassword = PasswordIngresada, PUsername = Username});
        }
        return UserActual;
    }

    public static void AgregarUsuario(string Username, string Password)
    {
        string query = "INSERT INTO Users (Username, Password) VALUES (@pUsername, @pPassword)";
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Execute(query, new { pUsername = Username, pPassword = Password});
        }
    }

    public static int EliminarUsuario(string userAEliminar)
    {
        string query = "DELETE FROM Users WHERE Username = @Username";
        int registrosAfectados = 0;
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            registrosAfectados = connection.Execute(query, new { userAEliminar });
        }
        return registrosAfectados;
    }

    public static List<Tareas> LevantarTareas(int UserId)
    {
        List<Tareas>Tareas = new List<Tareas>();
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT T.Nombre, T.Descripcion, T.Estado, T.TareasId FROM Tareas T INNER JOIN TareasXUsers TXU ON T.TareasId = TXU.TareasId WHERE TXU.UsersId = @PUserId";
            Tareas = connection.Query<Tareas>(query, new{PUserId = UserId}).ToList();
        }
        return Tareas;
    }

    // --- Nuevos métodos Usuarios ---
    public static Users? TraerUsuarioPorId(int usersId)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "SELECT TOP 1 * FROM Users WHERE UsersId = @usersId";
        return connection.QueryFirstOrDefault<Users>(sql, new { usersId });
    }

    public static Users? TraerUsuarioPorUsername(string username)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "SELECT TOP 1 * FROM Users WHERE Username = @username";
        return connection.QueryFirstOrDefault<Users>(sql, new { username });
    }

    public static bool ExisteUsername(string username)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM Users WHERE Username = @username) THEN 1 ELSE 0 END";
        return connection.ExecuteScalar<int>(sql, new { username }) == 1;
    }

    // --- Nuevos métodos Tareas ---
    public static int CrearTarea(string nombre, string descripcion)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = @"INSERT INTO Tareas (Nombre, Descripcion, Estado) VALUES (@nombre, @descripcion, 0); SELECT CAST(SCOPE_IDENTITY() as int);";
        return connection.ExecuteScalar<int>(sql, new { nombre, descripcion });
    }

    public static void VincularTareaConUsuario(int tareaId, int userId, bool esCreador)
    {
        using var connection = new SqlConnection(_connectionString);
        // La tabla TareasXUsers no tiene IDENTITY en Id, generamos un Id secuencial simple.
        int nuevoId = connection.ExecuteScalar<int>("SELECT ISNULL(MAX(Id),0)+1 FROM TareasXUsers");
        string sql = "INSERT INTO TareasXUsers (UsersId, TareasId, Id, Creador) VALUES (@userId, @tareaId, @nuevoId, @creador)";
        connection.Execute(sql, new { userId, tareaId, nuevoId, creador = esCreador ? 1 : 0 });
    }

    public static Tareas? TraerTareaPorId(int tareaId)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "SELECT TOP 1 * FROM Tareas WHERE TareasId = @tareaId";
        return connection.QueryFirstOrDefault<Tareas>(sql, new { tareaId });
    }

    public static void EditarTarea(int tareaId, string nombre, string descripcion)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "UPDATE Tareas SET Nombre = @nombre, Descripcion = @descripcion WHERE TareasId = @tareaId";
        connection.Execute(sql, new { tareaId, nombre, descripcion });
    }

    public static void MarcarTareaEstado(int tareaId, int estado)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "UPDATE Tareas SET Estado = @estado WHERE TareasId = @tareaId";
        connection.Execute(sql, new { tareaId, estado });
    }

    public static void EliminarTarea(int tareaId)
    {
        using(var connection = new SqlConnection(_connectionString))
        {
            string query = "UPDATE Tareas SET Estado = 2 WHERE TareasId = @tareaId";
            connection.Execute(query, new { tareaId });
        }
    }

    public static bool EsCreadorDeTarea(int tareaId, int userId)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM TareasXUsers WHERE TareasId = @tareaId AND UsersId = @userId AND Creador = 1) THEN 1 ELSE 0 END";
        return connection.ExecuteScalar<int>(sql, new { tareaId, userId }) == 1;
    }

    public static List<Tareas> LevantarTareasCompartidas(int userId)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = @"SELECT T.Nombre, T.Descripcion, T.Estado, T.TareasId
                        FROM Tareas T
                        INNER JOIN TareasXUsers TXU ON T.TareasId = TXU.TareasId
                        WHERE TXU.UsersId = @userId AND TXU.Creador = 0";
        return connection.Query<Tareas>(sql, new { userId }).ToList();
    }

    public static List<Users> ListarUsuariosExcepto(int userId, int? tareaId = null)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "SELECT * FROM Users WHERE UsersId <> @userId";
        
        if (tareaId.HasValue)
        {
            sql += " AND UsersId NOT IN (SELECT UsersId FROM TareasXUsers WHERE TareasId = @tareaId)";
            return connection.Query<Users>(sql, new { userId, tareaId }).ToList();
        }
        
        return connection.Query<Users>(sql, new { userId }).ToList();
    }

    public static bool UsuarioYaTieneAcceso(int tareaId, int userId)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM TareasXUsers WHERE TareasId = @tareaId AND UsersId = @userId) THEN 1 ELSE 0 END";
        return connection.ExecuteScalar<int>(sql, new { tareaId, userId }) == 1;
    }

    public static List<Users> ObtenerUsuariosCompartidos(int tareaId)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = @"SELECT U.* FROM Users U 
                      INNER JOIN TareasXUsers TXU ON U.UsersId = TXU.UsersId 
                      WHERE TXU.TareasId = @tareaId AND TXU.Creador = 0";
        return connection.Query<Users>(sql, new { tareaId }).ToList();
    }

    public static void RevocarAcceso(int tareaId, int userId)
    {
        using var connection = new SqlConnection(_connectionString);
        string sql = "DELETE FROM TareasXUsers WHERE TareasId = @tareaId AND UsersId = @userId AND Creador = 0";
        connection.Execute(sql, new { tareaId, userId });
    }

    public static void ReemplazarCompartidos(int tareaId, IEnumerable<int> userIds)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var tx = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            // Solo eliminar usuarios que no están en la nueva lista
            var usuariosActuales = connection.Query<int>("SELECT UsersId FROM TareasXUsers WHERE TareasId = @tareaId AND Creador = 0", new { tareaId }, tx);
            var usuariosAEliminar = usuariosActuales.Except(userIds);
            
            foreach (var uid in usuariosAEliminar)
            {
                connection.Execute("DELETE FROM TareasXUsers WHERE TareasId = @tareaId AND UsersId = @uid AND Creador = 0", new { tareaId, uid }, tx);
            }
            
            // Solo agregar usuarios que no tienen ya acceso
            foreach (var uid in userIds.Distinct())
            {
                if (!UsuarioYaTieneAcceso(tareaId, uid))
                {
                    int nuevoId = connection.ExecuteScalar<int>("SELECT ISNULL(MAX(Id),0)+1 FROM TareasXUsers", transaction: tx);
                    connection.Execute("INSERT INTO TareasXUsers (UsersId, TareasId, Id, Creador) VALUES (@uid, @tareaId, @nuevoId, 0)", new { uid, tareaId, nuevoId }, tx);
                }
            }
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
        finally
        {
            connection.Close();
        }
    }

    public static List<Tareas> LevantarTareasEliminadas(int userId)
    {
        using(var connection = new SqlConnection(_connectionString))
        {
            string query = @"SELECT T.Nombre, T.Descripcion, T.Estado, T.TareasId FROM Tareas T 
                              INNER JOIN TareasXUsers TXU ON T.TareasId = TXU.TareasId 
                              WHERE TXU.UsersId = @PUserId AND T.Estado = 2";
            return connection.Query<Tareas>(query, new{PUserId = userId}).ToList();
        }
    }

    public static void RecuperarTarea(int tareaId, int userId)
    {
        using(var connection = new SqlConnection(_connectionString))
        {
            string query = "UPDATE Tareas SET Estado = 0 WHERE TareasId = @tareaId";
            connection.Execute(query, new { tareaId });
        }
    }
}