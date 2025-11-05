using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;


namespace ENVIORAPIDOAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = default!;
        public string Email { get; set; } = default!;

        public string SenhaHash { get; set; } = default!;

         [NotMapped]
        public string? Senha { get; set; }
    }
}