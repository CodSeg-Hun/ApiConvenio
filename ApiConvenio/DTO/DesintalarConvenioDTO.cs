using System.ComponentModel.DataAnnotations;

namespace ApiConvenio.DTO
{
    public class DesintalarConvenioDTO
    {

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string chasis { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string negocioId { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string loteId { get; set; }

        public string operacion { get; set; }

        public string ubicacion { get; set; }

        public string contacto { get; set; }

        public string fechaturno { get; set; } = "";

        public string lugarturno { get; set; } = "";

    }
}
