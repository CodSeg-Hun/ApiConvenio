using ApiConvenio.Modelo;
using ApiConvenio.Repositorio.IRepositorio;
using Microsoft.Extensions.Logging;
using System.Data;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using ApiConvenio.DTO;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace ApiConvenio.Repositorio
{
    public class ConsultarSQLServer : IConsultarEnMemoria
    {
        private string CadenaConexion;
        private readonly ILogger<ConsultarSQLServer> log;

        public ConsultarSQLServer(AccesoDatos cadenaConexion, ILogger<ConsultarSQLServer> l)
        {
            CadenaConexion = cadenaConexion.CadenaConexionSQL;
            this.log = l;
        }
        
        private SqlConnection conexion()
        {
            return new SqlConnection(CadenaConexion);
        }
      
        public static DataSet ConsultaChasis(string negocioId, string chasis)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            DataSet ds = new DataSet();
            UnidadRespDTO u = null;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_interfaz_instalacion_manual", connection))
                    {
                        connection.Open();
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@DATCHASIS", SqlDbType.VarChar).Value = chasis;
                        command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.BigInt).Value = negocioId;
                        command.Parameters.Add("@PROCESO", SqlDbType.Int).Value = 5;
                        var result = command.ExecuteReader();
                        ds.Load(result, LoadOption.OverwriteChanges, "Table");
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public static int GuardarOledbCatalogo(string negocioId, string catalogo, Int32 proceso)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            int resultado = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_catalogos_avis", connection))
                    {
                        connection.Open();
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = negocioId;
                        command.Parameters.Add("@CODIGO", SqlDbType.VarChar).Value = "";
                        command.Parameters.Add("@DESCRIPCION", SqlDbType.VarChar).Value = "";
                        command.Parameters.Add("@ESTADO", SqlDbType.VarChar).Value = "";
                        command.Parameters.Add("@TEXTO", SqlDbType.VarChar).Value = catalogo;
                        command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = proceso;
                        command.ExecuteNonQuery();
                        connection.Close();
                        resultado = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultado;
        }


        public static DataSet CnstGenralCodigo(string negocioId, int proceso, string descripcion, string campo)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_catalogos_avis_consulta", connection))
                    {
                        connection.Open();
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = negocioId;
                        command.Parameters.Add("@DESCRIPCION", SqlDbType.VarChar).Value = descripcion;
                        command.Parameters.Add("@TEXTO", SqlDbType.VarChar).Value = campo;
                        command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = proceso;
                        var result = command.ExecuteReader();
                        ds.Load(result, LoadOption.OverwriteChanges, "Table");
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public static string GuardarVehiculoLatam(CrearDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_interfaz_instalacion_latam", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            string secuencia = "";
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            command.Parameters.Add("@MARCA", SqlDbType.VarChar).Value = p.marca;
                            command.Parameters.Add("@MODELO", SqlDbType.VarChar).Value = p.modelo;
                            command.Parameters.Add("@TIPO", SqlDbType.VarChar).Value = p.tipoVehiculo;
                            command.Parameters.Add("@COLOR", SqlDbType.VarChar).Value = p.color;
                            command.Parameters.Add("@TRANSMISION", SqlDbType.VarChar).Value = p.transmision;
                            command.Parameters.Add("@MOTOR", SqlDbType.VarChar).Value = p.motor.ToUpper();
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                            command.Parameters.Add("@CONCESIONARIO", SqlDbType.VarChar).Value = p.concesionario;
                            command.Parameters.Add("@TIPOCOMBUSTIBLE", SqlDbType.VarChar).Value = p.tipoCombustible;
                            command.Parameters.Add("@TIPOCABINA", SqlDbType.VarChar).Value = p.tipoCabina;
                            command.Parameters.Add("@TIPOCILINDRAJE", SqlDbType.VarChar).Value = p.tipoCilindraje;
                            command.Parameters.Add("@TIPOTRACCION", SqlDbType.VarChar).Value = p.tipoTraccion;
                            command.Parameters.Add("@VERSION", SqlDbType.VarChar).Value = p.version;
                            command.Parameters.Add("@ANIO_FABRICA", SqlDbType.Int).Value = p.aniofabrica;
                            command.Parameters.Add("@FECHA", SqlDbType.VarChar).Value = p.fecha;
                            command.Parameters.Add("@AIRE_ACONDICIONADO", SqlDbType.VarChar).Value = p.aireAcondicionado.ToUpper();
                            command.Parameters.Add("@NUMERO_PUERTAS", SqlDbType.Int).Value = p.numeroPuertas;
                            command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                            command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@EJECUTIVA_SOLICITA", SqlDbType.VarChar).Value = p.ejecutiva;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters.Add("@FECHA_INSTALACION", SqlDbType.DateTime).Value = p.fecha;
                            command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.BigInt).Value = p.negocioId;
                            command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.provincia;
                            command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.ciudad.ToUpper();
                            command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.agencia.ToUpper();
                            command.Parameters.Add("@LUGAR_INSTALACION", SqlDbType.VarChar).Value = p.localizacion.ToUpper();
                            command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto.ToUpper();
                            command.Parameters.Add("@PLACA", SqlDbType.VarChar).Value = p.placa.ToUpper();
                            command.Parameters.Add("@FINANCIERA", SqlDbType.VarChar).Value = p.financiera;
                            command.Parameters.Add("@ASEGURADORA", SqlDbType.VarChar).Value = p.aseguradora;
                            command.Parameters.Add("@OPERACION", SqlDbType.VarChar).Value = p.operacion;
                            command.Parameters.Add("@TIPOPRODUCTO", SqlDbType.VarChar).Value = p.tipo.ToUpper();
                            command.Parameters.Add("@SERVICIOS", SqlDbType.VarChar).Value = p.accesorio;
                            command.Parameters.Add("@PLAZO", SqlDbType.VarChar).Value = p.plazo;
                            command.Parameters.Add("@OBSERVACION", SqlDbType.VarChar).Value = p.observacion.ToUpper();
                            command.Parameters.Add("@FECHA_TURNO", SqlDbType.VarChar).Value = p.fechaturno;
                            command.Parameters.Add("@LUGAR_TURNO", SqlDbType.VarChar).Value = p.lugarturno.ToUpper();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                            command.ExecuteNonQuery();
                            transaccion.Commit();
                            secuencia= System.Convert.ToString(loteId);
                            resultado = "OK" + ";" + secuencia;
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarVehiculo(CrearDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_interfaz_instalacion_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            command.Parameters.Add("@MARCA", SqlDbType.VarChar).Value = p.marca;
                            command.Parameters.Add("@MODELO", SqlDbType.VarChar).Value = p.modelo;
                            command.Parameters.Add("@TIPO", SqlDbType.VarChar).Value = p.tipoVehiculo;
                            command.Parameters.Add("@COLOR", SqlDbType.VarChar).Value = p.color;
                            command.Parameters.Add("@TRANSMISION", SqlDbType.VarChar).Value = p.transmision;
                            command.Parameters.Add("@MOTOR", SqlDbType.VarChar).Value = p.motor.ToUpper();
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                            command.Parameters.Add("@CONCESIONARIO", SqlDbType.VarChar).Value = p.concesionario;
                            command.Parameters.Add("@TIPOCOMBUSTIBLE", SqlDbType.VarChar).Value = p.tipoCombustible;
                            command.Parameters.Add("@TIPOCABINA", SqlDbType.VarChar).Value = p.tipoCabina;
                            command.Parameters.Add("@TIPOCILINDRAJE", SqlDbType.VarChar).Value = p.tipoCilindraje;
                            command.Parameters.Add("@TIPOTRACCION", SqlDbType.VarChar).Value = p.tipoTraccion;
                            command.Parameters.Add("@VERSION", SqlDbType.VarChar).Value = p.version;
                            command.Parameters.Add("@ANIO_FABRICA", SqlDbType.Int).Value = p.aniofabrica;
                            command.Parameters.Add("@FECHA", SqlDbType.VarChar).Value = p.fecha;
                            command.Parameters.Add("@AIRE_ACONDICIONADO", SqlDbType.VarChar).Value = p.aireAcondicionado.ToUpper();
                            command.Parameters.Add("@NUMERO_PUERTAS", SqlDbType.Int).Value = p.numeroPuertas;
                            command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                            command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@EJECUTIVA_SOLICITA", SqlDbType.VarChar).Value = p.ejecutiva;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters.Add("@FECHA_INSTALACION", SqlDbType.DateTime).Value = p.fecha;
                            command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.BigInt).Value = p.negocioId;
                            command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.provincia;
                            command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.ciudad;
                            command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.agencia;
                            command.Parameters.Add("@LUGAR_INSTALACION", SqlDbType.VarChar).Value = p.localizacion.ToUpper();
                            command.Parameters.Add("@PLACA", SqlDbType.VarChar).Value = p.placa.ToUpper();
                            command.Parameters.Add("@FINANCIERA", SqlDbType.VarChar).Value = p.financiera;
                            command.Parameters.Add("@ASEGURADORA", SqlDbType.VarChar).Value = p.aseguradora;
                            command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto;
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                            command.ExecuteNonQuery();
                            transaccion.Commit();
                            //connection.Close();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarVehiculoMail(LecturaDatosDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            int indice = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_interfaz_instalacion_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            p.lote = System.Convert.ToString(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            for (int i = 0; i < p.value.Count; i++)
                            {
                                if (p.value[i].guardar == "S")
                                {
                                    indice = i;                                 
                                    command.Parameters.Clear();
                                    command.Parameters.Add("@MARCA", SqlDbType.VarChar).Value = p.value[i].codmarca;
                                    command.Parameters.Add("@MODELO", SqlDbType.VarChar).Value = p.value[i].codmodelo;
                                    command.Parameters.Add("@TIPO", SqlDbType.VarChar).Value = p.value[i].codtipo_vehiculo;
                                    command.Parameters.Add("@COLOR", SqlDbType.VarChar).Value = p.value[i].codcolor;
                                    command.Parameters.Add("@TRANSMISION", SqlDbType.VarChar).Value = p.value[i].codtransmision;
                                    command.Parameters.Add("@MOTOR", SqlDbType.VarChar).Value = p.value[i].motor.ToUpper();
                                    command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.value[i].chasis.ToUpper();
                                    command.Parameters.Add("@CONCESIONARIO", SqlDbType.VarChar).Value = p.value[i].ruc_concesionaria;
                                    command.Parameters.Add("@TIPOCOMBUSTIBLE", SqlDbType.VarChar).Value = p.value[i].codtipo_combustible;
                                    command.Parameters.Add("@TIPOCABINA", SqlDbType.VarChar).Value = p.value[i].codtipo_cabina;
                                    command.Parameters.Add("@TIPOCILINDRAJE", SqlDbType.VarChar).Value = p.value[i].codtipo_cilindraje;
                                    command.Parameters.Add("@TIPOTRACCION", SqlDbType.VarChar).Value = p.value[i].codtipo_traccion;
                                    command.Parameters.Add("@VERSION", SqlDbType.VarChar).Value = p.value[i].codversion;
                                    command.Parameters.Add("@ANIO_FABRICA", SqlDbType.Int).Value = p.value[i].anio_fabrica;
                                    command.Parameters.Add("@FECHA", SqlDbType.VarChar).Value = p.value[i].fecha;
                                    command.Parameters.Add("@AIRE_ACONDICIONADO", SqlDbType.VarChar).Value = p.value[i].aire_acondicionado.ToUpper();
                                    command.Parameters.Add("@NUMERO_PUERTAS", SqlDbType.Int).Value = p.value[i].numero_puertas;
                                    command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                                    command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                                    command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = p.name;
                                    command.Parameters.Add("@EJECUTIVA_SOLICITA", SqlDbType.VarChar).Value = p.value[i].ejecutiva;
                                    command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                                    command.Parameters.Add("@FECHA_INSTALACION", SqlDbType.DateTime).Value = p.value[i].fecha_instalacion;
                                    command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.BigInt).Value = p.value[i].negocio;
                                    command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.value[i].codprovincia;
                                    command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.value[i].codciudad;
                                    command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.value[i].codagencia;
                                    command.Parameters.Add("@LUGAR_INSTALACION", SqlDbType.VarChar).Value = p.value[i].lugar_instalacion.ToUpper();
                                    command.Parameters.Add("@PLACA", SqlDbType.VarChar).Value = p.value[i].placa.ToUpper();
                                    command.Parameters.Add("@FINANCIERA", SqlDbType.VarChar).Value = p.value[i].ruc_financiera;
                                    command.Parameters.Add("@ASEGURADORA", SqlDbType.VarChar).Value = p.value[i].ruc_aseguradora;
                                    command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.value[i].contacto;
                                    command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                                    command.ExecuteNonQuery();
                                    p.value[i].valido = "Procesado";
                                }
                            }                         
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                            p.value[indice].mensaje_error = resultado;
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarDesinstalarMail(LecturaDatosDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            int indice = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_desinstalacion_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            p.lote = System.Convert.ToString(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            for (int i = 0; i < p.value.Count; i++)
                            {
                                if (p.value[i].guardar == "S")
                                {
                                    command.Parameters.Clear();
                                    indice = i;
                                    command.Parameters.Add("@NEGOCIO_ID", SqlDbType.VarChar).Value = p.value[i].negocio;
                                    command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.value[i].chasis;
                                    command.Parameters.Add("@VENDEDOR", SqlDbType.VarChar).Value = p.value[i].vendedor;
                                    command.Parameters.Add("@CODIGO_AGENCIA", SqlDbType.VarChar).Value = p.value[i].codagencia;
                                    command.Parameters.Add("@ID_CLIENTE", SqlDbType.VarChar).Value = p.value[i].cliente_id;
                                    command.Parameters.Add("@NOMBRECLIENTE", SqlDbType.VarChar).Value = p.value[i].cliente_nombre.ToUpper();
                                    command.Parameters.Add("@TELEFONO1", SqlDbType.VarChar).Value = p.value[i].telefono1;
                                    command.Parameters.Add("@TELEFONO2", SqlDbType.VarChar).Value = p.value[i].telefono2;
                                    command.Parameters.Add("@COMENTARIO", SqlDbType.VarChar).Value = p.value[i].observacion.ToUpper();
                                    command.Parameters.Add("@MOTIVO", SqlDbType.VarChar).Value = p.value[i].motivo;
                                    command.Parameters.Add("@EJECUTIVA", SqlDbType.VarChar).Value = p.value[i].ejecutiva;
                                    command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.value[i].ruc_concesionaria;
                                    command.Parameters.Add("@CONCESIONARIA", SqlDbType.VarChar).Value = p.value[i].concesionaria;
                                    command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.value[i].agencia;
                                    command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                                    command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.value[i].codprovincia;
                                    command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.value[i].codciudad;
                                    command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.value[i].contacto;
                                    command.Parameters.Add("@LUGAR", SqlDbType.VarChar).Value = p.value[i].lugar;
                                    command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                                    command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                                    command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = p.name;
                                    command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                                    command.ExecuteNonQuery();
                                    p.value[i].valido = "Procesado";
                                }
                            }

                            transaccion.Commit();
                            //connection.Close();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                            p.value[indice].mensaje_error = resultado;
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarVentaMail(LecturaDatosDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            int indice = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_mav_interfaz_cliente_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            p.lote = System.Convert.ToString(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            for (int i = 0; i < p.value.Count; i++)
                            {
                                if (p.value[i].guardar == "S")
                                {
                                    indice = i;
                                    command.Parameters.Clear();
                                    command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = p.value[i].negocio;
                                    command.Parameters.Add("@NUMERO_IDENTIFICACION", SqlDbType.VarChar).Value = p.value[i].numero_identificacion;
                                    command.Parameters.Add("@APELLIDO_PATERNO", SqlDbType.VarChar).Value = p.value[i].apellido_paterno.ToUpper();
                                    command.Parameters.Add("@APELLIDO_MATERNO", SqlDbType.VarChar).Value = p.value[i].apellido_materno.ToUpper();
                                    command.Parameters.Add("@PRIMER_NOMBRE", SqlDbType.VarChar).Value = p.value[i].primer_nombre.ToUpper();
                                    command.Parameters.Add("@SEGUNDO_NOMBRE", SqlDbType.VarChar).Value = p.value[i].segundo_nombre.ToUpper();
                                    command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.value[i].ciudad.ToUpper();
                                    command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.value[i].chasis.ToUpper();
                                    command.Parameters.Add("@DIRECCION", SqlDbType.VarChar).Value = p.value[i].direccion_cliente.ToUpper();
                                    command.Parameters.Add("@TELEFONO_DOMICILIO", SqlDbType.VarChar).Value = p.value[i].telefono_cliente;
                                    command.Parameters.Add("@TELEFONO_CELULAR", SqlDbType.VarChar).Value = p.value[i].celular_cliente;
                                    command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.value[i].ruc_concesionaria;
                                    command.Parameters.Add("@DIRECCION_EMAIL", SqlDbType.VarChar).Value = p.value[i].direccion_email.ToUpper();
                                    command.Parameters.Add("@FECHA_DOCUMENTO", SqlDbType.VarChar).Value = p.value[i].fecha_factura;
                                    command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                                    command.Parameters.Add("@PROVINCIA_ID", SqlDbType.VarChar).Value = p.value[i].codprovincia;
                                    command.Parameters.Add("@TIPO_IDENTIFICACION", SqlDbType.VarChar).Value = p.value[i].codtipo_identificacion;
                                    command.Parameters.Add("@CODIGO_SUCURSAL", SqlDbType.VarChar).Value = p.value[i].codagencia;
                                    command.Parameters.Add("@CODIGO_EJECUTIVA", SqlDbType.VarChar).Value = p.value[i].ejecutiva;
                                    command.Parameters.Add("@CIUDAD_ID", SqlDbType.VarChar).Value = p.value[i].codciudad;
                                    command.Parameters.Add("@TIPO_CLIENTE", SqlDbType.VarChar).Value = p.value[i].codtipo_cliente;
                                    command.Parameters.Add("@PLAZO_DOCUMENTO", SqlDbType.VarChar).Value = p.value[i].plazo;
                                    command.Parameters.Add("@SUBSIDIO_CANAL", SqlDbType.VarChar).Value = p.value[i].subsidio;
                                    command.Parameters.Add("@RUC_ASEGURADORA", SqlDbType.VarChar).Value = p.value[i].ruc_aseguradora;
                                    command.Parameters.Add("@VALOR_PRODUCTO", SqlDbType.VarChar).Value = p.value[i].valorproducto;
                                    //command.Parameters.Add("@FACTURA", SqlDbType.VarChar).Value = p.value[i].factura;
                                    //command.Parameters.Add("@TIPO_FACTURA", SqlDbType.VarChar).Value = p.value[i].ventacondispositivo;
                                    //command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.value[i].contacto.ToUpper();
                                    command.Parameters.Add("@RUC_FINANCIERA", SqlDbType.VarChar).Value = p.value[i].ruc_financiera;
                                    command.Parameters.Add("@PLAZO_FINANCIERA", SqlDbType.VarChar).Value = p.value[i].plazo_aseguradora;
                                    command.Parameters.Add("@PLAZO_ASEGURADORA", SqlDbType.VarChar).Value = p.value[i].plazo_financiera;
                                    command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                                    command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                                    command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = p.name;
                                    command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;                                  
                                    command.ExecuteNonQuery();
                                    p.value[i].valido = "Procesado";                                  
                                }
                            }
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                            p.value[indice].mensaje_error= resultado;
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarVentaTDEMail(LecturaDatosDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            int indice = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_tde_interfaz_cliente_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            p.lote = System.Convert.ToString(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            for (int i = 0; i < p.value.Count; i++)
                            {
                                if (p.value[i].guardar == "S")
                                {
                                    indice = i;
                                    command.Parameters.Clear();
                                    //command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = p.value[i].negocio;
                                    command.Parameters.Add("@NUMERO_IDENTIFICACION", SqlDbType.VarChar).Value = p.value[i].numero_identificacion;
                                    command.Parameters.Add("@APELLIDO_PATERNO", SqlDbType.VarChar).Value = p.value[i].apellido_paterno.ToUpper();
                                    command.Parameters.Add("@APELLIDO_MATERNO", SqlDbType.VarChar).Value = p.value[i].apellido_materno.ToUpper();
                                    command.Parameters.Add("@PRIMER_NOMBRE", SqlDbType.VarChar).Value = p.value[i].primer_nombre.ToUpper();
                                    command.Parameters.Add("@SEGUNDO_NOMBRE", SqlDbType.VarChar).Value = p.value[i].segundo_nombre.ToUpper();
                                    command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.value[i].ciudad.ToUpper();
                                    command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.value[i].chasis.ToUpper();
                                    command.Parameters.Add("@DIRECCION", SqlDbType.VarChar).Value = p.value[i].direccion_cliente.ToUpper();
                                    command.Parameters.Add("@TELEFONO_DOMICILIO", SqlDbType.VarChar).Value = p.value[i].telefono_cliente;
                                    command.Parameters.Add("@TELEFONO_CELULAR", SqlDbType.VarChar).Value = p.value[i].celular_cliente;
                                    command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.value[i].ruc_concesionaria;
                                    command.Parameters.Add("@DIRECCION_EMAIL", SqlDbType.VarChar).Value = p.value[i].direccion_email.ToUpper();
                                    command.Parameters.Add("@FECHA_DOCUMENTO", SqlDbType.VarChar).Value = p.value[i].fecha_factura;
                                    command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                                    command.Parameters.Add("@PROVINCIA_ID", SqlDbType.VarChar).Value = p.value[i].codprovincia;
                                    command.Parameters.Add("@TIPO_IDENTIFICACION", SqlDbType.VarChar).Value = p.value[i].codtipo_identificacion;
                                    command.Parameters.Add("@CODIGO_SUCURSAL", SqlDbType.VarChar).Value = p.value[i].codagencia;
                                    command.Parameters.Add("@CODIGO_EJECUTIVA", SqlDbType.VarChar).Value = p.value[i].ejecutiva;
                                    command.Parameters.Add("@CIUDAD_ID", SqlDbType.VarChar).Value = p.value[i].codciudad;
                                    //command.Parameters.Add("@TIPO_CLIENTE", SqlDbType.VarChar).Value = p.value[i].codtipo_cliente;
                                    //command.Parameters.Add("@PLAZO_DOCUMENTO", SqlDbType.VarChar).Value = p.value[i].plazo;
                                    //command.Parameters.Add("@SUBSIDIO_CANAL", SqlDbType.VarChar).Value = p.value[i].subsidio;
                                    command.Parameters.Add("@RUC_ASEGURADORA", SqlDbType.VarChar).Value = p.value[i].ruc_aseguradora;
                                    //command.Parameters.Add("@VALOR_PRODUCTO", SqlDbType.VarChar).Value = p.value[i].valorproducto;
                                    ////command.Parameters.Add("@FACTURA", SqlDbType.VarChar).Value = p.value[i].factura;
                                    ////command.Parameters.Add("@TIPO_FACTURA", SqlDbType.VarChar).Value = p.value[i].ventacondispositivo;
                                    ////command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.value[i].contacto.ToUpper();
                                    command.Parameters.Add("@RUC_FINANCIERA", SqlDbType.VarChar).Value = p.value[i].ruc_financiera;
                                    command.Parameters.Add("@PLAZO_FINANCIERA", SqlDbType.VarChar).Value = p.value[i].plazo_aseguradora;
                                    command.Parameters.Add("@PLAZO_ASEGURADORA", SqlDbType.VarChar).Value = p.value[i].plazo_financiera;
                                    command.Parameters.Add("@ORDEN_INSTALACION", SqlDbType.VarChar).Value = p.value[i].ordenInstalacion;
                                    command.Parameters.Add("@EJECUTIVO_ID", SqlDbType.VarChar).Value = p.value[i].idExterno;
                                    command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                                    command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                                    command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = p.name;
                                    command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                                    command.ExecuteNonQuery();
                                    p.value[i].valido = "Procesado";
                                }
                            }
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                            p.value[indice].mensaje_error = resultado;
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarVehiculoTDEMail(LecturaDatosDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            int indice = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_tde_interfaz_instalacion_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            p.lote = System.Convert.ToString(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            for (int i = 0; i < p.value.Count; i++)
                            {
                                if (p.value[i].guardar == "S")
                                {
                                    indice = i;
                                    command.Parameters.Clear();
                                    command.Parameters.Add("@MARCA", SqlDbType.VarChar).Value = p.value[i].marca;
                                    command.Parameters.Add("@MODELO", SqlDbType.VarChar).Value = p.value[i].modelo;
                                    command.Parameters.Add("@TIPO", SqlDbType.VarChar).Value = p.value[i].tipo_vehiculo;
                                    command.Parameters.Add("@COLOR", SqlDbType.VarChar).Value = p.value[i].color;
                                    command.Parameters.Add("@TRANSMISION", SqlDbType.VarChar).Value = p.value[i].transmision;
                                    command.Parameters.Add("@MOTOR", SqlDbType.VarChar).Value = p.value[i].motor.ToUpper();
                                    command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.value[i].chasis.ToUpper();
                                    command.Parameters.Add("@CONCESIONARIO", SqlDbType.VarChar).Value = p.value[i].ruc_concesionaria;
                                    command.Parameters.Add("@TIPOCOMBUSTIBLE", SqlDbType.VarChar).Value = p.value[i].tipo_combustible;
                                    command.Parameters.Add("@TIPOCABINA", SqlDbType.VarChar).Value = p.value[i].tipo_cabina;
                                    command.Parameters.Add("@TIPOCILINDRAJE", SqlDbType.VarChar).Value = p.value[i].tipo_cilindraje;
                                    command.Parameters.Add("@TIPOTRACCION", SqlDbType.VarChar).Value = p.value[i].tipo_traccion;
                                    command.Parameters.Add("@VERSION", SqlDbType.VarChar).Value = p.value[i].version;
                                    command.Parameters.Add("@ANIO_FABRICA", SqlDbType.Int).Value = p.value[i].anio_fabrica;
                                    command.Parameters.Add("@FECHA", SqlDbType.VarChar).Value = p.value[i].fecha;
                                    command.Parameters.Add("@AIRE_ACONDICIONADO", SqlDbType.VarChar).Value = p.value[i].aire_acondicionado.ToUpper();
                                    command.Parameters.Add("@NUMERO_PUERTAS", SqlDbType.Int).Value = p.value[i].numero_puertas;
                                    command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                                    command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                                    command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = p.name;
                                    command.Parameters.Add("@EJECUTIVA_SOLICITA", SqlDbType.VarChar).Value = p.value[i].ejecutiva;
                                    command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                                    //command.Parameters.Add("@FECHA_INSTALACION", SqlDbType.DateTime).Value = p.value[i].fecha_instalacion;
                                    //command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.BigInt).Value = p.value[i].negocio;
                                    //command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.value[i].codprovincia;
                                    //command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.value[i].codciudad;
                                    //command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.value[i].codagencia;
                                    //command.Parameters.Add("@LUGAR_INSTALACION", SqlDbType.VarChar).Value = p.value[i].lugar_instalacion.ToUpper();
                                    //command.Parameters.Add("@PLACA", SqlDbType.VarChar).Value = p.value[i].placa.ToUpper();
                                    //command.Parameters.Add("@FINANCIERA", SqlDbType.VarChar).Value = p.value[i].ruc_financiera;
                                    //command.Parameters.Add("@ASEGURADORA", SqlDbType.VarChar).Value = p.value[i].ruc_aseguradora;
                                    //command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.value[i].contacto;
                                    command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                                    command.ExecuteNonQuery();
                                    p.value[i].valido = "Procesado";
                                }
                            }
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                            p.value[indice].mensaje_error = resultado;
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarDesinstalarTDEMail(LecturaDatosDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            int indice = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_tde_interfaz_desinstalacion_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            p.lote = System.Convert.ToString(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            for (int i = 0; i < p.value.Count; i++)
                            {
                                if (p.value[i].guardar == "S")
                                {
                                    indice = i;
                                    command.Parameters.Clear();
                                    //command.Parameters.Add("@NEGOCIO_ID", SqlDbType.VarChar).Value = p.value[i].negocio;
                                    command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.value[i].chasis;
                                    command.Parameters.Add("@VENDEDOR", SqlDbType.VarChar).Value = p.value[i].vendedor;
                                    command.Parameters.Add("@CODIGO_AGENCIA", SqlDbType.VarChar).Value = p.value[i].codagencia;
                                    command.Parameters.Add("@ID_CLIENTE", SqlDbType.VarChar).Value = p.value[i].cliente_id;
                                    command.Parameters.Add("@NOMBRECLIENTE", SqlDbType.VarChar).Value = p.value[i].cliente_nombre.ToUpper();
                                    command.Parameters.Add("@TELEFONO1", SqlDbType.VarChar).Value = p.value[i].telefono1;
                                    command.Parameters.Add("@TELEFONO2", SqlDbType.VarChar).Value = p.value[i].telefono2;
                                    command.Parameters.Add("@COMENTARIO", SqlDbType.VarChar).Value = p.value[i].observacion.ToUpper();
                                    command.Parameters.Add("@MOTIVO", SqlDbType.VarChar).Value = p.value[i].motivo;
                                    command.Parameters.Add("@EJECUTIVA", SqlDbType.VarChar).Value = p.value[i].ejecutiva;
                                    command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.value[i].ruc_concesionaria;
                                    command.Parameters.Add("@CONCESIONARIA", SqlDbType.VarChar).Value = p.value[i].concesionaria;
                                    command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.value[i].agencia;
                                    command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                                    //command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.value[i].codprovincia;
                                    //command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.value[i].codciudad;
                                    //command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.value[i].contacto;
                                    //command.Parameters.Add("@LUGAR", SqlDbType.VarChar).Value = p.value[i].lugar;
                                    command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                                    command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                                    command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = p.name;
                                    command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                                    command.ExecuteNonQuery();
                                    p.value[i].valido = "Procesado";
                                }
                            }
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                            p.value[indice].mensaje_error = resultado;
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static DataSet ConsultaCiudadProvincia(string ciudad, string identificacion, string ruc_concesionaria, string ejecutiva, string ruc_aseguradora, string chasis, string negocio)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_mav_interfaz_cliente_manual", connection))
                    {
                        connection.Open();
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = ciudad;
                        command.Parameters.Add("@NUMERO_IDENTIFICACION", SqlDbType.VarChar).Value = identificacion;
                        command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = ruc_concesionaria;
                        command.Parameters.Add("@CODIGO_EJECUTIVA", SqlDbType.VarChar).Value = ejecutiva;
                        command.Parameters.Add("@RUC_ASEGURADORA", SqlDbType.VarChar).Value = ruc_aseguradora;
                        command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                        command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = chasis;
                        command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = negocio;
                        var result = command.ExecuteReader();
                        ds.Load(result, LoadOption.OverwriteChanges, "Table");
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public static DataSet ConsultaTDECiudadProvincia(string ciudad, string identificacion, string ruc_concesionaria, string ejecutiva, string chasis, string negocio)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_tde_interfaz_cliente_manual", connection))
                    {
                        connection.Open();
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = ciudad;
                        command.Parameters.Add("@NUMERO_IDENTIFICACION", SqlDbType.VarChar).Value = identificacion;
                        command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = ruc_concesionaria;
                        command.Parameters.Add("@CODIGO_EJECUTIVA", SqlDbType.VarChar).Value = ejecutiva;
                        command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                        command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = chasis;
                        //command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = negocio;
                        var result = command.ExecuteReader();
                        ds.Load(result, LoadOption.OverwriteChanges, "Table");
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public static DataSet ValidacionVehiculo(string marca, string modelo, string tipo, string color, string transmision, string motor, string chasis, string concesionaria, string combustible, string cabina, string cilindraje, string traccion, string version)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_tde_interfaz_instalacion_manual", connection))
                    {
                        connection.Open();
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@MARCA", SqlDbType.VarChar).Value = marca;
                        command.Parameters.Add("@MODELO", SqlDbType.VarChar).Value = modelo;
                        command.Parameters.Add("@TIPO", SqlDbType.VarChar).Value = tipo;
                        command.Parameters.Add("@COLOR", SqlDbType.VarChar).Value = color;
                        command.Parameters.Add("@TRANSMISION", SqlDbType.VarChar).Value = transmision;
                        command.Parameters.Add("@MOTOR", SqlDbType.VarChar).Value = motor;
                        command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = chasis;
                        command.Parameters.Add("@CONCESIONARIO", SqlDbType.VarChar).Value = concesionaria;
                        command.Parameters.Add("@TIPOCOMBUSTIBLE", SqlDbType.VarChar).Value = combustible;
                        command.Parameters.Add("@TIPOCABINA", SqlDbType.VarChar).Value = cabina;
                        command.Parameters.Add("@TIPOCILINDRAJE", SqlDbType.VarChar).Value = cilindraje;
                        command.Parameters.Add("@TIPOTRACCION", SqlDbType.VarChar).Value = traccion;
                        command.Parameters.Add("@VERSION", SqlDbType.VarChar).Value = version;
                        command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                        //command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = negocio;
                        var result = command.ExecuteReader();
                        ds.Load(result, LoadOption.OverwriteChanges, "Table");
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public static DataSet ValidacionDesinstalacion(string agencia, string concesionaria, string ejecutiva, string chasis, string motivo)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_tde_interfaz_desinstalacion_manual", connection))
                    {
                        connection.Open();
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = agencia;
                        command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = concesionaria;
                        command.Parameters.Add("@EJECUTIVA", SqlDbType.VarChar).Value = ejecutiva;
                        command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = chasis;
                        command.Parameters.Add("@MOTIVO", SqlDbType.VarChar).Value = motivo;                      
                        command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                        //command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = negocio;
                        var result = command.ExecuteReader();
                        ds.Load(result, LoadOption.OverwriteChanges, "Table");
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public static string ActivarChasis(ActivarUnidadDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_NEGOCIO_CONVENIO_GENERAL", connection))
                    {
                        try
                        {
                           // Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.VarChar).Value = p.negocioid;
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                            command.Parameters.Add("@TIPO_REGISTRO", SqlDbType.VarChar).Value = "INS";
                            command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.agencia;
                            command.ExecuteNonQuery();
                            transaccion.Commit();
                            //connection.Close();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string DesinstalarVehiculoLatam(DesinstalarDTO p, string nombreconcesionario, string motivo)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_desinstalacion_latam", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            command.Parameters.Add("@NEGOCIO_ID", SqlDbType.VarChar).Value = p.negocioid;
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                            command.Parameters.Add("@VENDEDOR", SqlDbType.VarChar).Value = p.vendedor;
                            command.Parameters.Add("@CODIGO_AGENCIA", SqlDbType.VarChar).Value = p.codigoAgencia;
                            command.Parameters.Add("@ID_CLIENTE", SqlDbType.VarChar).Value = p.clienteId;
                            command.Parameters.Add("@NOMBRECLIENTE", SqlDbType.VarChar).Value = p.clienteNombre.ToUpper();
                            command.Parameters.Add("@TELEFONO1", SqlDbType.VarChar).Value = p.telefono;
                            command.Parameters.Add("@TELEFONO2", SqlDbType.VarChar).Value = p.telefono;
                            command.Parameters.Add("@COMENTARIO", SqlDbType.VarChar).Value = p.observacion.ToUpper();
                            command.Parameters.Add("@MOTIVO", SqlDbType.VarChar).Value = motivo;
                            command.Parameters.Add("@EJECUTIVA", SqlDbType.VarChar).Value = p.ejecutiva;
                            command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.concesionario;
                            command.Parameters.Add("@CONCESIONARIA", SqlDbType.VarChar).Value = nombreconcesionario.ToUpper();
                            command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.agencia;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.provincia;
                            command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.ciudad;
                            command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto.ToUpper();
                            command.Parameters.Add("@LUGAR", SqlDbType.VarChar).Value = p.lugar;
                            command.Parameters.Add("@PRODUCTO", SqlDbType.VarChar).Value = p.producto;
                            command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                            command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                            command.ExecuteNonQuery();
                            transaccion.Commit();
                            //connection.Close();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string DesinstalarNuevoLatam(DesintalarConvenioDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_desinstalacion_latam", connection))
                    {
                        try
                        {
                          // Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            //detalle
                            command.Parameters.Add("@NEGOCIO_ID", SqlDbType.VarChar).Value = p.negocioId;
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                            command.Parameters.Add("@LOTE", SqlDbType.Int).Value = p.loteId;
                            command.Parameters.Add("@OPERACION", SqlDbType.VarChar).Value = p.operacion;
                            command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@PROCESADO", SqlDbType.VarChar).Value = "N";
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                            command.Parameters.Add("@UBICACION", SqlDbType.VarChar).Value = p.ubicacion;
                            command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto;
                            command.Parameters.Add("@FECHA_TURNO", SqlDbType.VarChar).Value = p.fechaturno;
                            command.Parameters.Add("@LUGAR_TURNO", SqlDbType.VarChar).Value = p.lugarturno.ToUpper();
                            command.ExecuteNonQuery();
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string DesinstalarVehiculo(DesinstalarDTO p, string nombreconcesionario, string motivo)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_desinstalacion_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            command.Parameters.Add("@NEGOCIO_ID", SqlDbType.VarChar).Value = p.negocioid;
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis;
                            command.Parameters.Add("@VENDEDOR", SqlDbType.VarChar).Value = p.vendedor;
                            command.Parameters.Add("@CODIGO_AGENCIA", SqlDbType.VarChar).Value = p.codigoAgencia;
                            command.Parameters.Add("@ID_CLIENTE", SqlDbType.VarChar).Value = p.clienteId;
                            command.Parameters.Add("@NOMBRECLIENTE", SqlDbType.VarChar).Value = p.clienteNombre.ToUpper();
                            command.Parameters.Add("@TELEFONO1", SqlDbType.VarChar).Value = p.telefono;
                            command.Parameters.Add("@TELEFONO2", SqlDbType.VarChar).Value = p.telefono;
                            command.Parameters.Add("@COMENTARIO", SqlDbType.VarChar).Value = p.observacion.ToUpper();
                            command.Parameters.Add("@MOTIVO", SqlDbType.VarChar).Value = motivo;
                            command.Parameters.Add("@EJECUTIVA", SqlDbType.VarChar).Value = p.ejecutiva;
                            command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.concesionario;
                            command.Parameters.Add("@CONCESIONARIA", SqlDbType.VarChar).Value = nombreconcesionario.ToUpper();
                            command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.agencia;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.provincia;
                            command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.ciudad;
                            command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto;
                            command.Parameters.Add("@LUGAR", SqlDbType.VarChar).Value = p.lugar;
                            command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                            command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                            command.ExecuteNonQuery();
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarVentaLatam(RegistraVentaDTO p, string datCiudad)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_cliente_latam", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            command.Parameters.Add("@NEGOCIO_ID", SqlDbType.VarChar).Value = p.negocioid;
                            command.Parameters.Add("@NUMERO_IDENTIFICACION", SqlDbType.VarChar).Value = p.identificacion;
                            command.Parameters.Add("@APELLIDO_PATERNO", SqlDbType.VarChar).Value = p.apellidoPaterno.ToUpper();
                            command.Parameters.Add("@APELLIDO_MATERNO", SqlDbType.VarChar).Value = p.apellidoMaterno.ToUpper();
                            command.Parameters.Add("@PRIMER_NOMBRE", SqlDbType.VarChar).Value = p.primerNombre.ToUpper();
                            command.Parameters.Add("@SEGUNDO_NOMBRE", SqlDbType.VarChar).Value = p.segundoNombre.ToUpper();
                            command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.ciudad.ToUpper();
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                            command.Parameters.Add("@DIRECCION", SqlDbType.VarChar).Value = p.direccion.ToUpper();
                            command.Parameters.Add("@TELEFONO_DOMICILIO", SqlDbType.VarChar).Value = p.telefono;
                            command.Parameters.Add("@TELEFONO_CELULAR", SqlDbType.VarChar).Value = p.celular;
                            command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.concesionario;
                            command.Parameters.Add("@DIRECCION_EMAIL", SqlDbType.VarChar).Value = p.email.ToUpper();
                            command.Parameters.Add("@FECHA_DOCUMENTO", SqlDbType.VarChar).Value = p.fechafactura;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters.Add("@PROVINCIA_ID", SqlDbType.VarChar).Value = p.provincia;
                            command.Parameters.Add("@TIPO_IDENTIFICACION", SqlDbType.VarChar).Value = p.tipoIdentificacion;
                            command.Parameters.Add("@CODIGO_SUCURSAL", SqlDbType.VarChar).Value = p.agencia;
                            command.Parameters.Add("@CODIGO_EJECUTIVA", SqlDbType.VarChar).Value = p.ejecutiva;
                            command.Parameters.Add("@CIUDAD_ID", SqlDbType.VarChar).Value = datCiudad;
                            command.Parameters.Add("@TIPO_CLIENTE", SqlDbType.VarChar).Value = p.tipoCliente;
                            command.Parameters.Add("@PLAZO_DOCUMENTO", SqlDbType.VarChar).Value = p.plazo;
                            command.Parameters.Add("@SUBSIDIO_CANAL", SqlDbType.VarChar).Value = p.subsidio;
                            command.Parameters.Add("@RUC_ASEGURADORA", SqlDbType.VarChar).Value = p.aseguradora;
                            command.Parameters.Add("@VALOR_PRODUCTO", SqlDbType.VarChar).Value = p.valorproducto;
                            command.Parameters.Add("@FACTURA", SqlDbType.VarChar).Value = p.factura;
                            command.Parameters.Add("@TIPO_FACTURA", SqlDbType.VarChar).Value = p.ventacondispositivo.ToUpper();
                            command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto.ToUpper();
                            command.Parameters.Add("@RUC_FINANCIERA", SqlDbType.VarChar).Value = p.financiera;
                            command.Parameters.Add("@PLAZO_FINANCIERA", SqlDbType.VarChar).Value = p.plazoaseguradora;
                            command.Parameters.Add("@PLAZO_ASEGURADORA", SqlDbType.VarChar).Value = p.plazofinanciera;
                            command.Parameters.Add("@OPERACION", SqlDbType.VarChar).Value = p.operacion;
                            command.Parameters.Add("@LUGAR_INSTALACION", SqlDbType.VarChar).Value = p.localizacion.ToUpper();
                            command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                            command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                            command.ExecuteNonQuery();
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarVenta(RegistraVentaDTO p, string datCiudad)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_cliente_manual", connection))
                    {
                        try
                        {
                            Int32 loteId = 0;
                            connection.Open();
                            transaccion = connection.BeginTransaction();
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            command.Parameters.Add("@NEGOCIO_ID", SqlDbType.VarChar).Value = p.negocioid;
                            command.Parameters.Add("@NUMERO_IDENTIFICACION", SqlDbType.VarChar).Value = p.identificacion;
                            command.Parameters.Add("@APELLIDO_PATERNO", SqlDbType.VarChar).Value = p.apellidoPaterno.ToUpper();
                            command.Parameters.Add("@APELLIDO_MATERNO", SqlDbType.VarChar).Value = p.apellidoMaterno.ToUpper();
                            command.Parameters.Add("@PRIMER_NOMBRE", SqlDbType.VarChar).Value = p.primerNombre.ToUpper();
                            command.Parameters.Add("@SEGUNDO_NOMBRE", SqlDbType.VarChar).Value = p.segundoNombre.ToUpper();
                            command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.ciudad.ToUpper();
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                            command.Parameters.Add("@DIRECCION", SqlDbType.VarChar).Value = p.direccion.ToUpper();
                            command.Parameters.Add("@TELEFONO_DOMICILIO", SqlDbType.VarChar).Value = p.telefono;
                            command.Parameters.Add("@TELEFONO_CELULAR", SqlDbType.VarChar).Value = p.celular;
                            command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.concesionario;
                            command.Parameters.Add("@DIRECCION_EMAIL", SqlDbType.VarChar).Value = p.email.ToUpper();
                            command.Parameters.Add("@FECHA_DOCUMENTO", SqlDbType.VarChar).Value = p.fechafactura;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters.Add("@PROVINCIA_ID", SqlDbType.VarChar).Value = p.provincia;
                            command.Parameters.Add("@TIPO_IDENTIFICACION", SqlDbType.VarChar).Value = p.tipoIdentificacion;
                            command.Parameters.Add("@CODIGO_SUCURSAL", SqlDbType.VarChar).Value = p.agencia;
                            command.Parameters.Add("@CODIGO_EJECUTIVA", SqlDbType.VarChar).Value = p.ejecutiva;
                            command.Parameters.Add("@CIUDAD_ID", SqlDbType.VarChar).Value = datCiudad;
                            command.Parameters.Add("@TIPO_CLIENTE", SqlDbType.VarChar).Value = p.tipoCliente;
                            command.Parameters.Add("@PLAZO_DOCUMENTO", SqlDbType.VarChar).Value = p.plazo;
                            command.Parameters.Add("@SUBSIDIO_CANAL", SqlDbType.VarChar).Value = p.subsidio;
                            command.Parameters.Add("@RUC_ASEGURADORA", SqlDbType.VarChar).Value = p.aseguradora;
                            command.Parameters.Add("@VALOR_PRODUCTO", SqlDbType.VarChar).Value = p.valorproducto;
                            command.Parameters.Add("@FACTURA", SqlDbType.VarChar).Value = p.factura;
                            command.Parameters.Add("@TIPO_FACTURA", SqlDbType.VarChar).Value = p.ventacondispositivo;
                            command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto.ToUpper();
                            command.Parameters.Add("@RUC_FINANCIERA", SqlDbType.VarChar).Value = p.financiera;
                            command.Parameters.Add("@PLAZO_FINANCIERA", SqlDbType.VarChar).Value = p.plazoaseguradora;
                            command.Parameters.Add("@PLAZO_ASEGURADORA", SqlDbType.VarChar).Value = p.plazofinanciera;
                            command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                            command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                            command.ExecuteNonQuery();
                            transaccion.Commit();
                            resultado = "OK";
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            connection.Close();
                            connection.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        public static string GuardarVentaDirecta(VentaDirectaDTO p)
        {
            var MyConfig = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string cadena = MyConfig.GetValue<string>("ConnectionStrings:SQL");
            SqlTransaction transaccion = null;
            string resultado = "";
            Boolean bandera = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena))
                {
                    connection.Open();
                    transaccion = connection.BeginTransaction();
                    Int32 loteId = 0;
                    using (SqlCommand command = new SqlCommand("dbo.sp_negocio_interfaz_instalacion_manual", connection))
                    {
                        try
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Transaction = transaccion;
                            command.Parameters.Clear();
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 2;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                            command.ExecuteNonQuery();
                            loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                            command.Parameters.Clear();
                            //detalle
                            command.Parameters.Add("@MARCA", SqlDbType.VarChar).Value = p.marca;
                            command.Parameters.Add("@MODELO", SqlDbType.VarChar).Value = p.modelo;
                            command.Parameters.Add("@TIPO", SqlDbType.VarChar).Value = p.tipo;
                            command.Parameters.Add("@COLOR", SqlDbType.VarChar).Value = p.color;
                            command.Parameters.Add("@TRANSMISION", SqlDbType.VarChar).Value = p.transmision;
                            command.Parameters.Add("@MOTOR", SqlDbType.VarChar).Value = p.motor.ToUpper();
                            command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                            command.Parameters.Add("@CONCESIONARIO", SqlDbType.VarChar).Value = p.concesionario;
                            command.Parameters.Add("@TIPOCOMBUSTIBLE", SqlDbType.VarChar).Value = p.tipoCombustible;
                            command.Parameters.Add("@TIPOCABINA", SqlDbType.VarChar).Value = p.tipoCabina;
                            command.Parameters.Add("@TIPOCILINDRAJE", SqlDbType.VarChar).Value = p.tipoCilindraje;
                            command.Parameters.Add("@TIPOTRACCION", SqlDbType.VarChar).Value = p.tipoTraccion;
                            command.Parameters.Add("@VERSION", SqlDbType.VarChar).Value = p.version;
                            command.Parameters.Add("@ANIO_FABRICA", SqlDbType.Int).Value = p.aniofabrica;
                            command.Parameters.Add("@FECHA", SqlDbType.VarChar).Value = p.fecha;
                            command.Parameters.Add("@AIRE_ACONDICIONADO", SqlDbType.VarChar).Value = p.aireAcondicionado.ToUpper();
                            command.Parameters.Add("@NUMERO_PUERTAS", SqlDbType.Int).Value = p.numeroPuertas;
                            command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                            command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                            command.Parameters.Add("@EJECUTIVA_SOLICITA", SqlDbType.VarChar).Value = p.ejecutiva;
                            command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                            command.Parameters.Add("@FECHA_INSTALACION", SqlDbType.DateTime).Value = p.fecha;
                            command.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.BigInt).Value = p.negocioId;
                            command.Parameters.Add("@PROVINCIA", SqlDbType.VarChar).Value = p.provincia;
                            command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.ciudad;
                            command.Parameters.Add("@AGENCIA", SqlDbType.VarChar).Value = p.agencia;
                            command.Parameters.Add("@LUGAR_INSTALACION", SqlDbType.VarChar).Value = p.localizacion.ToUpper();
                            command.Parameters.Add("@PLACA", SqlDbType.VarChar).Value = p.placa.ToUpper();
                            command.Parameters.Add("@FINANCIERA", SqlDbType.VarChar).Value = p.financiera;
                            command.Parameters.Add("@ASEGURADORA", SqlDbType.VarChar).Value = p.aseguradora;
                            command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto;
                            command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                            command.ExecuteNonQuery();
                            //transaccion.Commit();
                            //connection.Close();
                            //resultado = "OK";
                            bandera = true;
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            resultado = ex.Message.ToString();
                        }
                        finally
                        {
                            //connection.Close();
                            //connection.Dispose();
                        }
                    }
                    loteId = 0;
                    if (bandera)
                    {
                        using (SqlCommand command = new SqlCommand("dbo.sp_negocio_cliente_manual", connection))
                        {
                            try
                            {
                                //Int32 loteId = 0;
                                // connection.Open();
                                //transaccion = connection.BeginTransaction();
                                command.CommandType = CommandType.StoredProcedure;
                                command.Transaction = transaccion;
                                command.Parameters.Clear();
                                command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 3;
                                command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                                command.Parameters["@SECUENCIAL_LOTE"].Direction = ParameterDirection.Output;
                                command.ExecuteNonQuery();
                                loteId = System.Convert.ToInt32(command.Parameters["@SECUENCIAL_LOTE"].Value);
                                command.Parameters.Clear();
                                //detalle
                                command.Parameters.Add("@NEGOCIO_ID", SqlDbType.VarChar).Value = p.negocioId;
                                command.Parameters.Add("@NUMERO_IDENTIFICACION", SqlDbType.VarChar).Value = p.identificacion;
                                command.Parameters.Add("@APELLIDO_PATERNO", SqlDbType.VarChar).Value = p.apellidoPaterno.ToUpper();
                                command.Parameters.Add("@APELLIDO_MATERNO", SqlDbType.VarChar).Value = p.apellidoMaterno.ToUpper();
                                command.Parameters.Add("@PRIMER_NOMBRE", SqlDbType.VarChar).Value = p.primerNombre.ToUpper();
                                command.Parameters.Add("@SEGUNDO_NOMBRE", SqlDbType.VarChar).Value = p.segundoNombre.ToUpper();
                                command.Parameters.Add("@CIUDAD", SqlDbType.VarChar).Value = p.ciudad.ToUpper();
                                command.Parameters.Add("@CHASIS", SqlDbType.VarChar).Value = p.chasis.ToUpper();
                                command.Parameters.Add("@DIRECCION", SqlDbType.VarChar).Value = p.direccion.ToUpper();
                                command.Parameters.Add("@TELEFONO_DOMICILIO", SqlDbType.VarChar).Value = p.telefono;
                                command.Parameters.Add("@TELEFONO_CELULAR", SqlDbType.VarChar).Value = p.celular;
                                command.Parameters.Add("@RUC_CONCESIONARIA", SqlDbType.VarChar).Value = p.concesionario;
                                command.Parameters.Add("@DIRECCION_EMAIL", SqlDbType.VarChar).Value = p.email.ToUpper();
                                command.Parameters.Add("@FECHA_DOCUMENTO", SqlDbType.VarChar).Value = p.fechafactura;
                                command.Parameters.Add("@SECUENCIAL_LOTE", SqlDbType.Int).Value = loteId;
                                command.Parameters.Add("@PROVINCIA_ID", SqlDbType.VarChar).Value = p.provincia;
                                command.Parameters.Add("@TIPO_IDENTIFICACION", SqlDbType.VarChar).Value = p.tipoIdentificacion;
                                command.Parameters.Add("@CODIGO_SUCURSAL", SqlDbType.VarChar).Value = p.agencia;
                                command.Parameters.Add("@CODIGO_EJECUTIVA", SqlDbType.VarChar).Value = p.ejecutiva;
                                command.Parameters.Add("@CIUDAD_ID", SqlDbType.VarChar).Value = p.ciudad;
                                command.Parameters.Add("@TIPO_CLIENTE", SqlDbType.VarChar).Value = p.tipoCliente;
                                command.Parameters.Add("@PLAZO_DOCUMENTO", SqlDbType.VarChar).Value = p.plazodocumento;
                                command.Parameters.Add("@SUBSIDIO_CANAL", SqlDbType.VarChar).Value = p.subsidio;
                                command.Parameters.Add("@RUC_ASEGURADORA", SqlDbType.VarChar).Value = p.aseguradora;
                                command.Parameters.Add("@VALOR_PRODUCTO", SqlDbType.VarChar).Value = p.valorproducto;
                                command.Parameters.Add("@FACTURA", SqlDbType.VarChar).Value = p.factura;
                                command.Parameters.Add("@TIPO_FACTURA", SqlDbType.VarChar).Value = p.ventacondispositivo;
                                command.Parameters.Add("@CONTACTO", SqlDbType.VarChar).Value = p.contacto.ToUpper();
                                command.Parameters.Add("@RUC_FINANCIERA", SqlDbType.VarChar).Value = p.financiera;
                                command.Parameters.Add("@PLAZO_FINANCIERA", SqlDbType.VarChar).Value = p.plazoaseguradora;
                                command.Parameters.Add("@PLAZO_ASEGURADORA", SqlDbType.VarChar).Value = p.plazofinanciera;
                                command.Parameters.Add("@VALIDO", SqlDbType.Int).Value = 1;
                                command.Parameters.Add("@MENSAJE", SqlDbType.VarChar).Value = "";
                                command.Parameters.Add("@NOMBRE_ARCHIVO", SqlDbType.VarChar).Value = "";
                                command.Parameters.Add("@PROCESO", SqlDbType.VarChar).Value = 1;
                                command.ExecuteNonQuery();
                                transaccion.Commit();
                                //connection.Close();
                                resultado = "OK";
                            }
                            catch (Exception ex)
                            {
                                transaccion.Rollback();
                                resultado = ex.Message.ToString();
                            }
                            finally
                            {
                                connection.Close();
                                connection.Dispose();
                            }
                        }
                    }
                    else
                    {
                        connection.Close();
                        connection.Dispose();
                    }
                }              
            }
            catch (Exception ex)
            {
                resultado = ex.Message.ToString();
            }
            return resultado;
        }


        //public async Task<UnidadRespDTO> ConsultaChasis(UnidadDTO p)
        //{
        //    SqlConnection sqlConexion = conexion();
        //    SqlCommand Comm = null;
        //    UnidadRespDTO u = null;
        //    try
        //    {
        //        sqlConexion.Open();
        //        Comm = sqlConexion.CreateCommand();
        //        Comm.CommandText = "dbo.sp_negocio_interfaz_instalacion_manual";
        //        Comm.CommandType = CommandType.StoredProcedure;
        //        Comm.Parameters.Add("@DATCHASIS", SqlDbType.VarChar).Value = p.chasis;
        //        Comm.Parameters.Add("@OUTSOURCING_NEGOCIO_ID", SqlDbType.BigInt).Value = p.negocioid;
        //        Comm.Parameters.Add("@PROCESO", SqlDbType.Int).Value = 5;
        //        SqlDataReader reader = await Comm.ExecuteReaderAsync();

        //        if (reader.Read())
        //        {
        //            u = new UnidadRespDTO
        //            {
        //                tipo = reader["TIPO"].ToString(),
        //                chasis = reader["CHASIS"].ToString(),
        //            };

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        log.LogError(ex.ToString());
        //        throw new Exception("Se produjo un error al obtener los datos" + ex.Message);
        //    }
        //    finally
        //    {
        //        Comm.Dispose();
        //        sqlConexion.Close();
        //        sqlConexion.Dispose();
        //    }

        //    return u;

        //}

        //Task<UnidadRespDTO> IConsultar.DameUsuario(UnidadDTO p)
        //{
        //    throw new NotImplementedException();
        //}
    
    
    }
}
