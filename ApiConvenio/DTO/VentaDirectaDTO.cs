using System.ComponentModel.DataAnnotations;

namespace ApiConvenio.DTO
{
    public class VentaDirectaDTO
    {

        //datos del vehiculo
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string chasis { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string marca { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string modelo { get; set; }

        public string tipo { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string color { get; set; }

        public string transmision { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string motor { get; set; }

        public string placa { get; set; }

        public string tipoCombustible { get; set; }

        public string tipoCilindraje { get; set; }

        public string version { get; set; }

        public string tipoTraccion { get; set; }

        public string tipoCabina { get; set; }

        public string numeroPuertas { get; set; }

        public string aireAcondicionado { get; set; }

        public string agencia { get; set; }

        public string aniofabrica { get; set; }

        public string concesionario { get; set; }

        public string financiera { get; set; }

        public string aseguradora { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string negocioId { get; set; }

        // public string accesorio { get; set; }

        // public string operacion { get; set; }

        // public string tipo { get; set; }

        public string ejecutiva { get; set; }

        public string provincia { get; set; }

        public string ciudad { get; set; }

        public string localizacion { get; set; }

        public string fecha { get; set; }

        // public string plazo { get; set; }

        public string contacto { get; set; }


        // public string observacion { get; set; }



        //datos del cliente

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string identificacion { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string tipoIdentificacion { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string primerNombre { get; set; }

        public string segundoNombre { get; set; }

        public string apellidoPaterno { get; set; }

        public string apellidoMaterno { get; set; }

        // //[Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        // //public string chasis { get; set; }

        public string direccion { get; set; }

        public string telefono { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string celular { get; set; }

        public string email { get; set; }

        // //public string ejecutiva { get; set; }

        // //public string plazo { get; set; }

        public string plazodocumento { get; set; }

        public string valorproducto { get; set; }

        public string factura { get; set; }

        //// public string contacto { get; set; }

        // //[Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        // //public string provincia { get; set; }

        // //[Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        // //public string ciudad { get; set; }

        // //public string agencia { get; set; }

        public string ventacondispositivo { get; set; }

        public string fechafactura { get; set; }

        //// public string concesionario { get; set; } = "NULL";

        public string plazofinanciera { get; set; }

        public string tipoCliente { get; set; }

        public string subsidio { get; set; }

        // //public string financiera { get; set; }

        // //public string aseguradora { get; set; }

        public string plazoaseguradora { get; set; }

        // [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        // public string negocioid { get; set; }

        //// public string localizacion { get; set; }

        // //public string operacion { get; set; }
    }
}
