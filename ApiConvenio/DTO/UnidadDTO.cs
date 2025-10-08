using System;
using System.ComponentModel.DataAnnotations;

namespace ApiConvenio.DTO
{
    public class UnidadDTO
    {
        // [Required(ErrorMessage = "Se requiere el NegocioID, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]

       // [Display(Name = "NegocioID")]
        public string negocioid { get; set; }

       // [Required(ErrorMessage = "Se requiere Chasis, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        //[Display(Name = "Chasis")]
        public string chasis { get; set; }
    }
}
