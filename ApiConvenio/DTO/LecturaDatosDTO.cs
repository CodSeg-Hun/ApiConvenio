using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace ApiConvenio.DTO
{
    public class LecturaDatosDTO
    {

        public string name { get; set; }

        public string correo { get; set; }

        public string titulo { get; set; }

        public string lote { get; set; }

        public List<Datos> value { get; set; }
    }

    public class Datos
    {
        //[Required]
        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string negocio { get; set; }

        public string ruc_concesionaria { get; set; } = "";

        public string concesionaria { get; set; } = "";

        public string motor { get; set; } = "";

        [Required(ErrorMessage = "El campo {0} es requerido, por favor verificar")]
        public string chasis { get; set; } = "";

        public string marca { get; set; } = "";

        public string codmarca { get; set; } = "";

        public string modelo { get; set; } = "";

        public string codmodelo { get; set; } = "";

        public string tipo { get; set; } = "";

        public string color { get; set; } = "";

        public string codcolor { get; set; } = "";

        public string transmision { get; set; } = "";

        public string codtransmision { get; set; } = "";

        public string tipo_combustible { get; set; } = "";

        public string codtipo_combustible { get; set; } = "";

        public string tipo_cabina { get; set; } = "";

        public string codtipo_cabina { get; set; } = "";

        public string tipo_cilindraje { get; set; } = "";

        public string codtipo_cilindraje { get; set; } = "";

        public string tipo_traccion { get; set; } = "";

        public string codtipo_traccion { get; set; } = "";

        public string version { get; set; } = "";

        public string codversion { get; set; } = "";

        public string anio_fabrica { get; set; } = "";

        public string fecha_instalacion { get; set; } = "";

        public string aire_acondicionado { get; set; } = "";

        public string numero_puertas { get; set; } = "";

        public string ejecutiva { get; set; } = "";

        public string agencia { get; set; } = "";

        public string codagencia { get; set; } = "";

        public string provincia { get; set; } = "";

        public string codprovincia { get; set; } = "";

        public string ciudad { get; set; } = "";

        public string codciudad { get; set; } = "";

        public string lugar_instalacion { get; set; } = "";

        public string ruc_aseguradora { get; set; } = "";

        public string ruc_financiera { get; set; } = "";

        public string aseguradora { get; set; } = "";

        public string financiera { get; set; } = "";

        public string placa { get; set; } = "";

        public string contacto { get; set; } = "";

        public string tipo_vehiculo { get; set; } = "";

        public string codtipo_vehiculo { get; set; } = "";

        public string guardar { get; set; } = "";

        public string mensaje_error { get; set; } = "";
       
        public string valido { get; set; } = "";

        public string fecha { get; set; }

        //desinstalacion
        public string vendedor { get; set; } = "";

        public string cliente_id { get; set; } = "";

        public string cliente_nombre { get; set; } = "";

        public string telefono1 { get; set; } = "";

        public string telefono2 { get; set; } = "";

        public string motivo { get; set; } = "";

        public string observacion { get; set; } = "";

        public string lugar { get; set; } = "";

        //cliente
        public string numero_identificacion { get; set; } = "";

        public string tipo_cliente { get; set; } = "";

        public string codtipo_cliente { get; set; } = "";

        public string tipo_identificacion { get; set; } = "";

        public string codtipo_identificacion { get; set; } = "";
       
        public string apellido_paterno { get; set; } = "";

        public string apellido_materno { get; set; } = "";

        public string primer_nombre { get; set; } = "";

        public string segundo_nombre { get; set; } = "";

        public string direccion_cliente { get; set; } = "";

        public string telefono_cliente { get; set; } = "";

        public string celular_cliente { get; set; } = "";

        public string direccion_email { get; set; } = "";

        public string plazo { get; set; } = "";

        public string subsidio { get; set; } = "";

        public string plazo_aseguradora { get; set; } = "";

        public string valor { get; set; } = "";

        public string plazo_financiera { get; set; } = "";

        public string fecha_factura { get; set; } = "";

        public string factura { get; set; } = "";

        public string valorproducto { get; set; } = "";

        public string ventacondispositivo { get; set; } = "";

        //proceso tde

        public string idExterno { get; set; } = "";

        public string ordenInstalacion { get; set; } = "";


    }
}
