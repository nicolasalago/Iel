using System;
using System.ComponentModel.DataAnnotations;
using IEL.Web.Models.Validation;

namespace IEL.Web.Models   // <- ESTE NOME AQUI
{
    public class Estudante
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Display(Name = "CPF")]
        public string CPF { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Endereco { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data de Conclusão")]
        public DateTime? DataConclusao { get; set; }
    }
}
