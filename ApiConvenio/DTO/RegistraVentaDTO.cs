using System.ComponentModel.DataAnnotations;

namespace ApiConvenio.DTO
{
    public class RegistraVentaDTO
    {
        //[Required(ErrorMessage = "Se requiere Identificación, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string identificacion { get; set; }

        //[Required(ErrorMessage = "Se requiere el Tipo de Identificación, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string tipoIdentificacion { get; set; }

        //[Required(ErrorMessage = "Se requiere Primer Nombre, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string primerNombre { get; set; }

        public string segundoNombre { get; set; }

        public string apellidoPaterno { get; set; }

        public string apellidoMaterno { get; set; }

        //[Required(ErrorMessage = "Se requiere Chasis, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string chasis { get; set; }

        public string direccion { get; set; }

        public string telefono { get; set; }

        //[Required(ErrorMessage = "Se requiere el Celular, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string celular { get; set; }

        public string email { get; set; }

        public string ejecutiva { get; set; }

        public string plazo { get; set; }

        public string valorproducto { get; set; }

        public string factura { get; set; }

        public string contacto { get; set; }

        //[Required(ErrorMessage = "Se requiere la Provincia, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string provincia { get; set; }

       // [Required(ErrorMessage = "Se requiere la Ciudad, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string ciudad { get; set; }

        public string agencia { get; set; }

        public string ventacondispositivo { get; set; }

        public string fechafactura { get; set; }

        public string concesionario { get; set; } = "NULL";

        public string plazofinanciera { get; set; }

        public string tipoCliente { get; set; }

        public string subsidio { get; set; }

        public string financiera { get; set; }

        public string aseguradora { get; set; }

        public string plazoaseguradora { get; set; }

        //[Required(ErrorMessage = "Se requiere el NegocioID, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string negocioid { get; set; }

        public string localizacion { get; set; }

        public string operacion { get; set; }

    }
}
