using System.ComponentModel.DataAnnotations;

namespace ApiConvenio.DTO
{
    public class DesinstalarDTO
    {
      
        //[Required(ErrorMessage = "Se requiere Chasis, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        //[Display(Name = "Chasis")]
        public string chasis { get; set; }

        public string vendedor { get; set; }

        //[Required(ErrorMessage = "Se requiere la Cliente Id, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string clienteId { get; set; }

        //[Required(ErrorMessage = "Se requiere el Cliente Nombre, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string clienteNombre { get; set; }

        public string telefono { get; set; }

        public string concesionario { get; set; }

        public string observacion { get; set; }

        public string agencia { get; set; }

        public string lugar { get; set; }

        public string contacto { get; set; }

        public string producto { get; set; }

        public string ejecutiva { get; set; }

        public string provincia { get; set; }

        public string ciudad { get; set; }

        public string codigoAgencia { get; set; }

        //[Required(ErrorMessage = "Se requiere el NegocioID, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        // [Display(Name = "NegocioID")]
        public string negocioid { get; set; }

    }
}

