using System;
using System.Collections.Generic;
using System.Text;

using Dapper;
using MauiAppConcesionaria.Models;
using Microsoft.Data.Sqlite;

namespace MauiAppConcesionaria.Data
{
    public class Vehiculos
    {
        private SqliteConnection SqliteConnection;

        public Vehiculos(String nombreBdd)
        {
            string rutaBdd = System.IO.Path
                .Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), nombreBdd);
            string cadenaConexion = $"Data Source={rutaBdd};Foreign Keys=True";

            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Vehiculos(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MarcaId INTEGER NOT NULL,
                        Modelo TEXT NOT NULL,
                        Anio INTEGER NOT NULL,
                        Color TEXT NOT NULL,
                        Precio REAL NOT NULL,
                        Kilometraje REAL NOT NULL,
                        FOREIGN KEY (MarcaId) REFERENCES Marcas(Id) ON DELETE CASCADE
                    );";
            SqliteConnection.Execute(sql);
        }
        public Vehiculo Insertar(Vehiculo vehiculo)
        {
            string sql = @"INSERT INTO Vehiculos(MarcaId,Modelo,Anio,Color,Precio,Kilometraje)
                        VALUES (@MarcaId,@Modelo,@Anio,@Color,@Precio,@Kilometraje);
                        SELECT last_insert_rowid();";
            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, vehiculo);
            vehiculo.Id = nuevoId;

            return vehiculo;
        }
        public List<Vehiculo> Leer()
        {
            string sql = @"SELECT * FROM Vehiculos ORDER BY Id;";
            return SqliteConnection.Query<Vehiculo>(sql).AsList();
        }
        public Vehiculo LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Vehiculos WHERE Id=@Id;";
            return SqliteConnection.QueryFirstOrDefault<Vehiculo>(sql, new { Id = id });
        }
        public List<Vehiculo> LeerPorMarca(int marcaId)
        {
            string sql = @"SELECT * FROM Vehiculos WHERE MarcaId=@MarcaId Order by modelo;";
            return SqliteConnection.Query<Vehiculo>(sql, new { MarcaId = marcaId }).AsList();
        }

        public bool Actualizar(Vehiculo vehiculo)
        {
            string sql = @"update Vehiculos Set MarcaId=@MarcaId,Modelo=@Modelo,Anio=@Anio,Color=@Color,Precio=@Precio,Kilometraje=@Kilometraje Where Id=@Id;";
            return SqliteConnection.Execute(sql, vehiculo) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"Delete from Vehiculos where Id=@Id;";
            return SqliteConnection.Execute(sql, new { Id=id})>0;
        }
    }   
}
