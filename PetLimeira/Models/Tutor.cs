using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PetLimeira.Models
{
    [Table("tutor")]
    public class Tutor
    {
        internal object? id_tutor;

        [Key]
        [Column("id_tutor")]
        public int IdTutor { get; set; }

        [Column("nome")]
        public string? nome { get; set; }

        [Column("cpf")]
        public string? cpf { get; set; }

        [Column("rua")]
        public string? rua { get; set; }

        [Column("numero")]
        public string? numero { get; set; }

        [Column("bairro")]
        public string? bairro { get; set; }

        [Column("cep")]
        public string? cep { get; set; }

        [Column("cidade")]
        public string? cidade { get; set; }

        [Column("telefone")]
        public string? telefone { get; set; }

    }
}
