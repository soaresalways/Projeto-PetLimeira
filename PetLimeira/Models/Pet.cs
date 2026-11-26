using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetLimeira.Models
{
    public enum Sexo
    {
        M,
        F
    }

    [Table("animal")]
    public class Pet
    {
        [Key]
        [Column("id_animal")]
        public int Id_Animal { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("especie")]
        public string Especie { get; set; } = string.Empty;

        [Column("raca")]
        public string Raca { get; set; } = string.Empty;

        [Column("sexo")]
        public Sexo? Sexo { get; set; }

        [Column("data_nascimento")]
        public DateTime DataNascimento { get; set; }

        [Column("peso")]
        public decimal Peso { get; set; }

        [Column("castrado")]
        public bool Castrado { get; set; }

        [Column("id_tutor")]
        public int Id_Tutor { get; set; }
    }
}