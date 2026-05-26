using SQLite;
using System;
using System.Collections.Generic;

using System.Text;

namespace S5dchinchin.Modelos
{
    [Table("persona")]
    public class Persona
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(25)]
        [Column("name")]
        public string Name { get; set; } = "";
    }
}
