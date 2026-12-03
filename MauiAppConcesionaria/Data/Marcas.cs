using System;
using System.Collections.Generic;
using System.Text;

using Dapper;
using MauiAppConcesionaria.Models;
using Microsoft.Data.Sqlite;

namespace MauiAppConcesionaria.Data
{
    public class Marcas
    {
        private SqliteConnection SqliteConnection;

        public Marcas(String nombreBdd)
        {
            string rutaBdd = System.IO.Path
                .Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), nombreBdd);
            string cadenaConexion = $"Data Source={rutaBdd};Foreign Keys=True";

            SqliteConnection=new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Marcas(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        PaisOrigen TEXT NOT NULL
                    );";
            SqliteConnection.Execute(sql);
        }
        
        public Marca Insertar(Marca marca)
        {
            string sql = @"INSERT INTO Marcas(Nombre,PaisOrigen)
                        VALUES (@Nombre,@PaisOrigen);
                        SELECT last_insert_rowid();";
            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, marca);
            marca.Id = nuevoId;

            return marca;
        }

        public List<Marca> Leer()
        {
            string sql = @"SELECT * FROM Marcas ORDER BY Id;";
            return SqliteConnection.Query<Marca>(sql).AsList();
        }

        public Marca LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Marcas WHERE Id=@Id;";
            return SqliteConnection.QueryFirstOrDefault<Marca>(sql, new { Id = id });
        }

        public bool Actualizar(Marca marca)
        {
            string sql = @"update Marcas Set Nombre=@Nombre,PaisOrigen=@PaisOrigen Where Id=@Id;";
            return SqliteConnection.Execute(sql, marca) > 0;
        }

        //Eliminar primero la marca y todo sus vehiculo primero el detalle y luego el maestro

        public bool Eliminar(int id)
        {
            using var transaccion = SqliteConnection.BeginTransaction();

            SqliteConnection.Execute(@"Delete from Vehiculos where MarcaId=@Id;", new { Id=id}, transaccion);

            int filas = SqliteConnection.Execute(@"delete from Marcas where Id=@Id;", new { Id = id }, transaccion);
                
            transaccion.Commit();
            return filas > 0;
        }
    }
}
