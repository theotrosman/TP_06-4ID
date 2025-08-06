using Microsoft.Data.SqlClient;
using Dapper;

namespace TP06;

public class BD
{
    private static string _connectionString = @"Server=localhost;DataBase=BD06;Integrated Security=True;TrustServerCertificate=True;";

    public static Users LevantarUsuario(string PasswordIngresada)
    {
        Users Users;
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Users WHERE Password = @PPassword";
            Users = connection.QueryFirstOrDefault<Users>(query, new{PPassword = PasswordIngresada});
        }
        return Users;
    }

    /*public static void AgregarUsuario(Users usuario)
    {
        string query = "INSERT INTO Users (Username, Password, Id) VALUES (@pUsername, @pPassword, @pId)";
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Execute(query, new { pUsername = usuario.Username, pPassword = usuario.Password, pId = usuario.UsersId});
        }
    }*/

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
            string query = "SELECT Tareas.Nombre, Tareas.Descripcion, Tareas.Estado, Tareas.TareasId FROM Tareas INNER JOIN TareasXUsers ON Tareas.TareasId = TareasXUsers.TareasId WHERE TareasXUsers.UsersId = @PUserId";
            Tareas = connection.Query<Tareas>(query, new{PUserId = UserId}).ToList();
        }
        return Tareas;
    }














}