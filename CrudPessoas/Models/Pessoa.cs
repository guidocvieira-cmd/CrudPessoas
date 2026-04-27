using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CrudPessoas.Models
{
    public class Pessoa
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        [Index("IX_Email", IsUnique = true)]
        public string Email { get; set; }

        [Required]
        public DateTime DataNascimento { get; set; }
    }
}