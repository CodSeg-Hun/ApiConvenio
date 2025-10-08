using System.ComponentModel.DataAnnotations;

namespace ApiConvenio.DTO
{
    public class CrearDTO
    {
        //[Required(ErrorMessage = "Se requiere Chasis, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string chasis { get; set; }

        //[Required(ErrorMessage = "Se requiere la Marca, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string marca { get; set; }

       // [Required(ErrorMessage = "Se requiere el Modelo, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string modelo { get; set; }

      //  [Required(ErrorMessage = "Se requiere el Tipo Vehículo, por favor verificar")]
        public string tipoVehiculo { get; set; }

        //[Required(ErrorMessage = "Se requiere el Color, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string color { get; set; }

        public string transmision { get; set; }

       // [Required(ErrorMessage = "Se requiere el Motor, por favor verificar")]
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

        // [Required(ErrorMessage = "Se requiere la Agencia, por favor verificar")]
        //[Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string agencia { get; set; } 

      //  [Required(ErrorMessage = "Se requiere el Año de Fabrica, por favor verificar")]
        public string aniofabrica { get; set; }

        public string concesionario { get; set; }

        public string financiera { get; set; }

        public string aseguradora { get; set; }

        //[Required(ErrorMessage = "Se requiere el NegocioID, por favor verificar")]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string negocioId { get; set; }

        public string accesorio { get; set; }

        public string operacion { get; set; }

        public string tipo { get; set; }

        public string ejecutiva { get; set; }

        public string provincia { get; set; }

        public string ciudad { get; set; }

        public string localizacion { get; set; }

        public string fecha { get; set; }

        public string plazo { get; set; }

        public string contacto { get; set; }

       // public string lugar { get; set; }

        public string observacion { get; set; }

        public string fechaturno { get; set; } = "";

        public string lugarturno { get; set; } = "";

    }
}
