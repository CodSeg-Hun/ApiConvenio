using ApiConvenio.DTO;
using ApiConvenio.Modelo;
using ApiConvenio.Repositorio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using Microsoft.OpenApi.Models;
using Microsoft.VisualBasic;
using System;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace ApiConvenio.Clases
{
    public class Procesos
    {
        public static string Instalaciones(LecturaDatosDTO p)
        {
            try
            {
                string respuesta = "";
                vehiculo(p);
                string Valor = ConsultarSQLServer.GuardarVehiculoMail(p);
                respuesta = Valor;
                EnviaEmailInstalacionGeneral(p);
                return respuesta;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    
    
        public static string Desinstalaciones(LecturaDatosDTO p)
        {

            Boolean bandera = true;
            string respuesta = "";
            string fecha = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            for (int i = 0; i < p.value.Count; i++)
            {
                string mensaje_error = "";
                string datProvincia = "";
                string datCiudad = "";

                if (p.value[i].observacion == null || string.IsNullOrEmpty(p.value[i].observacion.ToString()))
                    p.value[i].observacion = "";
                if (p.value[i].vendedor == null || string.IsNullOrEmpty(p.value[i].vendedor.ToString()))
                    p.value[i].vendedor = "";
                if (p.value[i].contacto == null || string.IsNullOrEmpty(p.value[i].contacto.ToString()))
                    p.value[i].contacto = "";
                if (p.value[i].lugar == null || string.IsNullOrEmpty(p.value[i].lugar.ToString()))
                    p.value[i].lugar = "";
                if (p.value[i].concesionaria == null || string.IsNullOrEmpty(p.value[i].concesionaria.ToString()))
                    p.value[i].concesionaria = "9980000000006;SIN CONCESIONARIOS";
                if (p.value[i].concesionaria == "" || (p.value[i].concesionaria.Length) < 10 || p.value[i].concesionaria.ToUpper() == "NULL")
                    p.value[i].concesionaria = "9980000000006;SIN CONCESIONARIOS";

                if (p.value[i].codprovincia == "" ||  p.value[i].codprovincia.ToUpper() == "NULL")
                {
                    System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 11, ((p.value[i].provincia.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datProvincia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar la Provincia, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Provincia, por favor verificar";
                        bandera = false;
                    }
                   
                    p.value[i].codprovincia = datProvincia;
                }

                if (p.value[i].chasis == null || string.IsNullOrEmpty(p.value[i].chasis.ToString()) || p.value[i].chasis.ToUpper() == "NULL")
                {
                    mensaje_error = "El Chasis se encuentra vacío";
                    bandera = false;
                }

                if (p.value[i].codciudad == "" || p.value[i].codciudad.ToUpper() == "NULL")
                {
                    System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                    // NO MOVERLO
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.value[i].ciudad.ToUpper()).TrimEnd()).TrimStart() + ";" + datProvincia, proceso: 4, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato en Ciudad, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato en Ciudad, por favor verificar";
                        bandera = false;
                    }
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 4, ((p.value[i].ciudad.ToUpper()).TrimEnd()).TrimStart(), datProvincia);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datCiudad = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar la Ciudad, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Ciudad, por favor verificar";
                        bandera = false;
                    }
                    p.value[i].codciudad = datCiudad;
                }
                
                if (p.value[i].ruc_concesionaria == "" || p.value[i].ruc_concesionaria.ToUpper() == "STRING" || p.value[i].ruc_concesionaria == null || string.IsNullOrEmpty(p.value[i].ruc_concesionaria.ToString()))
                {
                    //rucConcesionario = Utilidades.Catalogo(texto: ((p.concesionario.ToUpper()).TrimEnd()).TrimStart());
                    p.value[i].ruc_concesionaria = Utilidades.Catalogo(texto: ((p.value[i].concesionaria.ToUpper()).TrimEnd()).TrimStart());
                    p.value[i].concesionaria = Utilidades.Catalogo(texto: ((p.value[i].concesionaria.ToUpper()).TrimEnd()).TrimStart(), valorDevolver: "D");
                }
                if (bandera)
                {
                    p.value[i].guardar = "S";
                }
                else
                {
                    p.value[i].guardar = "N";
                }

                p.value[i].mensaje_error = mensaje_error;
                p.value[i].fecha = fecha;
                p.value[i].valido = "No Procesado";

            }

            string Valor = ConsultarSQLServer.GuardarDesinstalarMail(p);
            respuesta = Valor;
            EnviaEmailDesinstalacionGeneral(p);
            return respuesta;

        }


        public static string CambioPropietario(LecturaDatosDTO p)
        {  
            try
            {
                string respuesta = "";
                cliente(p);
                string Valor = ConsultarSQLServer.GuardarVentaMail(p);
                respuesta = Valor;
                EnviaEmailCambioPropietarioGeneral(p);
                return respuesta;
                //return "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static string cliente(LecturaDatosDTO p)
        {
            Boolean bandera = true;
            string fecha = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            for (int i = 0; i < p.value.Count; i++)
            {
                string mensaje_error = "";
                string datAgencia = "";
                string datProvincia = "";
                string datTipoCliente = "";
                string datTipoIdentificacion = "";
                string datCiudad = "";



                if (p.value[i].tipo_cliente == null || string.IsNullOrEmpty(p.value[i].tipo_cliente.ToString()))
                    p.value[i].tipo_cliente = "NATURAL";

                if (p.value[i].tipo_cliente == "" || p.value[i].tipo_cliente.ToUpper() == "NULL")
                {
                    p.value[i].tipo_cliente = "NATURAL";
                }
                if (p.value[i].tipo_identificacion == null || string.IsNullOrEmpty(p.value[i].tipo_identificacion.ToString()))
                    p.value[i].tipo_identificacion = "CEDULA";
                if (p.value[i].tipo_identificacion == "" || p.value[i].tipo_identificacion.ToUpper() == "NULL")
                {
                    p.value[i].tipo_identificacion = "CEDULA";
                }

                if ((p.value[i].ruc_aseguradora.Length) < 8)
                {
                    if (p.value[i].aseguradora == null || string.IsNullOrEmpty(p.value[i].aseguradora.ToString()))
                        p.value[i].aseguradora = "9980000000005;SIN ASEGURADORA";
                    if (p.value[i].aseguradora == "" || (p.value[i].aseguradora.Length) < 10 || p.value[i].aseguradora.ToUpper() == "NULL")
                        p.value[i].aseguradora = "9980000000005;SIN ASEGURADORA";
                }

                if ((p.value[i].ruc_financiera.Length) < 8)
                {
                    if (p.value[i].financiera == null || string.IsNullOrEmpty(p.value[i].financiera.ToString()))
                        p.value[i].financiera = "9980000000004;SIN BANCO / FINANCIERA";
                    if (p.value[i].financiera == "" || (p.value[i].financiera.Length) < 10 || p.value[i].financiera.ToUpper() == "NULL")
                        p.value[i].financiera = "9980000000004;SIN BANCO / FINANCIERA";
                }

                if ((p.value[i].ruc_concesionaria.Length) < 8)
                {

                    if (p.value[i].concesionaria == null || string.IsNullOrEmpty(p.value[i].concesionaria.ToString()))
                        p.value[i].concesionaria = "9980000000006;SIN CONCESIONARIOS";
                    if (p.value[i].concesionaria == "" || (p.value[i].concesionaria.Length) < 10 || p.value[i].concesionaria.ToUpper() == "NULL")
                        p.value[i].concesionaria = "9980000000006;SIN CONCESIONARIOS";
                }

                if (p.value[i].telefono_cliente == null || string.IsNullOrEmpty(p.value[i].telefono_cliente.ToString()))
                    p.value[i].telefono_cliente = p.value[i].celular_cliente;
                if (p.value[i].telefono_cliente == "" || p.value[i].telefono_cliente.ToUpper() == "NULL")
                {
                    p.value[i].telefono_cliente = p.value[i].celular_cliente;
                }
                if (p.value[i].plazo_aseguradora == null || string.IsNullOrEmpty(p.value[i].plazo_aseguradora.ToString()))
                    p.value[i].plazo_aseguradora = "0";
                if (p.value[i].plazo_aseguradora == "" || p.value[i].plazo_aseguradora.ToUpper() == "NULL")
                {
                    p.value[i].plazo_aseguradora = "0";
                }
                if (p.value[i].plazo_financiera == null || string.IsNullOrEmpty(p.value[i].plazo_financiera.ToString()))
                    p.value[i].plazo_financiera = "0";
                if (p.value[i].plazo_financiera == "" || p.value[i].plazo_financiera.ToUpper() == "NULL")
                {
                    p.value[i].plazo_financiera = "0";
                }
                if (p.value[i].valorproducto == null || string.IsNullOrEmpty(p.value[i].valorproducto.ToString()))
                    p.value[i].valorproducto = "0";
                if (p.value[i].valorproducto == "" || p.value[i].valorproducto.ToUpper() == "NULL")
                {
                    p.value[i].valorproducto = "0";
                }
                if (p.value[i].factura == null || string.IsNullOrEmpty(p.value[i].factura.ToString()))
                    p.value[i].factura = "0";
                if (p.value[i].factura == "" || p.value[i].factura.ToUpper() == "NULL")
                {
                    p.value[i].factura = "0";
                }
                if (p.value[i].fecha_factura == null || string.IsNullOrEmpty(p.value[i].fecha_factura.ToString()))
                    p.value[i].fecha_factura = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                if (p.value[i].fecha_factura == "" || p.value[i].fecha_factura.ToUpper() == "NULL")
                {
                    p.value[i].fecha_factura = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                }
                if (p.value[i].ventacondispositivo == null || string.IsNullOrEmpty(p.value[i].ventacondispositivo.ToString()))
                    p.value[i].ventacondispositivo = "N";
                if (p.value[i].ventacondispositivo == "" || p.value[i].ventacondispositivo.ToUpper() == "NULL")
                {
                    p.value[i].ventacondispositivo = "N";
                }
                if (p.value[i].plazo == null || string.IsNullOrEmpty(p.value[i].plazo.ToString()))
                    p.value[i].plazo = "12";
                if (p.value[i].plazo == "" || p.value[i].plazo.ToUpper() == "NULL")
                {
                    p.value[i].plazo = "12";
                }
                if (p.value[i].contacto == null || string.IsNullOrEmpty(p.value[i].contacto.ToString()))
                    p.value[i].contacto = "";

                if (p.value[i].numero_identificacion == null || string.IsNullOrEmpty(p.value[i].numero_identificacion.ToString()) || p.value[i].numero_identificacion.ToUpper() == "NULL")
                {
                    mensaje_error = "El número de identificación se encuentra vacío";
                    bandera = false;
                }
                if (!ValidaTexto(p.value[i].numero_identificacion))
                {
                    mensaje_error = "El número de identificación contiene caracteres no permitidos";
                    bandera = false;
                }
                if (p.value[i].chasis == null || string.IsNullOrEmpty(p.value[i].chasis.ToString()) || p.value[i].chasis.ToUpper() == "NULL")
                {
                    mensaje_error = "El Chasis se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].direccion_cliente == null || string.IsNullOrEmpty(p.value[i].direccion_cliente.ToString()) || p.value[i].direccion_cliente.ToUpper() == "NULL")
                {
                    mensaje_error = "La dirección del Cliente se encuentra Vacia";
                    bandera = false;
                }
                if (p.value[i].celular_cliente == null || string.IsNullOrEmpty(p.value[i].celular_cliente.ToString()) || p.value[i].celular_cliente.ToUpper() == "NULL")
                {
                    mensaje_error = "El Campo Número de Celular se encuentra Vacio";
                    bandera = false;
                }

                if (string.IsNullOrEmpty(p.value[i].direccion_email) || !IsMail(p.value[i].direccion_email))
                {
                    mensaje_error = "El Email no es válido";
                    bandera = false;
                }
                if (p.value[i].celular_cliente != "0")
                {
                    if (!(p.value[i].celular_cliente.Substring(0, 1) != "0" && p.value[i].celular_cliente.Length == 7))
                    {
                        if (!(p.value[i].celular_cliente.Substring(0, 1) == "0" && p.value[i].celular_cliente.Length == 9))
                        {
                            if (!(p.value[i].celular_cliente.Substring(0, 2) == "09" && p.value[i].celular_cliente.Length == 10))
                            {
                                mensaje_error = "Celular, cantidad de dígito incorrecto";
                                bandera = false;
                            }
                        }
                    }
                }

                if (bandera)
                {
                    //p.value[i].ruc_concesionaria = Utilidades.Catalogo(texto: ((p.value[i].concesionaria.ToUpper()).TrimEnd()).TrimStart());
                    //p.value[i].ruc_financiera = Utilidades.Catalogo(texto: ((p.value[i].financiera.ToUpper()).TrimEnd()).TrimStart());
                    //p.value[i].ruc_aseguradora = Utilidades.Catalogo(texto: ((p.value[i].aseguradora.ToUpper()).TrimEnd()).TrimStart());

                    if ((p.value[i].ruc_concesionaria.Length) < 8)
                        p.value[i].ruc_concesionaria = Utilidades.Catalogo(texto: ((p.value[i].concesionaria.ToUpper()).TrimEnd()).TrimStart());

                    if ((p.value[i].ruc_financiera.Length) < 8)
                        p.value[i].ruc_financiera = Utilidades.Catalogo(texto: ((p.value[i].financiera.ToUpper()).TrimEnd()).TrimStart());

                    if ((p.value[i].ruc_aseguradora.Length) < 8)
                        p.value[i].ruc_aseguradora = Utilidades.Catalogo(texto: ((p.value[i].aseguradora.ToUpper()).TrimEnd()).TrimStart());

                    // catalagos
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "S;SOLTERO", proceso: 7, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dato, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato de Tipo de Dato, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].tipo_cliente.ToUpper(), proceso: 12, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato de Tipo Cliente, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato de Tipo Cliente, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "D;DOMICILIO", proceso: 14, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dirección, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato de Tipo de Dirección, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "I;INFO-HUNTER", proceso: 14, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Dirección, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato de Tipo de Dirección, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "E;E-MAIL", proceso: 14, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Email, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato de Tipo de Email, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: ((p.value[i].tipo_identificacion.ToUpper()).TrimEnd()).TrimStart(), proceso: 15, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Identificación, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato de Tipo de Identificación, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "01;TELEFONO", proceso: 16, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Telefono, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato de Tipo de Telefono, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "03;CELULAR", proceso: 16, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato de Tipo de Telefono, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato de Tipo de Telefono, por favor verificar";
                        bandera = false;
                    }
                    //if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].provincia.ToUpper(), proceso: 11, negocioId: p.value[i].negocio) == 0)
                    //{
                    //    //respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                    //    mensaje_error = "Error en dato en Provincia, por favor verificar";
                    //    bandera = false;
                    //}
                }

                if (bandera)
                {
                    System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();

                    //string ciudad, string identificacion, string ruc_concesionaria, string ejecutiva, 
                    //string ruc_aseguradora, string chasis, string negocio
                    dtCnstGeneral = ConsultarSQLServer.ConsultaCiudadProvincia(p.value[i].ciudad, p.value[i].numero_identificacion, p.value[i].ruc_concesionaria, p.value[i].ejecutiva, p.value[i].ruc_aseguradora, p.value[i].chasis, p.value[i].negocio);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        //p.value[i].codciudad = (string)dtCnstGeneral.Tables[0].Rows[0]["CIUDAD_ID"];
                        p.value[i].codtipo_identificacion = (string)dtCnstGeneral.Tables[0].Rows[0]["TIPO_IDENTIFICACION"];
                        datProvincia = (string)dtCnstGeneral.Tables[0].Rows[0]["PROVINCIA_ID"];
                        datAgencia = (string)dtCnstGeneral.Tables[0].Rows[0]["CODIGO_SUCURSAL"];
                    }
                    //dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 11, ((p.value[i].provincia.ToUpper()).TrimEnd()).TrimStart(), "");
                    //if (dtCnstGeneral.Tables.Count > 0)
                    //{
                    //    datProvincia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    //}
                    //else
                    //{
                    //   //respuesta = new RespuestaDTO { message = "Error al Consultar la Provincia, por favor verificar", code = "404", };
                    //    mensaje_error = "Error al Consultar la Provincia, por favor verificar";
                    //    bandera = false;
                    //}
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 12, ((p.value[i].tipo_cliente.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoCliente = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Cliente, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar el Tipo de Cliente, por favor verificar";
                        bandera = false;
                    }
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 15, ((p.value[i].tipo_identificacion.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoIdentificacion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Identificación, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar el Tipo de Identificación, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.value[i].ciudad.ToUpper()).TrimEnd()).TrimStart() + ";" + datProvincia, proceso: 4, negocioId: p.value[i].negocio) == 0)
                    {
                        // respuesta = new RespuestaDTO { message = "Error en dato en Ciudad, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato en Ciudad, por favor verificar";
                        bandera = false;
                    }
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 4, ((p.value[i].ciudad.ToUpper()).TrimEnd()).TrimStart(), datProvincia);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datCiudad = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                        //datCiudadCambio = Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"], "D");
                    }
                    else
                    {
                        // respuesta = new RespuestaDTO { message = "Error al Consultar la Ciudad, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Ciudad, por favor verificar";
                        bandera = false;
                    }
                    //if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.value[i].agencia.ToUpper()).TrimEnd()).TrimStart() + ";" + p.value[i].ruc_concesionaria + ";" + datProvincia + ";" + datCiudad, proceso: 21, negocioId: p.value[i].negocio) == 0)
                    //{
                    //   // respuesta = new RespuestaDTO { message = "Error en dato en Agencia, por favor verificar", code = "404", };
                    //    mensaje_error = "Error en dato en Agencia, por favor verificar";
                    //    bandera = false;
                    //}

                    //dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 21, ((p.value[i].agencia.ToUpper()).TrimEnd()).TrimStart(), p.value[i].ruc_concesionaria + ";" + datProvincia + ";" + datCiudad);
                    //if (dtCnstGeneral.Tables.Count > 0)
                    //{
                    //    datAgencia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    //}
                    //else
                    //{
                    //    //respuesta = new RespuestaDTO { message = "Error al Consultar la Agencia, por favor verificar", code = "404", };
                    //    mensaje_error = "Error al Consultar la Agencia, por favor verificar";
                    //    bandera = false;
                    //}
                    p.value[i].codprovincia = datProvincia;
                    p.value[i].codtipo_identificacion = datTipoIdentificacion;
                    p.value[i].codagencia = datAgencia;
                    p.value[i].codciudad = datCiudad;
                    p.value[i].codtipo_cliente = datTipoCliente;
                }
                if (bandera)
                {
                    p.value[i].guardar = "S";
                }
                else
                {
                    p.value[i].guardar = "N";
                }
                p.value[i].subsidio = "N";
                p.value[i].mensaje_error = mensaje_error;
                p.value[i].fecha = fecha;
                p.value[i].valido = "No Procesado";
            }
           // return respuesta;
            return "0";
        }


        public static string vehiculo(LecturaDatosDTO p)
        {
            Boolean bandera = true;
            string respuesta = "";
            string fecha = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            for (int i = 0; i < p.value.Count; i++)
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
                string mensaje_error = "";
                respuesta = "";
                //string concesionario = "";
                //string financiera = "";
                //string aseguradora = "";

                if (p.value[i].financiera == null || string.IsNullOrEmpty(p.value[i].financiera.ToString()))
                    p.value[i].financiera = "9980000000004;SIN BANCO / FINANCIERA";
                if (p.value[i].financiera == "" || (p.value[i].financiera.Length) < 10 || p.value[i].financiera.ToUpper() == "NULL")
                    p.value[i].financiera = "9980000000004;SIN BANCO / FINANCIERA";

                if (p.value[i].aseguradora == null || string.IsNullOrEmpty(p.value[i].aseguradora.ToString()))
                    p.value[i].aseguradora = "9980000000005;SIN ASEGURADORA";
                if (p.value[i].aseguradora == "" || (p.value[i].aseguradora.Length) < 10 || p.value[i].aseguradora.ToUpper() == "NULL")
                    p.value[i].aseguradora = "9980000000005;SIN ASEGURADORA";

                if (p.value[i].concesionaria == null || string.IsNullOrEmpty(p.value[i].concesionaria.ToString()))
                    p.value[i].concesionaria = "9980000000006;SIN CONCESIONARIOS";
                if (p.value[i].concesionaria == "" || (p.value[i].concesionaria.Length) < 10 || p.value[i].concesionaria.ToUpper() == "NULL")
                    p.value[i].concesionaria = "9980000000006;SIN CONCESIONARIOS";

                if (p.value[i].transmision == null || string.IsNullOrEmpty(p.value[i].transmision.ToString()))
                    p.value[i].transmision = "NO DEFINIDO";
                if (p.value[i].transmision == "" || p.value[i].transmision.ToUpper() == "NULL")
                    p.value[i].transmision = "NO DEFINIDO";

                if (p.value[i].placa == null || string.IsNullOrEmpty(p.value[i].placa.ToString()))
                    p.value[i].placa = "S/P";
                if (p.value[i].placa == "" || p.value[i].placa.ToUpper() == "NULL")
                    p.value[i].placa = "S/P";

                if (p.value[i].tipo_combustible == null || string.IsNullOrEmpty(p.value[i].tipo_combustible.ToString()))
                    p.value[i].tipo_combustible = "NO DEFINIDO";
                if (p.value[i].tipo_combustible == "" || p.value[i].tipo_combustible.ToUpper() == "NULL")
                    p.value[i].tipo_combustible = "NO DEFINIDO";

                if (p.value[i].tipo_cilindraje == null || string.IsNullOrEmpty(p.value[i].tipo_cilindraje.ToString()))
                    p.value[i].tipo_cilindraje = "NO DEFINIDO";
                if (p.value[i].tipo_cilindraje == "" || p.value[i].tipo_cilindraje.ToUpper() == "NULL")
                {
                    p.value[i].tipo_cilindraje = "NO DEFINIDO";
                }

                if (p.value[i].contacto == null || string.IsNullOrEmpty(p.value[i].contacto.ToString()))
                    p.value[i].contacto = "";

                if (p.value[i].version == null || string.IsNullOrEmpty(p.value[i].version.ToString()))
                    p.value[i].version = "NO DEFINIDO";
                if (p.value[i].version == "" || p.value[i].version.ToUpper() == "NULL")
                {
                    p.value[i].version = "NO DEFINIDO";
                }

                if (p.value[i].tipo_traccion == null || string.IsNullOrEmpty(p.value[i].tipo_traccion.ToString()))
                    p.value[i].tipo_traccion = "NO DEFINIDO";
                if (p.value[i].tipo_traccion == "" || p.value[i].tipo_traccion.ToUpper() == "NULL")
                {
                    p.value[i].tipo_traccion = "NO DEFINIDO";
                }

                if (p.value[i].tipo_cabina == null || string.IsNullOrEmpty(p.value[i].tipo_cabina.ToString()))
                    p.value[i].tipo_cabina = "NO DEFINIDO";
                if (p.value[i].tipo_cabina == "" || p.value[i].tipo_cabina.ToUpper() == "NULL")
                {
                    p.value[i].tipo_cabina = "NO DEFINIDO";
                }

                if (p.value[i].numero_puertas == null || string.IsNullOrEmpty(p.value[i].numero_puertas.ToString()))
                    p.value[i].numero_puertas = "1";
                if (p.value[i].numero_puertas == "" || p.value[i].numero_puertas.ToUpper() == "NULL")
                {
                    p.value[i].numero_puertas = "1";
                }

                if (p.value[i].aire_acondicionado == null || string.IsNullOrEmpty(p.value[i].aire_acondicionado.ToString()))
                    p.value[i].aire_acondicionado = "S";
                if (p.value[i].aire_acondicionado == "" || p.value[i].aire_acondicionado.ToUpper() == "NULL")
                {
                    p.value[i].aire_acondicionado = "S";
                }

                if (p.value[i].anio_fabrica == null || string.IsNullOrEmpty(p.value[i].anio_fabrica.ToString()))
                    p.value[i].anio_fabrica = string.Format("{0:yyyy}", DateTime.Now);
                if (p.value[i].anio_fabrica == "" || p.value[i].anio_fabrica.ToUpper() == "NULL")
                {
                    p.value[i].anio_fabrica = string.Format("{0:yyyy}", DateTime.Now);
                }

                if (p.value[i].tipo_vehiculo == null || string.IsNullOrEmpty(p.value[i].tipo_vehiculo.ToString()))
                    p.value[i].tipo_vehiculo = "AUTO";
                if (p.value[i].tipo_vehiculo == "" || p.value[i].tipo_vehiculo.ToUpper() == "NULL")
                {
                    p.value[i].tipo_vehiculo = "AUTO";
                }
                if (p.value[i].fecha_instalacion == null || string.IsNullOrEmpty(p.value[i].fecha_instalacion.ToString()))
                    p.value[i].fecha_instalacion = fecha;
                



                p.value[i].ruc_concesionaria = Utilidades.Catalogo(texto: ((p.value[i].concesionaria.ToUpper()).TrimEnd()).TrimStart());
                p.value[i].ruc_financiera = Utilidades.Catalogo(texto: ((p.value[i].financiera.ToUpper()).TrimEnd()).TrimStart());
                p.value[i].ruc_aseguradora = Utilidades.Catalogo(texto: ((p.value[i].aseguradora.ToUpper()).TrimEnd()).TrimStart());

                //String datconcesionario = p.value[i].ruc_concesionaria;

       
                if (p.value[i].chasis == null || string.IsNullOrEmpty(p.value[i].chasis.ToString()) || p.value[i].chasis.ToUpper() == "NULL")
                {
                    mensaje_error = "El Chasis se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].motor == null || string.IsNullOrEmpty(p.value[i].motor.ToString()) || p.value[i].motor.ToUpper() == "NULL")
                {
                    mensaje_error = "El Motor se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].marca == null || string.IsNullOrEmpty(p.value[i].marca.ToString()) || p.value[i].marca.ToUpper() == "NULL")
                {
                    mensaje_error = "El Marca se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].modelo == null || string.IsNullOrEmpty(p.value[i].modelo.ToString()) || p.value[i].modelo.ToUpper() == "NULL")
                {
                    mensaje_error = "El Modelo se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].tipo_vehiculo == null || string.IsNullOrEmpty(p.value[i].tipo_vehiculo.ToString()) || p.value[i].tipo_vehiculo.ToUpper() == "NULL")
                {
                    mensaje_error = "El Tipo de Vehiculo se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].color == null || string.IsNullOrEmpty(p.value[i].color.ToString()) || p.value[i].color.ToUpper() == "NULL")
                {
                    mensaje_error = "El Color se encuentra vacío";
                    bandera = false;
                }

                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].tipo.ToUpper(), proceso: 2, negocioId: p.value[i].negocio) == 0)
                {
                    // respuesta = new RespuestaDTO { message = "Error en dato de Tipo Cabina, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato de Tipo Cabina, por favor verificar";
                    bandera = false;
                }

                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].tipo_cilindraje.ToUpper(), proceso: 3, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Tipo Cilindraje, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Tipo Cilindraje, por favor verificar";
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].color.ToUpper(), proceso: 5, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Color, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Color, por favor verificar";
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].concesionaria, proceso: 6, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Concesionario, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Concesionario, por favor verificar";
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].marca.ToUpper(), proceso: 9, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Marca, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Marca, por favor verificar";
                    bandera = false;
                }

                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].provincia.ToUpper(), proceso: 11, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Provincia, por favor verificar";
                    bandera = false;
                }

                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].tipo_combustible.ToUpper(), proceso: 13, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Tipo Combustible, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Tipo Combustible, por favor verificar";
                    bandera = false;
                }

                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].tipo_traccion.ToUpper(), proceso: 18, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Tipo Traccion, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Tipo Traccion, por favor verificar";
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].transmision.ToUpper(), proceso: 19, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Transmisión, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Transmisión, por favor verificar";
                    bandera = false;
                }
                if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: p.value[i].version.ToUpper(), proceso: 20, negocioId: p.value[i].negocio) == 0)
                {
                    //respuesta = new RespuestaDTO { message = "Error en dato en Version, por favor verificar", code = "404", };
                    mensaje_error = "Error en dato en Version, por favor verificar";
                    bandera = false;
                }


                if (bandera)
                {
                    System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 2, ((p.value[i].tipo_cabina.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoCabina = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato en Provincia, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato en Provincia, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 3, ((p.value[i].tipo_cilindraje.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoCilindraje = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Cilindraje, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar el Tipo Cilindraje, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 5, ((p.value[i].color.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datColor = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar el Color, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar el Color, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 9, ((p.value[i].marca.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datMarca = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar la Marca, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Marca, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 11, ((p.value[i].provincia.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datProvincia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar la Provincia, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Provincia, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 13, ((p.value[i].tipo_combustible.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoCombustible = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Combustible, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar el Tipo Combustible, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 18, ((p.value[i].tipo_traccion.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoTraccion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo Tracción, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar el Tipo Tracción, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 19, ((p.value[i].transmision.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTransmision = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar la Transmision, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Transmision, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 20, ((p.value[i].version.ToUpper()).TrimEnd()).TrimStart(), "");
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datVersion = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar la Versión, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Versión, por favor verificar";
                        bandera = false;
                    }
                    // NO MOVERLO
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.value[i].ciudad.ToUpper()).TrimEnd()).TrimStart() + ";" + datProvincia, proceso: 4, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato en Ciudad, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato en Ciudad, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 4, ((p.value[i].ciudad.ToUpper()).TrimEnd()).TrimStart(), datProvincia);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datCiudad = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar la Ciudad, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Ciudad, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.value[i].modelo.ToUpper()).TrimEnd()).TrimStart() + ";" + datMarca, proceso: 10, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato en Modelo, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato en Modelo, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 10, ((p.value[i].modelo.ToUpper()).TrimEnd()).TrimStart(), datMarca);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datModelo = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar el Modelo, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar el Modelo, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.value[i].tipo_vehiculo.ToUpper()).TrimEnd()).TrimStart() + ";" + datMarca + ";" + datModelo, proceso: 17, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato el Tipo Vehiculo, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato el Tipo Vehiculo, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 17, ((p.value[i].tipo_vehiculo.ToUpper()).TrimEnd()).TrimStart(), datMarca + ";" + datModelo);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datTipoVehiculo = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar el Tipo de Vehiculo, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar el Tipo de Vehiculo, por favor verificar";
                        bandera = false;
                    }
                    if (ConsultarSQLServer.GuardarOledbCatalogo(catalogo: "000;" + ((p.value[i].agencia.ToUpper()).TrimEnd()).TrimStart() + ";" + p.value[i].ruc_concesionaria + ";" + datProvincia + ";" + datCiudad, proceso: 21, negocioId: p.value[i].negocio) == 0)
                    {
                        //respuesta = new RespuestaDTO { message = "Error en dato el Agencia, por favor verificar", code = "404", };
                        mensaje_error = "Error en dato el Agencia, por favor verificar";
                        bandera = false;
                    }

                    dtCnstGeneral = ConsultarSQLServer.CnstGenralCodigo(p.value[i].negocio, 21, ((p.value[i].agencia.ToUpper()).TrimEnd()).TrimStart(), p.value[i].ruc_concesionaria + ";" + datProvincia + ";" + datCiudad);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        datAgencia = Utilidades.Catalogo((string)dtCnstGeneral.Tables[0].Rows[0]["DATA"]);
                    }
                    else
                    {
                        //respuesta = new RespuestaDTO { message = "Error al Consultar la Agencia, por favor verificar", code = "404", };
                        mensaje_error = "Error al Consultar la Agencia, por favor verificar";
                        bandera = false;
                    }

                    p.value[i].codmarca = datMarca;
                    p.value[i].codmodelo = datModelo;
                    p.value[i].codtipo_vehiculo = datTipoVehiculo;
                    p.value[i].codcolor = datColor;
                    p.value[i].codtransmision = datTransmision;
                    p.value[i].codtipo_combustible = datTipoCombustible;
                    p.value[i].codtipo_cabina = datTipoCabina;
                    p.value[i].codtipo_cilindraje = datTipoCilindraje;
                    p.value[i].codtipo_traccion = datTipoTraccion;
                    p.value[i].codversion = datVersion;
                    p.value[i].codprovincia = datProvincia;
                    p.value[i].codciudad = datCiudad;
                    p.value[i].codagencia = datAgencia;
                    //p.value[i].ruc_financiera = financiera;
                    //p.value[i].ruc_aseguradora = aseguradora;
                    //p.value[i].ruc_concesionaria = concesionario;
                    if (bandera)
                    {
                        p.value[i].guardar = "S";
                    }
                    else
                    {
                        p.value[i].guardar = "N";
                    }
                    p.value[i].mensaje_error = mensaje_error;
                    p.value[i].fecha = fecha;
                    p.value[i].valido = "No Procesado";
                }
            }
            // return respuesta;
            return "0";

        }


        public static string VentaDirecta(LecturaDatosDTO p)
        {
            try
            {
                string respuesta = "";
                cliente(p);
                vehiculo(p);
                //string Valor = ConsultarSQLServer.GuardarDesinstalarMail(p);
                //respuesta = Valor;
                string respvehiculo = ConsultarSQLServer.GuardarVehiculoMail(p);
                respuesta = respvehiculo;
                string respventa = ConsultarSQLServer.GuardarVentaMail(p);
                respuesta = respventa;
                //return respuesta;
                EnviaEmailVentaGeneral(p);
                return respuesta;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static string EnviaEmailInstalacionGeneral(LecturaDatosDTO p)
        {
            try
            {
                StringBuilder cuerpo = new StringBuilder();
                cuerpo.Append("<H2>" + "Datos Procesados Instalación de " + p.titulo + "</H2>");
                cuerpo.Append("<H3>Fecha De Proceso: " + string.Format("{0:dd/MM/yyyy}", DateTime.Now) + Strings.Space(5) + "LOTE DE PROCESO :" + p.lote + "</H3>").AppendLine();
                cuerpo.Append("<table border='1' cellpadding='1' cellspacing='1' style='border-collapse: ... <p style='margin-top: 0; margin-bottom: 0'><font face=verdana size=1> ").AppendLine();
                cuerpo.Append("<tr style = 'background-color: #5BA2C2;' >").AppendLine();
                cuerpo.Append("<th>Chasis</th>");
                cuerpo.Append("<th>Concesionario</th>");
                cuerpo.Append("<th>Estado</th>");
                cuerpo.Append("<th>Mensaje</th>");
                cuerpo.Append("</tr>");
                for (int i = 0; i < p.value.Count; i++)
                {
                    cuerpo.Append("<tr><td>" + p.value[i].chasis + "</td>");
                    cuerpo.Append("<td>" + p.value[i].ruc_concesionaria + Strings.Space(1) + p.value[i].concesionaria + "</td>");
                    cuerpo.Append("<td>" + p.value[i].valido + "</td>");
                    cuerpo.Append("<td> " + p.value[i].mensaje_error + "</td>");
                    cuerpo.Append("</tr>").AppendLine();
                }
                cuerpo.Append("</table>");
                EnvioEmail(p, cuerpo);
                return "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static string EnviaEmailDesinstalacionGeneral(LecturaDatosDTO p)
        {
            try
            {
                StringBuilder cuerpo = new StringBuilder();
                cuerpo.Append("<H2>" + "Datos Procesados Desinstalación de " + p.titulo + "</H2>");
                cuerpo.Append("<H3>Fecha De Proceso: " + string.Format("{0:dd/MM/yyyy}", DateTime.Now) + Strings.Space(5) + "LOTE DE PROCESO :" + p.lote + "</H3>").AppendLine();
                cuerpo.Append("<table border='1' cellpadding='1' cellspacing='1' style='border-collapse: ... <p style='margin-top: 0; margin-bottom: 0'><font face=verdana size=1> ").AppendLine();
                cuerpo.Append("<tr style = 'background-color: #5BA2C2;' >").AppendLine();
                cuerpo.Append("<th>Chasis</th>");
                cuerpo.Append("<th>Concesionario</th>");
                cuerpo.Append("<th>Estado</th>");
                cuerpo.Append("<th>Mensaje</th>");
                cuerpo.Append("</tr>");
                for (int i = 0; i < p.value.Count; i++)
                {
                    cuerpo.Append("<tr><td>" + p.value[i].chasis + "</td>");
                    cuerpo.Append("<td>" + p.value[i].ruc_concesionaria + Strings.Space(1) + p.value[i].concesionaria + "</td>");
                    cuerpo.Append("<td>" + p.value[i].valido + "</td>");
                    cuerpo.Append("<td> " + p.value[i].mensaje_error + "</td>");
                    cuerpo.Append("</tr>").AppendLine();
                }
                cuerpo.Append("</table>");
                EnvioEmail(p, cuerpo);
                return "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static string EnviaEmailCambioPropietarioGeneral(LecturaDatosDTO p)
        {
            try
            {
                StringBuilder cuerpo = new StringBuilder();
                cuerpo.Append("<H2>" + "Datos Procesados Cambio de Propietario de " + p.titulo + "</H2>");
                cuerpo.Append("<H3>Fecha De Proceso: " + string.Format("{0:dd/MM/yyyy}", DateTime.Now) + Strings.Space(5) + "LOTE DE PROCESO :" + p.lote + "</H3>").AppendLine();
                cuerpo.Append("<table border='1' cellpadding='1' cellspacing='1' style='border-collapse: ... <p style='margin-top: 0; margin-bottom: 0'><font face=verdana size=1> ").AppendLine();
                cuerpo.Append("<tr style = 'background-color: #5BA2C2;' >").AppendLine();
                cuerpo.Append("<th>Nombre Cliente</th>");
                cuerpo.Append("<th>Chasis</th>");
                cuerpo.Append("<th>Estado</th>");
                cuerpo.Append("<th>Mensaje</th>");
                cuerpo.Append("</tr>");
                for (int i = 0; i < p.value.Count; i++)
                {
                    cuerpo.Append("<tr><td>" + p.value[i].apellido_paterno + " " + p.value[i].apellido_materno + " " + p.value[i].primer_nombre + "</td>");
                    cuerpo.Append("<td>" + p.value[i].chasis + "</td>");
                    cuerpo.Append("<td>" + p.value[i].valido + "</td>");
                    cuerpo.Append("<td> " + p.value[i].mensaje_error + "</td>");
                    cuerpo.Append("</tr>").AppendLine();
                }
                cuerpo.Append("</table>");
                EnvioEmail(p, cuerpo);
                return "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static string EnviaEmailVentaGeneral(LecturaDatosDTO p)
        {
            try
            {
                StringBuilder cuerpo = new StringBuilder();
                cuerpo.Append("<H2>" + "Datos Procesados Creación de " + p.titulo + "</H2>");
                cuerpo.Append("<H3>Fecha De Proceso: " + string.Format("{0:dd/MM/yyyy}", DateTime.Now) + Strings.Space(5) + "LOTE DE PROCESO :" + p.lote + "</H3>").AppendLine();
                cuerpo.Append("<table border='1' cellpadding='1' cellspacing='1' style='border-collapse: ... <p style='margin-top: 0; margin-bottom: 0'><font face=verdana size=1> ").AppendLine();
                cuerpo.Append("<tr style = 'background-color: #5BA2C2;' >").AppendLine();
                cuerpo.Append("<th>Nombre Cliente</th>");
                cuerpo.Append("<th>Chasis</th>");
                cuerpo.Append("<th>Estado</th>");
                cuerpo.Append("<th>Mensaje</th>");
                cuerpo.Append("</tr>");
                for (int i = 0; i < p.value.Count; i++)
                {
                    cuerpo.Append("<tr><td>" + p.value[i].apellido_paterno + " " + p.value[i].apellido_materno + " " + p.value[i].primer_nombre + "</td>");
                    cuerpo.Append("<td>" + p.value[i].chasis + "</td>");
                    cuerpo.Append("<td>" + p.value[i].valido + "</td>");
                    cuerpo.Append("<td> " + p.value[i].mensaje_error + "</td>");
                    cuerpo.Append("</tr>").AppendLine();
                }
                cuerpo.Append("</table>");
                EnvioEmail(p, cuerpo);
                return "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static string EnvioEmail(LecturaDatosDTO p, StringBuilder cuerpo)
        {
            try
            {
                var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
                System.Net.Mail.MailMessage correo = new System.Net.Mail.MailMessage();
                correo.From = new System.Net.Mail.MailAddress(MyConfig.GetValue<string>("MAIL:usuario"));
                correo.To.Add(p.correo);
                string mailToBcc = MyConfig.GetValue<string>("MAIL:copia");
                String[] mailToBccCollection = mailToBcc.Split(";");
                foreach (string mailTooBcc in mailToBccCollection)
                {
                   correo.Bcc.Add(mailTooBcc);
                }
                correo.Subject = "RE " + p.name;
                string htmlbody = cuerpo.ToString();
                correo.Body = htmlbody;
                correo.Priority = MailPriority.High;
                correo.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient(MyConfig.GetValue<string>("MAIL:smtp"), MyConfig.GetValue<int>("MAIL:puerto"));
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential(MyConfig.GetValue<string>("MAIL:usuario"), MyConfig.GetValue<string>("MAIL:clave"));
                smtp.Send(correo);
                correo.Dispose();
                return "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static Boolean ValidaTexto(string texto)
        {
            bool ValidaTexto = true;
            for (int indice = 0; indice <= texto.ToString().Trim().ToUpper().Length - 1; indice++)
            {
                string caracteresValidos = "^[0-9a-zA-Z]*$";
                System.Text.RegularExpressions.Match match = Regex.Match(input: texto, pattern: caracteresValidos);
                if (!match.Success)
                    ValidaTexto = false;
            }
            return ValidaTexto;
        }


        public static bool IsMail(string email)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex(@"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");
            return reg.IsMatch(email);
        }


        public static string CambioPropietarioTDE(LecturaDatosDTO p)
        {
            try
            {
                string respuesta = "";
                Boolean bandera = true;
                string fecha = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                for (int i = 0; i < p.value.Count; i++)
                {
                    string mensaje_error = "";
                    if ((p.value[i].ruc_aseguradora.Length) < 8)
                    {
                        if (p.value[i].aseguradora == null || string.IsNullOrEmpty(p.value[i].aseguradora.ToString()))
                            p.value[i].aseguradora = "9980000000005;SIN ASEGURADORA";
                        if (p.value[i].aseguradora == "" || (p.value[i].aseguradora.Length) < 10 || p.value[i].aseguradora.ToUpper() == "NULL")
                            p.value[i].aseguradora = "9980000000005;SIN ASEGURADORA";
                    }
                    if ((p.value[i].ruc_financiera.Length) < 8)
                    {
                        if (p.value[i].financiera == null || string.IsNullOrEmpty(p.value[i].financiera.ToString()))
                            p.value[i].financiera = "9980000000004;SIN BANCO / FINANCIERA";
                        if (p.value[i].financiera == "" || (p.value[i].financiera.Length) < 10 || p.value[i].financiera.ToUpper() == "NULL")
                            p.value[i].financiera = "9980000000004;SIN BANCO / FINANCIERA";
                    }
                    if ((p.value[i].ruc_concesionaria.Length) < 8)
                    {

                        if (p.value[i].concesionaria == null || string.IsNullOrEmpty(p.value[i].concesionaria.ToString()))
                            p.value[i].concesionaria = "9980000000006;SIN CONCESIONARIOS";
                        if (p.value[i].concesionaria == "" || (p.value[i].concesionaria.Length) < 10 || p.value[i].concesionaria.ToUpper() == "NULL")
                            p.value[i].concesionaria = "9980000000006;SIN CONCESIONARIOS";
                    }
                    if (p.value[i].plazo == null || string.IsNullOrEmpty(p.value[i].plazo.ToString()))
                        p.value[i].plazo = "12";
                    if (p.value[i].plazo == "" || p.value[i].plazo.ToUpper() == "NULL")
                    {
                        p.value[i].plazo = "12";
                    }
                    if (p.value[i].plazo_aseguradora == null || string.IsNullOrEmpty(p.value[i].plazo_aseguradora.ToString()))
                        p.value[i].plazo_aseguradora = "0";
                    if (p.value[i].plazo_aseguradora == "" || p.value[i].plazo_aseguradora.ToUpper() == "NULL")
                    {
                        p.value[i].plazo_aseguradora = "0";
                    }
                    if (p.value[i].plazo_financiera == null || string.IsNullOrEmpty(p.value[i].plazo_financiera.ToString()))
                        p.value[i].plazo_financiera = "0";
                    if (p.value[i].plazo_financiera == "" || p.value[i].plazo_financiera.ToUpper() == "NULL")
                    {
                        p.value[i].plazo_financiera = "0";
                    }
                    if (p.value[i].idExterno == null || string.IsNullOrEmpty(p.value[i].idExterno.ToString()) || p.value[i].idExterno.ToUpper() == "NULL")
                        p.value[i].idExterno = "";
                    if (p.value[i].ordenInstalacion == null || string.IsNullOrEmpty(p.value[i].ordenInstalacion.ToString()) || p.value[i].ordenInstalacion.ToUpper() == "NULL")
                        p.value[i].ordenInstalacion = "";

                    if (p.value[i].numero_identificacion == null || string.IsNullOrEmpty(p.value[i].numero_identificacion.ToString()) || p.value[i].numero_identificacion.ToUpper() == "NULL")
                    {
                        mensaje_error = "El número de identificación se encuentra vacío";
                        bandera = false;
                    }
                    if (!ValidaTexto(p.value[i].numero_identificacion))
                    {
                        mensaje_error = "El número de identificación contiene caracteres no permitidos";
                        bandera = false;
                    }
                    if (p.value[i].direccion_cliente == null || string.IsNullOrEmpty(p.value[i].direccion_cliente.ToString()) || p.value[i].direccion_cliente.ToUpper() == "NULL")
                    {
                        mensaje_error = "La dirección del Cliente se encuentra Vacia";
                        bandera = false;
                    }
                    if (p.value[i].chasis == null || string.IsNullOrEmpty(p.value[i].chasis.ToString()) || p.value[i].chasis.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Chasis se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].ruc_concesionaria == null || string.IsNullOrEmpty(p.value[i].ruc_concesionaria.ToString()) || p.value[i].ruc_concesionaria.ToUpper() == "NULL")
                    {
                        mensaje_error = "El concesionario se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].telefono_cliente == null || string.IsNullOrEmpty(p.value[i].telefono_cliente.ToString()) || p.value[i].telefono_cliente.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Teléfono se encuentra Vacio";
                        bandera = false;
                    }
                    if (p.value[i].celular_cliente == null || string.IsNullOrEmpty(p.value[i].celular_cliente.ToString()) || p.value[i].celular_cliente.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Campo Número de Celular se encuentra Vacio";
                        bandera = false;
                    }
                    if (string.IsNullOrEmpty(p.value[i].direccion_email) || !IsMail(p.value[i].direccion_email))
                    {
                        mensaje_error = "El Email no es válido";
                        bandera = false;
                    }
                    if (p.value[i].celular_cliente != "0")
                    {
                        if (!(p.value[i].celular_cliente.Substring(0, 1) != "0" && p.value[i].celular_cliente.Length == 7))
                        {
                            if (!(p.value[i].celular_cliente.Substring(0, 1) == "0" && p.value[i].celular_cliente.Length == 9))
                            {
                                if (!(p.value[i].celular_cliente.Substring(0, 2) == "09" && p.value[i].celular_cliente.Length == 10))
                                {
                                    mensaje_error = "Celular, cantidad de dígito incorrecto";
                                    bandera = false;
                                }
                            }
                        }
                    }
                    if (p.value[i].telefono_cliente != "0")
                    {
                        if (p.value[i].telefono_cliente.Length != 7)
                        {
                            if (p.value[i].telefono_cliente.Length != 9)
                            {
                                if (!(p.value[i].telefono_cliente.Substring(0, 2) == "09" && p.value[i].telefono_cliente.Length == 10))
                                {
                                    mensaje_error = "Teléfono, cantidad de dígito incorrecto";
                                    bandera = false;
                                }
                            }
                        }
                    }
                    if (bandera)
                    {
                        System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                        dtCnstGeneral = ConsultarSQLServer.ConsultaTDECiudadProvincia(p.value[i].ciudad, p.value[i].numero_identificacion, p.value[i].ruc_concesionaria, p.value[i].ejecutiva, p.value[i].chasis, p.value[i].negocio);
                        if (dtCnstGeneral.Tables.Count > 0)
                        {
                            p.value[i].codtipo_identificacion = (string)dtCnstGeneral.Tables[0].Rows[0]["TIPO_IDENTIFICACION"];
                            p.value[i].codciudad = (string)dtCnstGeneral.Tables[0].Rows[0]["CIUDAD_ID"];
                            p.value[i].codprovincia = (string)dtCnstGeneral.Tables[0].Rows[0]["PROVINCIA_ID"];
                            p.value[i].codagencia = (string)dtCnstGeneral.Tables[0].Rows[0]["CODIGO_SUCURSAL"];
                        }
                    }
                    if (bandera)
                    {
                        p.value[i].guardar = "S";
                    }
                    else
                    {
                        p.value[i].guardar = "N";
                        respuesta = mensaje_error;
                    }
                    p.value[i].subsidio = "N";
                    p.value[i].mensaje_error = mensaje_error;
                    p.value[i].fecha = fecha;
                    p.value[i].valido = "No Procesado";
                }
                string Valor = ConsultarSQLServer.GuardarVentaTDEMail(p);
                respuesta = Valor;
                EnviaEmailCambioPropietarioGeneral(p);              
                return respuesta;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static string VehiculoTDE(LecturaDatosDTO p)
        {
            try
            {
                string respuesta = "";
                Boolean bandera = true;
                string fecha = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                for (int i = 0; i < p.value.Count; i++)
                {
                    string mensaje_error = "";
                    if (p.value[i].ruc_concesionaria == null || string.IsNullOrEmpty(p.value[i].ruc_concesionaria.ToString()) || p.value[i].ruc_concesionaria.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Concesionario se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].chasis == null || string.IsNullOrEmpty(p.value[i].chasis.ToString()) || p.value[i].chasis.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Chasis se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].motor == null || string.IsNullOrEmpty(p.value[i].motor.ToString()) || p.value[i].motor.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Motor se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].marca == null || string.IsNullOrEmpty(p.value[i].marca.ToString()) || p.value[i].marca.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Marca se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].modelo == null || string.IsNullOrEmpty(p.value[i].modelo.ToString()) || p.value[i].modelo.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Modelo se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].tipo_vehiculo == null || string.IsNullOrEmpty(p.value[i].tipo_vehiculo.ToString()) || p.value[i].tipo_vehiculo.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Tipo de Vehiculo se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].color == null || string.IsNullOrEmpty(p.value[i].color.ToString()) || p.value[i].color.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Color se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].transmision == null || string.IsNullOrEmpty(p.value[i].transmision.ToString()) || p.value[i].transmision.ToUpper() == "NULL")
                    {
                        mensaje_error = "La Transmisión se encuentra vacía";
                        bandera = false;
                    }
                    if (p.value[i].tipo_combustible == null || string.IsNullOrEmpty(p.value[i].tipo_combustible.ToString()) || p.value[i].tipo_combustible.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Tipo de combustible se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].tipo_cabina == null || string.IsNullOrEmpty(p.value[i].tipo_cabina.ToString()) || p.value[i].tipo_cabina.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Tipo de Cabina se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].tipo_cilindraje == null || string.IsNullOrEmpty(p.value[i].tipo_cilindraje.ToString()) || p.value[i].tipo_cilindraje.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Tipo de Cilindraje se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].tipo_traccion == null || string.IsNullOrEmpty(p.value[i].tipo_traccion.ToString()) || p.value[i].tipo_traccion.ToUpper() == "NULL")
                    {
                        mensaje_error = "La Tipo de Tracción se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].version == null || string.IsNullOrEmpty(p.value[i].version.ToString()) || p.value[i].version.ToUpper() == "NULL")
                    {
                        mensaje_error = "La Versión se encuentra vacía";
                        bandera = false;
                    }
                    if (p.value[i].anio_fabrica == null || string.IsNullOrEmpty(p.value[i].anio_fabrica.ToString()) || p.value[i].anio_fabrica.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Año de fábrica se encuentra vacío";
                        bandera = false;
                    }
                    if (p.value[i].fecha == null || string.IsNullOrEmpty(p.value[i].fecha.ToString()) || p.value[i].fecha.ToUpper() == "NULL")
                    {
                        mensaje_error = "La Fecha se encuentra Vacía";
                        bandera = false;
                    }
                    if (p.value[i].aire_acondicionado == null || string.IsNullOrEmpty(p.value[i].aire_acondicionado.ToString()) || p.value[i].aire_acondicionado.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Aire Acondicionado se encuentra Vacío";
                        bandera = false;
                    }
                    if (p.value[i].numero_puertas == null || string.IsNullOrEmpty(p.value[i].numero_puertas.ToString()) || p.value[i].numero_puertas.ToUpper() == "NULL")
                    {
                        mensaje_error = "El Número de puertas se encuentra Vacío";
                        bandera = false;
                    }
                    if (p.value[i].ejecutiva == null || string.IsNullOrEmpty(p.value[i].ejecutiva.ToString()) || p.value[i].ejecutiva.ToUpper() == "NULL")
                    {
                        mensaje_error = "La Ejecutiva que solicita se encuentra Vacía";
                        bandera = false;
                    }
                    if (bandera)
                    {
                        System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                        dtCnstGeneral = ConsultarSQLServer.ValidacionVehiculo(p.value[i].marca, p.value[i].modelo, p.value[i].tipo_vehiculo, p.value[i].color, p.value[i].transmision, p.value[i].motor, p.value[i].chasis, p.value[i].ruc_concesionaria, p.value[i].tipo_combustible,  p.value[i].tipo_cabina, p.value[i].tipo_cilindraje, p.value[i].tipo_traccion, p.value[i].version);
                        if (dtCnstGeneral.Tables.Count > 0)
                        {
                            p.value[i].codmarca = (string)dtCnstGeneral.Tables[0].Rows[0]["MARCA"];
                            p.value[i].codmodelo = (string)dtCnstGeneral.Tables[0].Rows[0]["MODELO"];
                            p.value[i].codtipo_vehiculo = (string)dtCnstGeneral.Tables[0].Rows[0]["TIPO"];
                            p.value[i].codcolor = (string)dtCnstGeneral.Tables[0].Rows[0]["COLOR"];
                            p.value[i].codtransmision = (string)dtCnstGeneral.Tables[0].Rows[0]["TRANSMISION"];
                            p.value[i].codtipo_combustible = (string)dtCnstGeneral.Tables[0].Rows[0]["TIPOCOMBUSTIBLE"];
                            p.value[i].codtipo_cabina = (string)dtCnstGeneral.Tables[0].Rows[0]["TIPOCABINA"];
                            p.value[i].codtipo_cilindraje = (string)dtCnstGeneral.Tables[0].Rows[0]["TIPOCILINDRAJE"];
                            p.value[i].codtipo_traccion = (string)dtCnstGeneral.Tables[0].Rows[0]["TIPOTRACCION"];
                            p.value[i].codversion = (string)dtCnstGeneral.Tables[0].Rows[0]["VERSION"];
                        }
                        if (p.value[i].codmarca == null || string.IsNullOrEmpty(p.value[i].codmarca.ToString()) || p.value[i].codmarca.ToUpper() == "NULL")
                        {
                            mensaje_error = "La Marca no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codmodelo == null || string.IsNullOrEmpty(p.value[i].codmodelo.ToString()) || p.value[i].codmodelo.ToUpper() == "NULL")
                        {
                            mensaje_error = "El Modelo no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codtipo_vehiculo == null || string.IsNullOrEmpty(p.value[i].codtipo_vehiculo.ToString()) || p.value[i].codtipo_vehiculo.ToUpper() == "NULL")
                        {
                            mensaje_error = "El Tipo de Vehiculo no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codcolor == null || string.IsNullOrEmpty(p.value[i].codcolor.ToString()) || p.value[i].codcolor.ToUpper() == "NULL")
                        {
                            mensaje_error = "El Color no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codtransmision == null || string.IsNullOrEmpty(p.value[i].codtransmision.ToString()) || p.value[i].codtransmision.ToUpper() == "NULL")
                        {
                            mensaje_error = "La Transmisión no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codtipo_combustible == null || string.IsNullOrEmpty(p.value[i].codtipo_combustible.ToString()) || p.value[i].codtipo_combustible.ToUpper() == "NULL")
                        {
                            mensaje_error = "El Tipo de combustible no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codtipo_cabina == null || string.IsNullOrEmpty(p.value[i].codtipo_cabina.ToString()) || p.value[i].codtipo_cabina.ToUpper() == "NULL")
                        {
                            mensaje_error = "El Tipo de Cabina no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codtipo_cilindraje == null || string.IsNullOrEmpty(p.value[i].codtipo_cilindraje.ToString()) || p.value[i].codtipo_cilindraje.ToUpper() == "NULL")
                        {
                            mensaje_error = "El Tipo de Cilindraje no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codtipo_traccion == null || string.IsNullOrEmpty(p.value[i].codtipo_traccion.ToString()) || p.value[i].codtipo_traccion.ToUpper() == "NULL")
                        {
                            mensaje_error = "La Tipo de Tracción no existe en el catalogo";
                            bandera = false;
                        }
                        if (p.value[i].codversion == null || string.IsNullOrEmpty(p.value[i].codversion.ToString()) || p.value[i].codversion.ToUpper() == "NULL")
                        {
                            mensaje_error = "La Versión no existe en el catalogo";
                            bandera = false;
                        }
                    }
                    if (bandera)
                    {
                        p.value[i].guardar = "S";
                    }
                    else
                    {
                        p.value[i].guardar = "N";
                    }
                    p.value[i].mensaje_error = mensaje_error;
                    //p.value[i].fecha = fecha;
                    p.value[i].valido = "No Procesado";
                }
                string Valor = ConsultarSQLServer.GuardarVehiculoTDEMail(p);
                respuesta = Valor;
                EnviaEmailInstalacionGeneral(p);
                return respuesta;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static string DesinstalacionTDE(LecturaDatosDTO p)
        {

            Boolean bandera = true;
            string respuesta = "";
            string fecha = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
            for (int i = 0; i < p.value.Count; i++)
            {
                string mensaje_error = "";
                if (p.value[i].chasis == null || string.IsNullOrEmpty(p.value[i].chasis.ToString()) || p.value[i].chasis.ToUpper() == "NULL")
                {
                    mensaje_error = "El Chasis se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].ruc_concesionaria == null || string.IsNullOrEmpty(p.value[i].ruc_concesionaria.ToString()) || p.value[i].ruc_concesionaria.ToUpper() == "NULL")
                {
                    mensaje_error = "El concesionario se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].cliente_id == null || string.IsNullOrEmpty(p.value[i].cliente_id.ToString()) || p.value[i].cliente_id.ToUpper() == "NULL")
                {
                    mensaje_error = "El ClienteId se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].cliente_nombre == null || string.IsNullOrEmpty(p.value[i].cliente_nombre.ToString()) || p.value[i].cliente_nombre.ToUpper() == "NULL")
                {
                    mensaje_error = "El Nombre del Cliente se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].agencia == null || string.IsNullOrEmpty(p.value[i].agencia.ToString()) || p.value[i].agencia.ToUpper() == "NULL")
                {
                    mensaje_error = "La Agencia se encuentra vacío";
                    bandera = false;
                }
                if (p.value[i].observacion == null || string.IsNullOrEmpty(p.value[i].observacion.ToString()) || p.value[i].observacion.ToUpper() == "NULL")
                {
                    mensaje_error = "La Observación se encuentra Vacia";
                    bandera = false;
                }
                if (bandera)
                {
                    System.Data.DataSet dtCnstGeneral = new System.Data.DataSet();
                    dtCnstGeneral = ConsultarSQLServer.ValidacionDesinstalacion(p.value[i].agencia, p.value[i].ruc_concesionaria, p.value[i].ejecutiva, p.value[i].chasis, p.value[i].motivo);
                    if (dtCnstGeneral.Tables.Count > 0)
                    {
                        p.value[i].codagencia = (string)dtCnstGeneral.Tables[0].Rows[0]["CODIGO_AGENCIA"];
                        p.value[i].ejecutiva = (string)dtCnstGeneral.Tables[0].Rows[0]["CODIGO_EJECUTIVA"];
                        if ((string)dtCnstGeneral.Tables[0].Rows[0]["DESINSTALADO"] == "SI")
                        {
                            mensaje_error = "El Vehiculo ya tiene una OS de Desinstalación";
                            bandera = false;
                        }
                        if ((string)dtCnstGeneral.Tables[0].Rows[0]["CAMBIOPROPIETARIO"] == "SI")
                        {
                            mensaje_error = "El Vehiculo ya tiene un cambio de propietario";
                            bandera = false;
                        }
                        //if ((string)dtCnstGeneral.Tables[0].Rows[0]["MOTIVO_TDE"] == "")
                        //{
                        //    mensaje_error = "No existe motivo desinstalación";
                        //    bandera = false;
                        //}
                    }
                    if (p.value[i].codagencia == null || string.IsNullOrEmpty(p.value[i].codagencia.ToString()) || p.value[i].codagencia.ToUpper() == "NULL")
                    {
                        mensaje_error = "No se pudo establecer el codigo de la Agencia";
                        bandera = false;
                    }
                    if (bandera)
                    {
                        p.value[i].guardar = "S";
                    }
                    else
                    {
                        p.value[i].guardar = "N";
                        respuesta = mensaje_error;
                    }
                    p.value[i].mensaje_error = mensaje_error;
                    p.value[i].fecha = fecha;
                    p.value[i].valido = "No Procesado";
                }          
            }
            string Valor = ConsultarSQLServer.GuardarDesinstalarTDEMail(p);
            respuesta = Valor;
            EnviaEmailDesinstalacionGeneral(p);
            return respuesta;
        }


    }
}
