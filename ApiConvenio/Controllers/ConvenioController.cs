using ApiConvenio.Clases;
using ApiConvenio.DTO;
using ApiConvenio.Modelo;
using ApiConvenio.Repositorio;
using ApiConvenio.Repositorio.IRepositorio;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace ApiConvenio.Controllers
{
    [ApiController]
    [Route("Convenio")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ConvenioController : Controller
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<ConvenioController> log;
        private readonly IConsultarEnMemoria repositorio;
        protected RespuestAPI _respuestaApi;
        // private readonly RoleManager<IdentityRole> _roleManager; , RoleManager<IdentityRole> roleManager
        public ConvenioController(IConfiguration configuration, ILogger<ConvenioController> l, IConsultarEnMemoria r)
        {
            this.configuration = configuration;
            this.log = l;
            this.repositorio = r;
            this._respuestaApi = new();
            //this._roleManager = roleManager;
        }


        [HttpPost]
        [Authorize]
        [Route("ConsultarUnidad")]
        public ActionResult<List<UnidadRespDTO>> ConsultaUnidad([FromBody] UnidadDTO p)
        {
            Boolean bandera = true;
            List<UnidadRespDTO> respuesta = null;
            //String mensaje = "";
            //UnidadRespDTO myObj = null;
            // string jsonData = SerializarMensaje("not found");
            //string.IsNullOrEmpty(value.ToString())
            //if (p.chasis == "" || p.chasis.ToUpper() == "NULL")
            if (string.IsNullOrEmpty(p.chasis.ToString()) || p.chasis.ToUpper() == "NULL")
            {
                //jsonData = SerializarMensaje("Se requiere Chasis, por favor verificar");
                //mensaje = "Se requiere Chasis, por favor verificar";
                bandera = false;
            }
            else if (string.IsNullOrEmpty(p.negocioid.ToString()) || p.negocioid.ToUpper() == "NULL")
            {
                //jsonData = SerializarMensaje("Se requiere el NegocioID, por favor verificar");
                //mensaje = "Se requiere el NegocioID, por favor verificar";
                bandera = false;
            }

            //if (p.negocioid == "20")
            //{
            //  bandera = true;
            //}
            //else
            //{
            //    bandera = false;
            //}
            if (bandera)
            {

                DataSet cnstGenrl = new DataSet();
                cnstGenrl = ConsultarSQLServer.ConsultaChasis(p.negocioid, p.chasis);
                if (cnstGenrl.Tables.Count > 0)
                {
                    DataTable tabla = new DataTable();
                    tabla.Columns.Add("RESULTADO", typeof(string));
                    //string jsonData = SerializarMensaje("not found");
                    string jsonData = "";
                    if (cnstGenrl.Tables[0].Rows.Count > 0)
                    {
                        tabla = cnstGenrl.Tables[0];
                        DataTable firstTable = tabla;
                        //ConvertJson serializar = new ConvertJson();
                        jsonData = JsonConvert.SerializeObject(firstTable);
                    }
                    respuesta = JsonConvert.DeserializeObject<List<UnidadRespDTO>>(jsonData);


                }

                //else
                //{
                //    _respuestaApi.StatusCode = HttpStatusCode.BadRequest;
                //    _respuestaApi.IsSuccess = false;
                //    _respuestaApi.ErrorMessages.Add("El nombre de usuario ya existe");
                //    return BadRequest(_respuestaApi);
                //}

            }
            //JObject obj = JObject.Parse(jsonData);
            return respuesta;
        }


        [HttpPost]
        [Authorize]
        [Route("CrearUnidad")]
        public ActionResult<RespuestaDTO> CrearUnidad([FromBody] CrearDTO p)
        {
            RespuestaDTO respuesta = null;
            Boolean latam = false;
            Boolean bandera = true;
            string fecha = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            p.fecha = fecha;
            //Ambacar
            if (p.negocioId == "20")
            {
                p.ejecutiva = "EVAMBA";
                p.provincia = "TUNGURAHUA";
                p.ciudad = "AMBATO";
                p.localizacion = "AMBACAR";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1890010705001;AMBACAR";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1890010705001;AMBACAR";
            }
            //MareAuto Peru
            if (p.negocioId == "21")
            {
                latam = true;
                p.ejecutiva = "EVMARE";
                p.observacion = "PERU";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "";
                if (p.financiera == null || string.IsNullOrEmpty(p.financiera.ToString()))
                    p.financiera = "";
                if (p.aseguradora == null || string.IsNullOrEmpty(p.aseguradora.ToString()))
                    p.aseguradora = "";
                if (p.operacion == "009")
                {
                    p.ciudad = "PERU";
                    p.provincia = "PERU";
                    p.agencia = "MAREAUTO";
                    p.plazo = "0";
                    p.localizacion = "PERU";
                }
            }
            //MareAuto Colombia
            if (p.negocioId == "22")
            {
                latam = true;
                p.ejecutiva = "EVMARE";
                p.observacion = "COLOMBIA";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "";
                if (p.financiera == null || string.IsNullOrEmpty(p.financiera.ToString()))
                    p.financiera = "";
                if (p.aseguradora == null || string.IsNullOrEmpty(p.aseguradora.ToString()))
                    p.aseguradora = "";
                if (p.operacion == "009")
                {
                    p.ciudad = "BOGOTA";
                    p.provincia = "BOGOTA";
                    p.agencia = "MAREAUTO";
                    p.plazo = "0";
                    p.localizacion = "COLOMBIA";
                }
            }
            //MareAuto Ecuador
            if (p.negocioId == "23")
            {
                latam = true;
                p.ejecutiva = "EVMARE";
                p.observacion = "ECUADOR";
                //if (p.concesionario == null)
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1791279743001;MAREAUTO";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1791279743001;MAREAUTO";

                if (p.operacion=="009")
                {
                    p.ciudad = "GUAYAQUIL";
                    p.provincia = "GUAYAS";
                    p.agencia = "MAREAUTO";
                    p.plazo = "0";
                    p.localizacion = "ECUADOR";
                    p.tipo = "SCN";
                //    respuesta = new RespuestaDTO { message = "Operación no permitida", code = "404", };
                //    bandera = false;
                }
                if (p.fechaturno == null || string.IsNullOrEmpty(p.fechaturno.ToString()))
                    p.fechaturno = "01/01/1900";

            }
            //Cresa
            if (p.negocioId == "24")
            {
                p.agencia = "CRESA";
                p.ejecutiva = "EVCRES";
                p.observacion = "ECUADOR";
                //if (p.concesionario == null)
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "0993385899001;CRESA";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "0993385899001;CRESA";
            }
            //ICESA
            if (p.negocioId == "17")
            {
                p.ejecutiva = "EVICES";
                p.observacion = "ECUADOR";
                p.provincia = "PICHINCHA";
                p.ciudad = "QUITO";
                //if (p.concesionario == null)
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "0990043027001;ICESA";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "0990043027001;ICESA";
            }          
            //Automekano
            if (p.negocioId == "25")
            {
                p.ejecutiva = "EVMEKN";
                //p.provincia = "TUNGURAHUA";
                //p.ciudad = "AMBATO";
                //p.localizacion = "AUTOMEKANO";
                p.accesorio = "";
                p.operacion = "";
                p.numeroPuertas = "5";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1891715664001;AUTOMEKANO";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1891715664001;AUTOMEKANO";
            }
            //CONECEL SMART
            if (p.negocioId == "26")
            {
                p.ejecutiva = "EVCONE";
                p.numeroPuertas = "5";
                p.agencia = "CONECEL SMART";
                p.observacion = "CONECEL SMART";
                if (p.provincia == null || string.IsNullOrEmpty(p.provincia.ToString()))
                    p.provincia = "GUAYAS";
                if (p.ciudad == null || string.IsNullOrEmpty(p.ciudad.ToString()))
                    p.ciudad = "GUAYAQUIL";

            }
            //CONVENIO MARESA
            if (p.negocioId == "28")
            {
                respuesta = new RespuestaDTO { message = "Operación no permitida", code = "404", };
                bandera = false;
            }
            //DPWORLD
            if (p.negocioId == "29")
            {
                p.ejecutiva = "EJECUT";
                p.numeroPuertas = "5";
                p.agencia = "DPWORLD";
                p.observacion = "DPWORLD";
                if (p.provincia == null || string.IsNullOrEmpty(p.provincia.ToString()))
                    p.provincia = "GUAYAS";
                if (p.ciudad == null || string.IsNullOrEmpty(p.ciudad.ToString()))
                    p.ciudad = "GUAYAQUIL";

            }
            //CONVENIO GALARMOVIL
            if (p.negocioId == "30")
            {
                respuesta = new RespuestaDTO { message = "Operación no permitida", code = "404", };
                bandera = false;
            }
            //if (p.negocioId == "23" || p.negocioId == "20" || p.negocioId == "24" || p.negocioId == "25")
            if ((!latam) || p.negocioId == "23")
            {
                if (p.financiera == null || string.IsNullOrEmpty(p.financiera.ToString()))
                    p.financiera = "9980000000004;SIN BANCO / FINANCIERA";
                if (p.financiera == "" || (p.financiera.Length) < 10 || p.financiera.ToUpper() == "NULL")
                    p.financiera = "9980000000004;SIN BANCO / FINANCIERA";

                if (p.aseguradora == null || string.IsNullOrEmpty(p.aseguradora.ToString()))
                    p.aseguradora = "9980000000005;SIN ASEGURADORA";
                if (p.aseguradora == "" || (p.aseguradora.Length) < 10 || p.aseguradora.ToUpper() == "NULL")
                    p.aseguradora = "9980000000005;SIN ASEGURADORA";

                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "9980000000006;SIN CONCESIONARIOS";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "9980000000006;SIN CONCESIONARIOS";

            }

            if (p.transmision == null || string.IsNullOrEmpty(p.transmision.ToString()))
                p.transmision = "NO DEFINIDO";
            if (p.transmision == "" || p.transmision.ToUpper() == "NULL")
                p.transmision = "NO DEFINIDO";
            
            if (p.placa == null || string.IsNullOrEmpty(p.placa.ToString()))
                p.placa = "S/P";
            if (p.placa == "" || p.placa.ToUpper() == "NULL")
                p.placa = "S/P";
            
            if (p.tipoCombustible == null || string.IsNullOrEmpty(p.tipoCombustible.ToString()))
                p.tipoCombustible = "NO DEFINIDO";
            if (p.tipoCombustible == "" || p.tipoCombustible.ToUpper() == "NULL")          
                p.tipoCombustible = "NO DEFINIDO";
            
            if (p.tipoCilindraje == null || string.IsNullOrEmpty(p.tipoCilindraje.ToString()))
                p.tipoCilindraje = "NO DEFINIDO";
            if (p.tipoCilindraje == "" || p.tipoCilindraje.ToUpper() == "NULL")
            {
                p.tipoCilindraje = "NO DEFINIDO";
            }

            if (p.contacto == null || string.IsNullOrEmpty(p.contacto.ToString()))
                p.contacto = "";

            if (p.version == null || string.IsNullOrEmpty(p.version.ToString()))
                p.version = "NO DEFINIDO";
            if (p.version == "" || p.version.ToUpper() == "NULL")
            {
                p.version = "NO DEFINIDO";
            }

            if (p.tipoTraccion == null || string.IsNullOrEmpty(p.tipoTraccion.ToString()))
                p.tipoTraccion = "NO DEFINIDO";
            if (p.tipoTraccion == "" || p.tipoTraccion.ToUpper() == "NULL")
            {
                p.tipoTraccion = "NO DEFINIDO";
            }

            if (p.tipoCabina == null || string.IsNullOrEmpty(p.tipoCabina.ToString()))
                p.tipoCabina = "NO DEFINIDO";
            if (p.tipoCabina == "" || p.tipoCabina.ToUpper() == "NULL")
            {
                p.tipoCabina = "NO DEFINIDO";
            }

            if (p.numeroPuertas == null || string.IsNullOrEmpty(p.numeroPuertas.ToString()))
                p.numeroPuertas = "1";
            if (p.numeroPuertas == "" || p.numeroPuertas.ToUpper() == "NULL")
            {
                p.numeroPuertas = "1";
            }

            if (p.aireAcondicionado == null || string.IsNullOrEmpty(p.aireAcondicionado.ToString()))
                p.aireAcondicionado = "S";
            if (p.aireAcondicionado == "" || p.aireAcondicionado.ToUpper() == "NULL")
            {
                p.aireAcondicionado = "S";
            }

            if (p.aniofabrica == null || string.IsNullOrEmpty(p.aniofabrica.ToString()))
                p.aniofabrica = string.Format("{0:yyyy}", DateTime.Now);
            if (p.aniofabrica == "" || p.aniofabrica.ToUpper() == "NULL")
            {
                p.aniofabrica = string.Format("{0:yyyy}", DateTime.Now);
            }

            if (p.tipoVehiculo == null || string.IsNullOrEmpty(p.tipoVehiculo.ToString()))
                p.tipoVehiculo = "AUTO";
            if (p.tipoVehiculo == "" || p.tipoVehiculo.ToUpper() == "NULL")
            {
                p.tipoVehiculo = "AUTO";
            }

            String datconcesionario = p.concesionario;
            if (latam)
            {
                if (p.plazo == null)
                {
                    // respuesta.message = "Se requiere el Producto, por favor verificar";
                    respuesta = new RespuestaDTO { message = "Se requiere el Plazo, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (p.plazo == "" || p.plazo.ToUpper() == "NULL")
                {
                    respuesta = new RespuestaDTO { message = "Se requiere el Plazo, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (p.operacion == "" || p.operacion.ToUpper() == "NULL")
                {
                    // respuesta.message = "Se requiere el Producto, por favor verificar";
                    respuesta = new RespuestaDTO { message = "Se requiere la Operación, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (p.tipo == "" || p.tipo.ToUpper() == "NULL")
                {
                    // respuesta.message = "Se requiere el Producto, por favor verificar";
                    respuesta = new RespuestaDTO { message = "Se requiere el Tipo del Producto, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (p.tipoVehiculo == "" || p.tipoVehiculo.ToUpper() == "NULL")
                {
                    // respuesta.message = "Se requiere el Producto, por favor verificar";
                    respuesta = new RespuestaDTO { message = "Se requiere el Tipo del Vehículo, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (p.agencia == "" || p.agencia.ToUpper() == "NULL")
                {
                    // respuesta.message = "Se requiere el Producto, por favor verificar";
                    respuesta = new RespuestaDTO { message = "Se requiere la agencia, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (p.negocioId == "23" || p.negocioId == "25")
                {
                    if (p.ciudad == "" || p.ciudad.ToUpper() == "NULL")
                    {
                        // respuesta.message = "Se requiere el Producto, por favor verificar";
                        respuesta = new RespuestaDTO { message = "Se requiere la Ciudad, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (p.provincia == "" || p.provincia.ToUpper() == "NULL")
                    {
                        // respuesta.message = "Se requiere el Producto, por favor verificar";
                        respuesta = new RespuestaDTO { message = "Se requiere la Provincia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                }
            } else
            {
                if (p.agencia == "" || p.agencia.ToUpper() == "NULL")
                {
                    // respuesta.message = "Se requiere el Producto, por favor verificar";
                    respuesta = new RespuestaDTO { message = "Se requiere la agencia, por favor verificar", code = "404", };
                    bandera = false;
                }
            }
            if ((!latam) || p.negocioId == "23")
            {
                string datMarca = "";
                string datTipoCabina = "";
                string datTipoCilindraje = "";
                string datColor = "";
                string datProvincia = "";
                string datTipoCombustible = "";
                string datTipoTraccion = "";
                string datTransmision = "";
                string datVersion = "";
                string datCiudad = "";
                string datModelo = "";
                string datTipoVehiculo = "";
                string datAgencia = "";
                string concesionario = "";
                string financiera = "";
                string aseguradora = "";

                if (bandera)
                {
                    concesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart());
                    financiera = Utilidades.Catalogo(texto: ((p.financiera.ToUpper()).TrimEnd()).TrimStart());
                    aseguradora = Utilidades.Catalogo(texto: ((p.aseguradora.ToUpper()).TrimEnd()).TrimStart());
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoCabina.ToUpper(), proceso: 2, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato de Tipo Cabina, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo Cabina, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoCilindraje.ToUpper(), proceso: 3, negocioId: p.negocioId) == 0)
                    {
                        // jsonData = SerializarMensaje("Error en dato en Tipo Cilindraje, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Tipo Cilindraje, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: datconcesionario, proceso: 6, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato en Concesionario, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Concesionario, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.marca.ToUpper(), proceso: 9, negocioId: p.negocioId) == 0)
                    {
                        // jsonData = SerializarMensaje("Error en dato en Marca, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Marca, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.color.ToUpper(), proceso: 5, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato en Color, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Color, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.transmision.ToUpper(), proceso: 19, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato en Transmisión, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Transmisión, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoCombustible.ToUpper(), proceso: 13, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato en Tipo Combustible, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Tipo Combustible, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.version.ToUpper(), proceso: 20, negocioId: p.negocioId) == 0)
                    {
                        // jsonData = SerializarMensaje("Error en dato en Version, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Version, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoTraccion.ToUpper(), proceso: 18, negocioId: p.negocioId) == 0)
                    {
                        // jsonData = SerializarMensaje("Error en dato en Tipo Traccion, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Tipo Traccion, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.provincia.ToUpper(), proceso: 11, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato en Provincia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                }

                if (bandera)
                {
                    System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 2, ((p.tipoCabina.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoCabina = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        // jsonData = SerializarMensaje("Error al Consultar el Tipo Cabina, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 3, ((p.tipoCilindraje.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoCilindraje = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar el Tipo Cilindraje, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Cilindraje, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 5, ((p.color.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datColor = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar el Color, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar el Color, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 9, ((p.marca.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datMarca = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        // jsonData = SerializarMensaje("Error al Consultar la Marca, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Marca, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 11, ((p.provincia.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datProvincia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Provincia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Provincia, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 13, ((p.tipoCombustible.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoCombustible = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar el Tipo Combustible, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Combustible, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 18, ((p.tipoTraccion.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoTraccion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar el Tipo Tracción, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Tracción, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 19, ((p.transmision.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTransmision = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Transmision, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Transmision, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 20, ((p.version.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datVersion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Versión, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Versión, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    // NO MOVERLO
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.ciudad.ToUpper()).TrimEnd()).TrimStart() + ";" + datProvincia, proceso: 4, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = "{\"results\": [{\"CODIGO\": \"404\",\"DESCRIPCION\": \"Error en dato en Ciudad, por favor verificar\"}]}";
                        respuesta = new RespuestaDTO { message = "Error en dato en Ciudad, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 4, ((p.ciudad.ToUpper()).TrimEnd()).TrimStart(), datProvincia);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datCiudad = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Ciudad, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Ciudad, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.modelo.ToUpper()).TrimEnd()).TrimStart() + ";" + datMarca, proceso: 10, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = "{\"results\": [{\"CODIGO\": \"404\",\"DESCRIPCION\": \"Error en dato en Modelo, por favor verificar\"}]}";
                        respuesta = new RespuestaDTO { message = "Error en dato en Modelo, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 10, ((p.modelo.ToUpper()).TrimEnd()).TrimStart(), datMarca);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datModelo = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar el Modelo, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar el Modelo, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.tipoVehiculo.ToUpper()).TrimEnd()).TrimStart() + ";" + datMarca + ";" + datModelo, proceso: 17, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = "{\"results\": [{\"CODIGO\": \"404\",\"DESCRIPCION\": \"Error en dato el Tipo Vehiculo, por favor verificar\"}]}";
                        respuesta = new RespuestaDTO { message = "Error en dato el Tipo Vehiculo, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 17, ((p.tipoVehiculo.ToUpper()).TrimEnd()).TrimStart(), datMarca + ";" + datModelo);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoVehiculo = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar el Tipo de Vehiculo, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Vehiculo, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.agencia.ToUpper()).TrimEnd()).TrimStart() + ";" + concesionario + ";" + datProvincia + ";" + datCiudad, proceso: 21, negocioId: p.negocioId) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato el Agencia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato el Agencia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 21, ((p.agencia.ToUpper()).TrimEnd()).TrimStart(), concesionario + ";" + datProvincia + ";" + datCiudad);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datAgencia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Agencia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Agencia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    p.marca = datMarca;
                    p.modelo = datModelo;
                    p.tipoVehiculo = datTipoVehiculo;
                    p.color = datColor;
                    p.transmision = datTransmision;
                    p.tipoCombustible = datTipoCombustible;
                    p.tipoCabina = datTipoCabina;
                    p.tipoCilindraje = datTipoCilindraje;
                    p.tipoTraccion = datTipoTraccion;
                    p.version = datVersion;
                    p.provincia = datProvincia;
                    p.ciudad = datCiudad;
                    p.agencia = datAgencia;
                    p.financiera = financiera;
                    p.aseguradora = aseguradora;
                    p.concesionario = concesionario;
                }
            }
            if (latam)
            {
                if (bandera)
                {
                    string Datos = ConsultarSQLServer.GuardarVehiculoLatam(p);
                    string Valor = Utilidades.Catalogo(texto: ((Datos.ToUpper()).TrimEnd()).TrimStart());
                    if (Valor == "OK")
                    {
                        string secuencial = Utilidades.Catalogo(texto: ((Datos.ToUpper()).TrimEnd()).TrimStart(), "D");
                        // respuesta.message = "Grabado con exito " + p.chasis.ToUpper() + ", OK";
                        //respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };
                        respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = secuencial, };
                    }
                    else
                    {
                        // respuesta.message = Valor.Replace("\"", "");
                        Valor = Valor.Replace("\"", "");
                        respuesta = new RespuestaDTO { message = Valor, code = "404", };
                    }
                }
            }
            else
            {
                if (bandera)
                {
                    string Valor = ConsultarSQLServer.GuardarVehiculo(p);
                    if (Valor == "OK")
                    {
                        respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };
                    }
                    else
                    {
                        Valor = Valor.Replace("\"", "");
                        //jsonData = SerializarMensaje(Valor);
                        respuesta = new RespuestaDTO { message = Valor, code = "404", };
                    }
                }
            }
            return respuesta;
        }


        [HttpPost]
        [Authorize]
        [Route("Desinstalar")]
        public ActionResult<RespuestaDTO> Desinstalar([FromBody] DesinstalarDTO p)
        {
            RespuestaDTO respuesta = null;
            string motivo = "001";
            string datProvincia = "";
            string datCiudad = "";
            Boolean bandera = true;
            Boolean latam = false;
            string rucConcesionario = "";
            string nombreConcesionario = "";
           // p.concesionario = p.concesionario.ToUpper();
            if (p.negocioid == "20")
            {
                p.ejecutiva = "EVAMBA";
                p.provincia = "TUNGURAHUA";
                p.ciudad = "AMBATO";
                p.codigoAgencia = "001";
                if (p.observacion == null || string.IsNullOrEmpty(p.observacion.ToString()))
                    p.observacion = "Ambacar";
                if (p.vendedor == null || string.IsNullOrEmpty(p.vendedor.ToString()))
                    p.vendedor = "Ambacar";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1890010705001;AMBACAR";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL" )
                    p.concesionario = "1890010705001;AMBACAR";
            }
            //Automekano
            if (p.negocioid == "25")
            {
                p.ejecutiva = "EVMEKN";
                //p.provincia = "TUNGURAHUA";
                //p.ciudad = "AMBATO";
                //p.localizacion = "AUTOMEKANO";
                p.codigoAgencia = "001";
               
                if (p.agencia == null || string.IsNullOrEmpty(p.agencia.ToString()))
                    p.agencia = "Automekano";
                if (p.observacion == null || string.IsNullOrEmpty(p.observacion.ToString()))
                    p.observacion = "Automekano";
                if (p.vendedor == null || string.IsNullOrEmpty(p.vendedor.ToString()))
                    p.vendedor = "Automekano";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1891715664001;AUTOMEKANO";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1891715664001;AUTOMEKANO";
            }
            if (p.observacion == null || string.IsNullOrEmpty(p.observacion.ToString()))
                p.observacion = "";
            if (p.vendedor == null || string.IsNullOrEmpty(p.vendedor.ToString()))
                p.vendedor = "";
            if (p.contacto == null || string.IsNullOrEmpty(p.contacto.ToString()))
                p.contacto = "";
            if (p.lugar == null || string.IsNullOrEmpty(p.lugar.ToString()))
                p.lugar = "";
            if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                p.concesionario = "9980000000006;SIN CONCESIONARIOS";
            if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                p.concesionario = "9980000000006;SIN CONCESIONARIOS";
            if (!latam)
            {
                //if (bandera)
                //{
                //    rucConcesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart());
                //    nombreConcesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart(), "D");
                //    // catalagos
                //    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.provincia.ToUpper(), proceso: 11, negocioId: p.negocioid) == 0)
                //    {
                //        //jsonData = SerializarMensaje("Error en dato en Provincia, por favor verificar");
                //        respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                //        bandera = false;
                //    }
                //}
                if (bandera)
                {
                    System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 11, ((p.provincia.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datProvincia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Provincia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Provincia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    // NO MOVERLO
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.ciudad.ToUpper()).TrimEnd()).TrimStart() + ";" + datProvincia, proceso: 4, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato en Ciudad, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Ciudad, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 4, ((p.ciudad.ToUpper()).TrimEnd()).TrimStart(), datProvincia);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datCiudad = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Ciudad, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Ciudad, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    p.provincia = datProvincia;
                    p.ciudad = datCiudad;
                    rucConcesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart());
                    p.concesionario = rucConcesionario;
                }
            } 
            else
            {
                rucConcesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart());
                nombreConcesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart(), "D");
                p.concesionario = rucConcesionario;
            }
            if (latam)
            {
                respuesta = new RespuestaDTO { message = "No se puede procesar con ese convenio", code = "404", };
                //if (bandera)
                //{

                //    string Valor = ConsultarSQLServer.DesinstalarVehiculoLatam(p, nombreConcesionario.ToUpper(), motivo);
                //    if (Valor == "OK")
                //    {
                //        // jsonData = SerializarMensaje("Grabado con exito " + chasis.ToUpper(), "OK");
                //        respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };

                //    }
                //    else
                //    {
                //        Valor = Valor.Replace("\"", "");
                //        // jsonData = SerializarMensaje(Valor);
                //        respuesta = new RespuestaDTO { message = Valor, code = "404", };
                //    }
                //}
            }
            else
            {
                if (bandera)
                {
                    string Valor = ConsultarSQLServer.DesinstalarVehiculo(p, nombreConcesionario.ToUpper(), motivo);
                    if (Valor == "OK")
                    {
                        //jsonData = SerializarMensaje("Grabado con exito " + chasis.ToUpper(), "OK");
                        respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };
                    }
                    else
                    {
                        Valor = Valor.Replace("\"", "");
                        //jsonData = SerializarMensaje(Valor);
                        respuesta = new RespuestaDTO { message = Valor, code = "404", };
                    }
                }
            }
            return respuesta;   
        }


        [HttpPost]
        [Authorize]
        [Route("RegistraVenta")]
        public ActionResult<RespuestaDTO> RegistraVenta([FromBody] RegistraVentaDTO p)
        {
            RespuestaDTO respuesta = null;
            string datAgencia = "";
            string datProvincia = "";
            string datTipoCliente = "";
            string datTipoIdentificacion = "";
            string datCiudad = "";
            Boolean bandera = true;
            Boolean latam = false;
            //AMBACAR
            if (p.negocioid == "20")
            {
                p.ejecutiva = "EVAMBA";
                p.tipoCliente = "NATURAL";
                p.subsidio = "N";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1890010705001;AMBACAR";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1890010705001;AMBACAR";
            }
            //MAREAUTO ECUADOR
            if (p.negocioid == "23")
            {
                latam = true;
                p.ejecutiva = "EVMARE";
                p.localizacion = "ECUADOR";
                // p.tipoCliente = "NATURAL";
                p.subsidio = "N";
                
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1791279743001;MAREAUTO";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1791279743001;MAREAUTO";
            }

            if (p.negocioid == "22" || p.negocioid == "21" )
            {
                latam = true;
                p.ejecutiva = "EVMARE";
                // p.tipoCliente = "NATURAL";
                p.subsidio = "N";
                if (p.tipoCliente == null || string.IsNullOrEmpty(p.tipoCliente.ToString()))
                    p.tipoCliente = "NATURAL";
                if (p.tipoCliente == "" || p.tipoCliente.ToUpper() == "NULL")
                {
                    p.tipoCliente = "NATURAL";
                }
                
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1791279743001;MAREAUTO";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1791279743001;MAREAUTO";
            }
            //MAREAUTO PERU
            if (p.negocioid == "21")
            {
                p.localizacion = "PERU";
                latam = true;
                //p.ejecutiva = "EVMARE";
                // p.tipoCliente = "NATURAL";
                //p.subsidio = "N";              
                if (p.financiera == null || string.IsNullOrEmpty(p.financiera.ToString()))
                    p.financiera = "";
                if (p.aseguradora == null || string.IsNullOrEmpty(p.aseguradora.ToString()))
                    p.aseguradora = "";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "";
            }
            //MAREAUTO COLOMBIA
            if (p.negocioid == "22")
            {
                p.localizacion = "COLOMBIA";
                latam = true;
                //p.ejecutiva = "EVMARE";
               // p.tipoCliente = "NATURAL";
                //p.subsidio = "N";              
                if (p.financiera == null || string.IsNullOrEmpty(p.financiera.ToString()))
                    p.financiera = "";
                if (p.aseguradora == null || string.IsNullOrEmpty(p.aseguradora.ToString()))
                    p.aseguradora = "";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "";
            }
            //CRESA
            if (p.negocioid == "24")
            {
                p.ejecutiva = "EVCRES";
                p.subsidio = "N";
              
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "0993385899001;CRESA";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "0993385899001;CRESA";

            }
            //ICESA
            if (p.negocioid == "17")
            {
                p.ejecutiva = "EVICES";
                p.subsidio = "N";
                p.tipoCliente = "NATURAL";
                p.provincia= "PICHINCHA";
                p.ciudad = "QUITO";
                p.agencia = "ICESA";

                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "0990043027001;ICESA";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "0990043027001;ICESA";

            }
            //AUTOMEKANO
            if (p.negocioid == "25" )
            {
                p.ejecutiva = "EVMEKN";
                p.subsidio = "N";
                p.tipoCliente = "NATURAL";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1891715664001;AUTOMEKANO";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1891715664001;AUTOMEKANO";
            }
            //CONECEL SMART
            if (p.negocioid == "26")
            {
                p.ejecutiva = "EVCONE";
                p.subsidio = "N";
                p.tipoCliente = "NATURAL";
                p.localizacion = "CONECEL SMART";
                p.financiera = "9980000000004;SIN BANCO / FINANCIERA";
                p.aseguradora = "9980000000005;SIN ASEGURADORA";
                p.concesionario = "9980000000006;SIN CONCESIONARIOS";
                p.agencia = "CONECEL SMART";

                if (p.tipoIdentificacion== "Cédula")
                {
                    p.tipoIdentificacion = "CEDULA";
                }
                if (p.provincia == null || string.IsNullOrEmpty(p.provincia.ToString()))
                    p.provincia = "GUAYAS";
                if (p.ciudad == null || string.IsNullOrEmpty(p.ciudad.ToString()))
                    p.ciudad = "GUAYAQUIL";
            }
            //MARESA
            if (p.negocioid == "28")
            {
                p.ejecutiva = "EVMARS";
                p.tipoCliente = "NATURAL";
                p.subsidio = "N";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1790279901001;MARESA";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1790279901001;MARESA";
            }
            //GALARMOVIL
            if (p.negocioid == "30")
            {
                p.ejecutiva = "EVGALA";
                p.tipoCliente = "NATURAL";
                p.subsidio = "N";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "0992535776001;GALARMOBIL";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "0992535776001;GALARMOBIL";
            }
            //if (p.negocioid == "23" || p.negocioid == "20" || p.negocioid == "25")
            if ((!latam) || p.negocioid == "23")
            {
                if (p.tipoCliente == null || string.IsNullOrEmpty(p.tipoCliente.ToString()))
                    p.tipoCliente = "NATURAL";
                if (p.tipoCliente == "" || p.tipoCliente.ToUpper() == "NULL")
                {
                    p.tipoCliente = "NATURAL";
                }
                if (p.tipoIdentificacion == null || string.IsNullOrEmpty(p.tipoIdentificacion.ToString()))
                    p.tipoIdentificacion = "CEDULA";
                if (p.tipoIdentificacion == "" || p.tipoIdentificacion.ToUpper() == "NULL")
                {
                    p.tipoIdentificacion = "CEDULA";
                }

                if (p.financiera == null || string.IsNullOrEmpty(p.financiera.ToString()))
                    p.financiera = "9980000000004;SIN BANCO / FINANCIERA";
                if (p.financiera == "" || (p.financiera.Length) < 10 || p.financiera.ToUpper() == "NULL")
                    p.financiera = "9980000000004;SIN BANCO / FINANCIERA";

                if (p.aseguradora == null || string.IsNullOrEmpty(p.aseguradora.ToString()))
                    p.aseguradora = "9980000000005;SIN ASEGURADORA";
                if (p.aseguradora == "" || (p.aseguradora.Length) < 10 || p.aseguradora.ToUpper() == "NULL")
                    p.aseguradora = "9980000000005;SIN ASEGURADORA";

                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "9980000000006;SIN CONCESIONARIOS";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "9980000000006;SIN CONCESIONARIOS";
            }                     
            if (p.telefono == null || string.IsNullOrEmpty(p.telefono.ToString()))
                p.telefono = p.celular;
            if (p.telefono == "" || p.telefono.ToUpper() == "NULL")
            {
                p.telefono = p.celular;
            }            
            if (p.plazoaseguradora == null || string.IsNullOrEmpty(p.plazoaseguradora.ToString()))
                p.plazoaseguradora = "0";
            if (p.plazoaseguradora == "" || p.plazoaseguradora.ToUpper() == "NULL")
            {
                p.plazoaseguradora = "0";
            }            
            if (p.plazofinanciera == null || string.IsNullOrEmpty(p.plazofinanciera.ToString()))
                p.plazofinanciera = "0";
            if (p.plazofinanciera == "" || p.plazofinanciera.ToUpper() == "NULL")
            {
                p.plazofinanciera = "0";
            }           
            if (p.valorproducto == null || string.IsNullOrEmpty(p.valorproducto.ToString()))
                p.valorproducto = "0";
            if (p.valorproducto == "" || p.valorproducto.ToUpper() == "NULL")
            {
                p.valorproducto = "0";
            }           
            if (p.factura == null || string.IsNullOrEmpty(p.factura.ToString()))
                p.factura = "0";
            if (p.factura == "" || p.factura.ToUpper() == "NULL")
            {
                p.factura = "0";
            }           
            if (p.fechafactura == null || string.IsNullOrEmpty(p.fechafactura.ToString()))
                p.fechafactura = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            if (p.fechafactura == "" || p.fechafactura.ToUpper() == "NULL")
            {
                p.fechafactura = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            }           
            if (p.ventacondispositivo == null || string.IsNullOrEmpty(p.ventacondispositivo.ToString()))
                p.ventacondispositivo = "N";
            if (p.ventacondispositivo == "" || p.ventacondispositivo.ToUpper() == "NULL")
            {
                p.ventacondispositivo = "N";
            }           
            if (p.plazo == null || string.IsNullOrEmpty(p.plazo.ToString()))
                p.plazo = "12";
            if (p.plazo == "" || p.plazo.ToUpper() == "NULL")
            {
                p.plazo = "12";
            }
            if (p.contacto == null || string.IsNullOrEmpty(p.contacto.ToString()))
                p.contacto = "";

            if (latam)
            {
                if (p.operacion == "" || p.operacion.ToUpper() == "NULL")
                {
                    // respuesta.message = "Se requiere el Producto, por favor verificar";
                    respuesta = new RespuestaDTO { message = "Se requiere la Operación, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (p.negocioid == "23")
                {
                    if (p.ciudad == "" || p.ciudad.ToUpper() == "NULL")
                    {
                        // respuesta.message = "Se requiere el Producto, por favor verificar";
                        respuesta = new RespuestaDTO { message = "Se requiere la Ciudad, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (p.provincia == "" || p.provincia.ToUpper() == "NULL")
                    {
                        // respuesta.message = "Se requiere el Producto, por favor verificar";
                        respuesta = new RespuestaDTO { message = "Se requiere la Provincia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                }
            }
            if ((!latam) || p.negocioid == "23")
            {
                if (bandera)
                {
                    p.concesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart());
                    p.financiera = Utilidades.Catalogo(texto: ((p.financiera.ToUpper()).TrimEnd()).TrimStart());
                    p.aseguradora = Utilidades.Catalogo(texto: ((p.aseguradora.ToUpper()).TrimEnd()).TrimStart());
                    // catalagos
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "S;SOLTERO", proceso: 7, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato de Tipo de Dato, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dato, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoCliente.ToUpper(), proceso: 12, negocioId: p.negocioid) == 0)
                    {
                        // jsonData = SerializarMensaje("Error en dato de Tipo Cliente, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo Cliente, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "D;DOMICILIO", proceso: 14, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato de Tipo de Dirección, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dirección, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "I;INFO-HUNTER", proceso: 14, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato de Tipo de Dirección, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dirección, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "E;E-MAIL", proceso: 14, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato de Tipo de Email, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Email, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: ((p.tipoIdentificacion.ToUpper()).TrimEnd()).TrimStart(), proceso: 15, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato de Tipo de Identificación, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Identificación, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "01;TELEFONO", proceso: 16, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato de Tipo de Telefono, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Telefono, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "03;CELULAR", proceso: 16, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato de Tipo de Telefono, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Telefono, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.provincia.ToUpper(), proceso: 11, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato en Provincia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                }
                if (bandera)
                {
                    System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 11, ((p.provincia.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datProvincia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        // jsonData = SerializarMensaje("Error al Consultar la Provincia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Provincia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 12, ((p.tipoCliente.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoCliente = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar el Tipo de Cliente, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Cliente, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 15, ((p.tipoIdentificacion.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoIdentificacion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        // jsonData = SerializarMensaje("Error al Consultar el Tipo de Identificación, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Identificación, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.ciudad.ToUpper()).TrimEnd()).TrimStart() + ";" + datProvincia, proceso: 4, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = "{\"results\": [{\"CODIGO\": \"404\",\"DESCRIPCION\": \"Error en dato en Ciudad, por favor verificar\"}]}";
                        respuesta = new RespuestaDTO { message = "Error en dato en Ciudad, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 4, ((p.ciudad.ToUpper()).TrimEnd()).TrimStart(), datProvincia);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datCiudad = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                        //datCiudadCambio = Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"], "D");
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Ciudad, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Ciudad, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.agencia.ToUpper()).TrimEnd()).TrimStart() + ";" + p.concesionario + ";" + datProvincia + ";" + datCiudad, proceso: 21, negocioId: p.negocioid) == 0)
                    {
                        //jsonData = SerializarMensaje("Error en dato en Agencia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error en dato en Agencia, por favor verificar", code = "404", };
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 21, ((p.agencia.ToUpper()).TrimEnd()).TrimStart(), p.concesionario + ";" + datProvincia + ";" + datCiudad);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datAgencia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //jsonData = SerializarMensaje("Error al Consultar la Agencia, por favor verificar");
                        respuesta = new RespuestaDTO { message = "Error al Consultar la Agencia, por favor verificar", code = "404", };
                        bandera = false;
                    }
                    p.provincia = datProvincia;
                    p.tipoIdentificacion = datTipoIdentificacion;
                    p.agencia = datAgencia;
                    // p.ciudad=datCiudad;
                    p.tipoCliente = datTipoCliente;
                }
            }
            if (latam)
            {
                if (bandera)
                {
                    string Valor = ConsultarSQLServer.GuardarVentaLatam(p, datCiudad);
                    if (Valor == "OK")
                    {
                        //jsonData = SerializarMensaje("Grabado con exito " + chasis.ToUpper(), "OK");
                        respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };
                    }
                    else
                    {
                        Valor = Valor.Replace("\"", "");
                        //jsonData = SerializarMensaje(Valor);
                        respuesta = new RespuestaDTO { message = Valor, code = "404", };
                    }
                }
            } 
            else
            {
                if (bandera)
                {
                    string Valor = ConsultarSQLServer.GuardarVenta(p, datCiudad);
                    if (Valor == "OK")
                    {
                        //jsonData = SerializarMensaje("Grabado con exito " + chasis.ToUpper(), "OK");
                        respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };
                    }
                    else
                    {
                        Valor = Valor.Replace("\"", "");
                        //jsonData = SerializarMensaje(Valor);
                        respuesta = new RespuestaDTO { message = Valor, code = "404", };
                    }
                }
            }
            return respuesta;
        }


        [HttpPost]
        [Authorize]
        [Route("ActivarUnidad")]
        public ActionResult<RespuestaDTO> ActivarUnidad([FromBody] ActivarUnidadDTO p)
        {
            RespuestaDTO respuesta = null;
            Boolean bandera = true;
            if (p.chasis == null || string.IsNullOrEmpty(p.chasis.ToString()))
            {
                //jsonData = SerializarMensaje("Se requiere Chasis, por favor verificar");
                bandera = false;
            }
            else if (p.negocioid == null || string.IsNullOrEmpty(p.negocioid.ToString()))
            {
                //jsonData = SerializarMensaje("Se requiere el NegocioID, por favor verificar");
                bandera = false;
            }
            if (bandera)
            {
                string Valor = ConsultarSQLServer.ActivarChasis(p);
                if (Valor == "OK")
                {
                    //jsonData = SerializarMensaje("Grabado con exito " + chasis.ToUpper(), "OK");
                    respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };
                }
                else
                {
                    Valor = Valor.Replace("\"", "");
                    //jsonData = SerializarMensaje(Valor);
                    respuesta = new RespuestaDTO { message = Valor, code = "404", };
                }
            }
           return respuesta;
        }


        [HttpPost]
        [Authorize]
        [Route("DesinstalarConvenio")]
        public ActionResult<RespuestaDTO> DesinstalarConvenio([FromBody] DesintalarConvenioDTO p)
        {
            RespuestaDTO respuesta = null;
            Boolean bandera = true;
            if (p.fechaturno == null || string.IsNullOrEmpty(p.fechaturno.ToString()))
                p.fechaturno = "01/01/1900";

            if (p.chasis == null || string.IsNullOrEmpty(p.chasis.ToString()))
            {
                respuesta = new RespuestaDTO { message = "Se requiere el Chasis, por favor verificar", code = "404", };
                bandera = false;
            }
            else if (p.negocioId == null || string.IsNullOrEmpty(p.negocioId.ToString()))
            {
                respuesta = new RespuestaDTO { message = "Se requiere el NegocioId, por favor verificar", code = "404", };
                bandera = false;
            }
            else if (p.loteId == null || string.IsNullOrEmpty(p.loteId.ToString()))
            {
                respuesta = new RespuestaDTO { message = "Se requiere el LoteId, por favor verificar", code = "404", };
                bandera = false;
            }
            if (bandera)
            {
                string Valor = ConsultarSQLServer.DesinstalarNuevoLatam(p);
                if (Valor == "OK")
                {
                    respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };
                }
                else
                {
                    Valor = Valor.Replace("\"", "");
                    respuesta = new RespuestaDTO { message = Valor, code = "404", };
                }
            }
            return respuesta;
        }


        [HttpPost]
        [Authorize]
        [Route("GeneracionVentaDirecta")]
        public ActionResult<RespuestaDTO> GeneracionVentaDirecta([FromBody] VentaDirectaDTO p)
        {
            RespuestaDTO respuesta = null;
            //Boolean latam = false;
            Boolean bandera = true;
            string fecha = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            p.fecha = fecha;
          
            //CONVENIO MARESA
            if (p.negocioId == "28")
            {
                p.agencia = "MARESA";
                p.ejecutiva = "EVMARS";
                p.tipoCliente = "NATURAL";
                p.subsidio = "N";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "1790279901001;MARESA";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "1790279901001;MARESA";     
            }

            //CONVENIO GALRMOVIL
            if (p.negocioId == "30")
            {
                p.agencia = "GALARMOBIL";
                p.ejecutiva = "EVGALA";
                p.tipoCliente = "NATURAL";
                p.subsidio = "N";
                if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                    p.concesionario = "0992535776001;GALARMOBIL";
                if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                    p.concesionario = "0992535776001;GALARMOBIL";
            }

            //verificacion datos del vehiculo
            if (p.financiera == null || string.IsNullOrEmpty(p.financiera.ToString()))
                p.financiera = "9980000000004;SIN BANCO / FINANCIERA";
            if (p.financiera == "" || (p.financiera.Length) < 10 || p.financiera.ToUpper() == "NULL")
                p.financiera = "9980000000004;SIN BANCO / FINANCIERA";

            if (p.aseguradora == null || string.IsNullOrEmpty(p.aseguradora.ToString()))
                p.aseguradora = "9980000000005;SIN ASEGURADORA";
            if (p.aseguradora == "" || (p.aseguradora.Length) < 10 || p.aseguradora.ToUpper() == "NULL")
                p.aseguradora = "9980000000005;SIN ASEGURADORA";

            if (p.concesionario == null || string.IsNullOrEmpty(p.concesionario.ToString()))
                p.concesionario = "9980000000006;SIN CONCESIONARIOS";
            if (p.concesionario == "" || (p.concesionario.Length) < 10 || p.concesionario.ToUpper() == "NULL")
                p.concesionario = "9980000000006;SIN CONCESIONARIOS";

            if (p.transmision == null || string.IsNullOrEmpty(p.transmision.ToString()))
                p.transmision = "NO DEFINIDO";
            if (p.transmision == "" || p.transmision.ToUpper() == "NULL")
                p.transmision = "NO DEFINIDO";

            if (p.placa == null || string.IsNullOrEmpty(p.placa.ToString()))
                p.placa = "S/P";
            if (p.placa == "" || p.placa.ToUpper() == "NULL")
                p.placa = "S/P";

            if (p.tipoCombustible == null || string.IsNullOrEmpty(p.tipoCombustible.ToString()))
                p.tipoCombustible = "NO DEFINIDO";
            if (p.tipoCombustible == "" || p.tipoCombustible.ToUpper() == "NULL")
                p.tipoCombustible = "NO DEFINIDO";

            if (p.tipoCilindraje == null || string.IsNullOrEmpty(p.tipoCilindraje.ToString()))
                p.tipoCilindraje = "NO DEFINIDO";
            if (p.tipoCilindraje == "" || p.tipoCilindraje.ToUpper() == "NULL")
            {
                p.tipoCilindraje = "NO DEFINIDO";
            }

            if (p.contacto == null || string.IsNullOrEmpty(p.contacto.ToString()))
                p.contacto = "";

            if (p.version == null || string.IsNullOrEmpty(p.version.ToString()))
                p.version = "NO DEFINIDO";
            if (p.version == "" || p.version.ToUpper() == "NULL")
            {
                p.version = "NO DEFINIDO";
            }

            if (p.tipoTraccion == null || string.IsNullOrEmpty(p.tipoTraccion.ToString()))
                p.tipoTraccion = "NO DEFINIDO";
            if (p.tipoTraccion == "" || p.tipoTraccion.ToUpper() == "NULL")
            {
                p.tipoTraccion = "NO DEFINIDO";
            }

            if (p.tipoCabina == null || string.IsNullOrEmpty(p.tipoCabina.ToString()))
                p.tipoCabina = "NO DEFINIDO";
            if (p.tipoCabina == "" || p.tipoCabina.ToUpper() == "NULL")
            {
                p.tipoCabina = "NO DEFINIDO";
            }

            if (p.numeroPuertas == null || string.IsNullOrEmpty(p.numeroPuertas.ToString()))
                p.numeroPuertas = "1";
            if (p.numeroPuertas == "" || p.numeroPuertas.ToUpper() == "NULL")
            {
                p.numeroPuertas = "1";
            }

            if (p.aireAcondicionado == null || string.IsNullOrEmpty(p.aireAcondicionado.ToString()))
                p.aireAcondicionado = "S";
            if (p.aireAcondicionado == "" || p.aireAcondicionado.ToUpper() == "NULL")
            {
                p.aireAcondicionado = "S";
            }

            if (p.aniofabrica == null || string.IsNullOrEmpty(p.aniofabrica.ToString()))
                p.aniofabrica = string.Format("{0:yyyy}", DateTime.Now);
            if (p.aniofabrica == "" || p.aniofabrica.ToUpper() == "NULL")
            {
                p.aniofabrica = string.Format("{0:yyyy}", DateTime.Now);
            }

            if (p.tipo == null || string.IsNullOrEmpty(p.tipo.ToString()))
                p.tipo = "AUTO";
            if (p.tipo == "" || p.tipo.ToUpper() == "NULL")
            {
                p.tipo = "AUTO";
            }

            if (p.agencia == "" || p.agencia.ToUpper() == "NULL")
            {
                // respuesta.message = "Se requiere el Producto, por favor verificar";
                respuesta = new RespuestaDTO { message = "Se requiere la agencia, por favor verificar", code = "404", };
                bandera = false;
            }
            // verificacion datos del cliente
            if (p.tipoCliente == null || string.IsNullOrEmpty(p.tipoCliente.ToString()))
                p.tipoCliente = "NATURAL";
            if (p.tipoCliente == "" || p.tipoCliente.ToUpper() == "NULL")
            {
                p.tipoCliente = "NATURAL";
            }
            if (p.tipoIdentificacion == null || string.IsNullOrEmpty(p.tipoIdentificacion.ToString()))
                p.tipoIdentificacion = "CEDULA";
            if (p.tipoIdentificacion == "" || p.tipoIdentificacion.ToUpper() == "NULL")
            {
                p.tipoIdentificacion = "CEDULA";
            }
            if (p.telefono == null || string.IsNullOrEmpty(p.telefono.ToString()))
                p.telefono = p.celular;
            if (p.telefono == "" || p.telefono.ToUpper() == "NULL")
            {
                p.telefono = p.celular;
            }
            if (p.plazoaseguradora == null || string.IsNullOrEmpty(p.plazoaseguradora.ToString()))
                p.plazoaseguradora = "0";
            if (p.plazoaseguradora == "" || p.plazoaseguradora.ToUpper() == "NULL")
            {
                p.plazoaseguradora = "0";
            }
            if (p.plazofinanciera == null || string.IsNullOrEmpty(p.plazofinanciera.ToString()))
                p.plazofinanciera = "0";
            if (p.plazofinanciera == "" || p.plazofinanciera.ToUpper() == "NULL")
            {
                p.plazofinanciera = "0";
            }
            if (p.valorproducto == null || string.IsNullOrEmpty(p.valorproducto.ToString()))
                p.valorproducto = "0";
            if (p.valorproducto == "" || p.valorproducto.ToUpper() == "NULL")
            {
                p.valorproducto = "0";
            }
            if (p.factura == null || string.IsNullOrEmpty(p.factura.ToString()))
                p.factura = "0";
            if (p.factura == "" || p.factura.ToUpper() == "NULL")
            {
                p.factura = "0";
            }
            if (p.fechafactura == null || string.IsNullOrEmpty(p.fechafactura.ToString()))
                p.fechafactura = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            if (p.fechafactura == "" || p.fechafactura.ToUpper() == "NULL")
            {
                p.fechafactura = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            }
            if (p.ventacondispositivo == null || string.IsNullOrEmpty(p.ventacondispositivo.ToString()))
                p.ventacondispositivo = "N";
            if (p.ventacondispositivo == "" || p.ventacondispositivo.ToUpper() == "NULL")
            {
                p.ventacondispositivo = "N";
            }
            if (p.plazodocumento == null || string.IsNullOrEmpty(p.plazodocumento.ToString()))
                p.plazodocumento = "12";
            if (p.plazodocumento == "" || p.plazodocumento.ToUpper() == "NULL")
            {
                p.plazodocumento = "12";
            }
            if (p.contacto == null || string.IsNullOrEmpty(p.contacto.ToString()))
                p.contacto = "";




            //crea los datos necesario para el vehiculo
            string datMarca = "";
            string datTipoCabina = "";
            string datTipoCilindraje = "";
            string datColor = "";
            string datProvincia = "";
            string datTipoCombustible = "";
            string datTipoTraccion = "";
            string datTransmision = "";
            string datVersion = "";
            string datCiudad = "";
            string datModelo = "";
            string datTipoVehiculo = "";
            string datAgencia = "";
            string concesionario = "";
            string financiera = "";
            string aseguradora = "";

            String datconcesionario = p.concesionario;
            if (bandera)
            {
                concesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart());
                financiera = Utilidades.Catalogo(texto: ((p.financiera.ToUpper()).TrimEnd()).TrimStart());
                aseguradora = Utilidades.Catalogo(texto: ((p.aseguradora.ToUpper()).TrimEnd()).TrimStart());
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoCabina.ToUpper(), proceso: 2, negocioId: p.negocioId) == 0)
                {
                    //jsonData = SerializarMensaje("Error en dato de Tipo Cabina, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo Cabina, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoCilindraje.ToUpper(), proceso: 3, negocioId: p.negocioId) == 0)
                {
                    // jsonData = SerializarMensaje("Error en dato en Tipo Cilindraje, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Tipo Cilindraje, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: datconcesionario, proceso: 6, negocioId: p.negocioId) == 0)
                {
                    //jsonData = SerializarMensaje("Error en dato en Concesionario, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Concesionario, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.marca.ToUpper(), proceso: 9, negocioId: p.negocioId) == 0)
                {
                    // jsonData = SerializarMensaje("Error en dato en Marca, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Marca, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.color.ToUpper(), proceso: 5, negocioId: p.negocioId) == 0)
                {
                    //jsonData = SerializarMensaje("Error en dato en Color, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Color, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.transmision.ToUpper(), proceso: 19, negocioId: p.negocioId) == 0)
                {
                    //jsonData = SerializarMensaje("Error en dato en Transmisión, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Transmisión, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoCombustible.ToUpper(), proceso: 13, negocioId: p.negocioId) == 0)
                {
                    //jsonData = SerializarMensaje("Error en dato en Tipo Combustible, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Tipo Combustible, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.version.ToUpper(), proceso: 20, negocioId: p.negocioId) == 0)
                {
                    // jsonData = SerializarMensaje("Error en dato en Version, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Version, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoTraccion.ToUpper(), proceso: 18, negocioId: p.negocioId) == 0)
                {
                    // jsonData = SerializarMensaje("Error en dato en Tipo Traccion, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Tipo Traccion, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.provincia.ToUpper(), proceso: 11, negocioId: p.negocioId) == 0)
                {
                    //jsonData = SerializarMensaje("Error en dato en Provincia, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                    bandera = false;
                }
            }

            if (bandera)
            {
                System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 2, ((p.tipoCabina.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datTipoCabina = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    // jsonData = SerializarMensaje("Error al Consultar el Tipo Cabina, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 3, ((p.tipoCilindraje.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datTipoCilindraje = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar el Tipo Cilindraje, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Cilindraje, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 5, ((p.color.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datColor = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar el Color, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar el Color, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 9, ((p.marca.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datMarca = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    // jsonData = SerializarMensaje("Error al Consultar la Marca, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar la Marca, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 11, ((p.provincia.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datProvincia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar la Provincia, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar la Provincia, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 13, ((p.tipoCombustible.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datTipoCombustible = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar el Tipo Combustible, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Combustible, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 18, ((p.tipoTraccion.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datTipoTraccion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar el Tipo Tracción, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Tracción, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 19, ((p.transmision.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datTransmision = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar la Transmision, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar la Transmision, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 20, ((p.version.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datVersion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar la Versión, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar la Versión, por favor verificar", code = "404", };
                    bandera = false;
                }
                // NO MOVERLO
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.ciudad.ToUpper()).TrimEnd()).TrimStart() + ";" + datProvincia, proceso: 4, negocioId: p.negocioId) == 0)
                {
                    //jsonData = "{\"results\": [{\"CODIGO\": \"404\",\"DESCRIPCION\": \"Error en dato en Ciudad, por favor verificar\"}]}";
                    respuesta = new RespuestaDTO { message = "Error en dato en Ciudad, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 4, ((p.ciudad.ToUpper()).TrimEnd()).TrimStart(), datProvincia);
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datCiudad = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar la Ciudad, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar la Ciudad, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.modelo.ToUpper()).TrimEnd()).TrimStart() + ";" + datMarca, proceso: 10, negocioId: p.negocioId) == 0)
                {
                    //jsonData = "{\"results\": [{\"CODIGO\": \"404\",\"DESCRIPCION\": \"Error en dato en Modelo, por favor verificar\"}]}";
                    respuesta = new RespuestaDTO { message = "Error en dato en Modelo, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 10, ((p.modelo.ToUpper()).TrimEnd()).TrimStart(), datMarca);
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datModelo = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar el Modelo, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar el Modelo, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.tipo.ToUpper()).TrimEnd()).TrimStart() + ";" + datMarca + ";" + datModelo, proceso: 17, negocioId: p.negocioId) == 0)
                {
                    //jsonData = "{\"results\": [{\"CODIGO\": \"404\",\"DESCRIPCION\": \"Error en dato el Tipo Vehiculo, por favor verificar\"}]}";
                    respuesta = new RespuestaDTO { message = "Error en dato el Tipo Vehiculo, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 17, ((p.tipo.ToUpper()).TrimEnd()).TrimStart(), datMarca + ";" + datModelo);
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datTipoVehiculo = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar el Tipo de Vehiculo, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Vehiculo, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.agencia.ToUpper()).TrimEnd()).TrimStart() + ";" + concesionario + ";" + datProvincia + ";" + datCiudad, proceso: 21, negocioId: p.negocioId) == 0)
                {
                    //jsonData = SerializarMensaje("Error en dato el Agencia, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error en dato el Agencia, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 21, ((p.agencia.ToUpper()).TrimEnd()).TrimStart(), concesionario + ";" + datProvincia + ";" + datCiudad);
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datAgencia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    //jsonData = SerializarMensaje("Error al Consultar la Agencia, por favor verificar");
                    respuesta = new RespuestaDTO { message = "Error al Consultar la Agencia, por favor verificar", code = "404", };
                    bandera = false;
                }

                p.marca = datMarca;
                p.modelo = datModelo;
                p.tipo = datTipoVehiculo;
                p.color = datColor;
                p.transmision = datTransmision;
                p.tipoCombustible = datTipoCombustible;
                p.tipoCabina = datTipoCabina;
                p.tipoCilindraje = datTipoCilindraje;
                p.tipoTraccion = datTipoTraccion;
                p.version = datVersion;
                p.provincia = datProvincia;
                p.ciudad = datCiudad;
                p.agencia = datAgencia;
                p.financiera = financiera;
                p.aseguradora = aseguradora;
                p.concesionario = concesionario;
            }

            //crea los datos necesario para el cliente
            //string datAgencia = "";
            //string datProvincia = "";
            string datTipoCliente = "";
            string datTipoIdentificacion = "";
            //string datCiudad = "";

            if (bandera)
            {
                p.concesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart());
                p.financiera = Utilidades.Catalogo(texto: ((p.financiera.ToUpper()).TrimEnd()).TrimStart());
                p.aseguradora = Utilidades.Catalogo(texto: ((p.aseguradora.ToUpper()).TrimEnd()).TrimStart());
                // catalagos
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "S;SOLTERO", proceso: 7, negocioId: p.negocioId) == 0)
                {
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dato, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.tipoCliente.ToUpper(), proceso: 12, negocioId: p.negocioId) == 0)
                {
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo Cliente, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "D;DOMICILIO", proceso: 14, negocioId: p.negocioId) == 0)
                {
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dirección, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "I;INFO-HUNTER", proceso: 14, negocioId: p.negocioId) == 0)
                {
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dirección, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "E;E-MAIL", proceso: 14, negocioId: p.negocioId) == 0)
                {
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Email, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: ((p.tipoIdentificacion.ToUpper()).TrimEnd()).TrimStart(), proceso: 15, negocioId: p.negocioId) == 0)
                {
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Identificación, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "01;TELEFONO", proceso: 16, negocioId: p.negocioId) == 0)
                {
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Telefono, por favor verificar", code = "404", };
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "03;CELULAR", proceso: 16, negocioId: p.negocioId) == 0)
                {
                    respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Telefono, por favor verificar", code = "404", };
                    bandera = false;
                }
                //if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.provincia.ToUpper(), proceso: 11, negocioId: p.negocioid) == 0)
                //{
                //    respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                //    bandera = false;
                //}
            }
            if (bandera)
            {
                System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                //dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 11, ((p.provincia.ToUpper()).TrimEnd()).TrimStart(), "");
                //if (dtCnstGeneral.Tables.Count > 0)
                //{
                //    datProvincia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                //}
                //else
                //{
                //    respuesta = new RespuestaDTO { message = "Error al Consultar la Provincia, por favor verificar", code = "404", };
                //    bandera = false;
                //}
                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 12, ((p.tipoCliente.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datTipoCliente = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Cliente, por favor verificar", code = "404", };
                    bandera = false;
                }

                dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioId, 15, ((p.tipoIdentificacion.ToUpper()).TrimEnd()).TrimStart(), "");
                if (dtCnstGeneral.Tables.Count > 0)
                {
                    datTipoIdentificacion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                }
                else
                {
                    respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Identificación, por favor verificar", code = "404", };
                    bandera = false;
                }

                //if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.ciudad.ToUpper()).TrimEnd()).TrimStart() + ";" + datProvincia, proceso: 4, negocioId: p.negocioid) == 0)
                //{
                //    respuesta = new RespuestaDTO { message = "Error en dato en Ciudad, por favor verificar", code = "404", };
                //    bandera = false;
                //}
                //dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 4, ((p.ciudad.ToUpper()).TrimEnd()).TrimStart(), datProvincia);
                //if (dtCnstGeneral.Tables.Count > 0)
                //{
                //    datCiudad = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                //}
                //else
                //{
                //    respuesta = new RespuestaDTO { message = "Error al Consultar la Ciudad, por favor verificar", code = "404", };
                //    bandera = false;
                //}

                //if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.agencia.ToUpper()).TrimEnd()).TrimStart() + ";" + p.concesionario + ";" + datProvincia + ";" + datCiudad, proceso: 21, negocioId: p.negocioid) == 0)
                //{
                //    respuesta = new RespuestaDTO { message = "Error en dato en Agencia, por favor verificar", code = "404", };
                //    bandera = false;
                //}
                //dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.negocioid, 21, ((p.agencia.ToUpper()).TrimEnd()).TrimStart(), p.concesionario + ";" + datProvincia + ";" + datCiudad);
                //if (dtCnstGeneral.Tables.Count > 0)
                //{
                //    datAgencia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                //}
                //else
                //{
                //    respuesta = new RespuestaDTO { message = "Error al Consultar la Agencia, por favor verificar", code = "404", };
                //    bandera = false;
                //}
                //p.provincia = datProvincia;
                p.tipoIdentificacion = datTipoIdentificacion;
               // p.agencia = datAgencia;
                p.tipoCliente = datTipoCliente;
            }



            //proceso de guardar los datos de vehiculo y cliente
            if (bandera)
            {
                string Valor = ConsultarSQLServer.GuardarVentaDirecta(p);
                if (Valor == "OK")
                {
                    respuesta = new RespuestaDTO { message = "Grabado con exito " + p.chasis.ToUpper() + ", OK", code = "200", };
                }
                else
                {
                    Valor = Valor.Replace("\"", "");
                    respuesta = new RespuestaDTO { message = Valor, code = "404", };
                }
            }
           
            return respuesta;
        }


        [HttpPost]
        [Authorize]
        [Route("LecturaDatos")]
        public ActionResult<RespuestaDTO>  LecturaDatos(LecturaDatosDTO p)
        {
            RespuestaDTO respuesta = null;
            string mensaje = "";
            string[] asunto = p.name.ToUpper().Split('*');
            switch (asunto[0])
            {
                case "INS": //INSTALACION
                case "DES": //DESINTALAICON
                case "REI": //REINSTALACION
                case "CPT": //CAMBIO PROPIETARIO
                    Console.WriteLine("Opción tOYOTA");
                    p.titulo = "TOYOTA";
                    if (asunto[0] == "INS")
                    {
                        mensaje = Procesos.VehiculoTDE(p);
                    }
                    else if (asunto[0] == "DES")
                    {
                        mensaje = Procesos.DesinstalacionTDE(p);
                    }
                    else if (asunto[0] == "CPT")
                    {
                        mensaje = Procesos.CambioPropietarioTDE(p);
                    }
                    break;
                //case "CLI":
                //    Console.WriteLine("Opción  cLIENTE cORPORATIVO");
                //    break;
                //case "MVC": //CAMBIO PROPIETARIO
                //case "MVD": //DESINTALAICON
                //case "MVI": //INSTALACION
                //    Console.WriteLine("Opción  MAVESA");
                //    break;
                //case "MRC": //CAMBIO PROPIETARIO
                //case "MRD": //DESINTALAICON
                case "MRI": //INSTALACION
                    Console.WriteLine("Opción  MARESA");
                    p.titulo = "MARESA";
                    mensaje = Procesos.VentaDirecta(p);
                    break;
                case "GLI": //INSTALACION
                    Console.WriteLine("Opción  GALARMOVIL");
                    p.titulo = "GALARMOVIL";
                    mensaje = Procesos.VentaDirecta(p);
                    break;
                case "SUZU": //INSTALACION
                case "SZD": //DESINTALAICON
                case "SZC": //CAMBIO PROPIETARIO
                    Console.WriteLine("Opción  SUZUKI");
                    p.titulo = "SUZUKI";
                    if (asunto[0] == "SUZU")
                    {
                        mensaje = Procesos.Instalaciones(p);
                    }
                    else if (asunto[0] == "SZD")
                    {
                        mensaje = Procesos.Desinstalaciones(p);
                    }
                    else if (asunto[0] == "SZC")
                    {
                        mensaje = Procesos.CambioPropietario(p);
                    }
                    break;
                case "AMBI": //INSTALACION
                case "AMBD": //DESINTALAICON
                case "AMBC": //CAMBIO PROPIETARIO
                    Console.WriteLine("Opción  AMBACAR");
                    p.titulo = "AMBACAR";
                    if (asunto[0]=="AMBI")
                    {
                        mensaje = Procesos.Instalaciones(p);
                    }
                    else if (asunto[0] == "AMBD")
                    {
                        mensaje = Procesos.Desinstalaciones(p);
                    }
                    else if (asunto[0] == "AMBC")
                    {
                        mensaje = Procesos.CambioPropietario(p);
                    }                  
                    break;
                case "AUTI": //INSTALACION
                case "AUTD": //DESINTALAICON
                case "AUTC": //CAMBIO PROPIETARIO
                    Console.WriteLine("Opción  AUTOMEKANO");
                    p.titulo = "AUTOMEKANO";
                    if (asunto[0] == "AUTI")
                    {
                        mensaje = Procesos.Instalaciones(p);
                    }
                    else if (asunto[0] == "AUTD")
                    {
                        mensaje = Procesos.Desinstalaciones(p);
                    }
                    else if (asunto[0] == "AUTC")
                    {
                        mensaje = Procesos.CambioPropietario(p);
                    }
                    break;
                case "INDU": //INSTALACION
                case "INDD": //DESINTALAICON
                case "INDC": //CAMBIO PROPIETARIO
                    Console.WriteLine("Opción  INDUATO");
                    p.titulo = "INDUATO";
                    if (asunto[0] == "INDU")
                    {
                        mensaje = Procesos.Instalaciones(p);
                    }
                    else if (asunto[0] == "INDD")
                    {
                        mensaje = Procesos.Desinstalaciones(p);
                    }
                    else if (asunto[0] == "INDC")
                    {
                        mensaje = Procesos.CambioPropietario(p);
                    }
                    break;
                //case "CSCG": //INSTALACION
                //    Console.WriteLine("Opción  CSCG");
                //    break;
                //case "ICES": //INSTALACION
                //    Console.WriteLine("Opción  ICESA");
                //    break;
                //case "CRESA": //INSTALACION
                //    Console.WriteLine("Opción  CRESA");
                //    break;
                //case "MARINS": //INSTALACION
                //case "MARMIG": //MIGRACION VEHICULO
                //    Console.WriteLine("Opción  MAREAUTO");
                //    break;
                //case "PRORVEH": //INSTALACION
                //    Console.WriteLine("Opción  PRORVEH");
                //    break;
                //case "CARSEG": //INSTALACION
                //    Console.WriteLine("Opción  CARSEG");
                //    break;
                default:
                    Console.WriteLine("Ninguna opción válida");
                    break;
            }
            if (mensaje == "OK")
            {
                respuesta = new RespuestaDTO { message = "Grabado con exito ", code = "200", };
                //respuesta= "Grabado con exito ";
            }
            else
            {
                mensaje = mensaje.Replace("\"", "");
                respuesta = new RespuestaDTO { message = mensaje, code = "404", };
            }

            return respuesta;
        }


    }

}
