using ExamenBEntronos3evalucion;
using MySql.Data.MySqlClient; 
using System;
using System.Collections.Generic;

public class GestorBD
{
    private MySqlConnection conexion;
    private string cadenaConexion;

    public GestorBD()
    {
        
        MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
        builder.Server = "localhost";
        builder.UserID = "root";
        builder.Password = ""; 
        builder.Database = "Albun";

        cadenaConexion = builder.ConnectionString;
        conexion = new MySqlConnection(cadenaConexion);
    }

    public void Insertar(Albun p)
    {
        string sql = "INSERT INTO album (titulo, artista, anyo, disponible) VALUES (@titulo, @artista, @anyo, @disponible)";

        try
        {
            conexion.Open();
            MySqlCommand comando = new MySqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@titulo", p.Titulo);
            comando.Parameters.AddWithValue("@artista", p.Artista);
            comando.Parameters.AddWithValue("@anyo", p.Anyo);
            comando.Parameters.AddWithValue("@disponible", p.Disponible);

            comando.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al insertar: " + ex.Message);
        }
        finally
        {
            conexion.Close();
        }
    }

    public List<Albun> ObtenerTodos()
    {
        List<Albun> lista = new List<Albun>();
        string sql = "SELECT * FROM album";

        try
        {
            conexion.Open();
            MySqlCommand comando = new MySqlCommand(sql, conexion);
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Albun nuevoAlbum = new Albun();
                nuevoAlbum.Titulo = reader.GetString("titulo");
                nuevoAlbum.Artista = reader.GetString("artista");
                nuevoAlbum.Anyo = reader.GetInt32("anyo");
                nuevoAlbum.Disponible = reader.GetBoolean("disponible");

                lista.Add(nuevoAlbum);
            }
            reader.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al leer: " + ex.Message);
        }
        finally
        {
            conexion.Close();
        }

        return lista;
    }
}

