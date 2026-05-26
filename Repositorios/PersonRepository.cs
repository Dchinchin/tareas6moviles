using S5dchinchin.Modelos;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;

namespace S5dchinchin.Repositorios
{
    public class PersonRepository
    {
        private readonly string _dbPath;
        private SQLiteConnection? _conn;

        public string Status { get; private set; } = "";

        public PersonRepository(string dbPath)
        {
            _dbPath = dbPath;
        }

        private void Init()
        {
            if (_conn != null)
                return;

            _conn = new SQLiteConnection(_dbPath);
            _conn.CreateTable<Persona>();
        }

        public bool AddNewPerson(string name)
        {
            try
            {
                Init();

                if (string.IsNullOrWhiteSpace(name))
                    throw new Exception("El nombre es requerido");

                Persona person = new Persona
                {
                    Name = name.Trim()
                };

                _conn!.Insert(person);

                Status = "Dato ingresado correctamente";
                return true;
            }
            catch (Exception ex)
            {
                Status = "Error: " + ex.Message;
                return false;
            }
        }

        public bool UpdatePerson(int id, string name)
        {
            try
            {
                Init();

                if (id <= 0)
                    throw new Exception("Seleccione una persona");

                if (string.IsNullOrWhiteSpace(name))
                    throw new Exception("El nombre es requerido");

                Persona person = new Persona
                {
                    Id = id,
                    Name = name.Trim()
                };

                int rows = _conn!.Update(person);

                if (rows == 0)
                    throw new Exception("No se encontro la persona");

                Status = "Dato actualizado correctamente";
                return true;
            }
            catch (Exception ex)
            {
                Status = "Error: " + ex.Message;
                return false;
            }
        }

        public bool DeletePerson(int id)
        {
            try
            {
                Init();

                if (id <= 0)
                    throw new Exception("Seleccione una persona");

                int rows = _conn!.Delete<Persona>(id);

                if (rows == 0)
                    throw new Exception("No se encontro la persona");

                Status = "Dato eliminado correctamente";
                return true;
            }
            catch (Exception ex)
            {
                Status = "Error: " + ex.Message;
                return false;
            }
        }

        public List<Persona> GetAllPerson()
        {
            try
            {
                Init();
                return _conn!.Table<Persona>().OrderBy(person => person.Id).ToList();
            }
            catch (Exception ex)
            {
                Status = "Error: " + ex.Message;
            }

            return new List<Persona>();
        }
    }
}
