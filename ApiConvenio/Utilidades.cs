using ApiConvenio.Modelo;

using ApiConvenio.DTO;
using ApiConvenio.Modelo;
using System;

namespace ApiConvenio
{
    public static class Utilidades
    {

        public static string Catalogo(string texto, string valorDevolver = "C")
        {
            string resultado = "";
            string[] cadenas = texto.ToString().Split(';');
            switch (valorDevolver)
            {
                case "C":
                    {
                        resultado = cadenas[0];
                        break;
                    }
                case "D":
                    {
                        resultado = cadenas[1];
                        break;
                    }
                default:
                    {
                //        throw new Exception("No existe programada esa función ");
                        break;
                    }
            }
            return resultado;  
        }


        //public static UnidadRespDTO convertirUnidadDTO(this RespuestaDTO u)
        //{
        //    if (u != null)
        //    {
        //        return new UnidadRespDTO
        //        {
        //            chasis = u.chasis,
        //            tipo = u.tipo
        //        };
        //    }

        //    return null;
        //}


        //public static ConsultaDTO convertirDTO(this Consulta p)
        //{
        //    if (p != null)
        //    {
        //        //return new ConsultaDTO
        //        //{
        //        //    Chasis = p.Chasis,
        //        //    //Fecha = p.Fecha,
        //        //    //CodigoVehiculo = p.CodigoVehiculo,
        //        //    EstadoVehiculo = p.EstadoVehiculo,
        //        //    NegocioId = p.NegocioId,

        //        //};
        //    }

        //    return null;
        //}

        //public static ConsultarDTO convertirDatosDTO(this Consulta p)
        //{
        //    if (p != null)
        //    {
        //        //return new ConsultarDTO
        //        //{
        //        //    Chasis = p.Chasis,
        //        //    Fecha = p.Fecha,
        //        //    CodigoVehiculo = p.CodigoVehiculo,
        //        //    EstadoVehiculo = p.EstadoVehiculo,
        //        //    NegocioId = p.NegocioId,

        //        //};
        //    }

        //    return null;
        //}

        //public static ConecelDTO claroDTO(this Claro p)
        //{
        //    if (p != null)
        //    {
        //        return new ConecelDTO
        //        {
        //            OrderType = p.OrderType,
        //            Fecha = p.Fecha,
        //            Estado = p.Estado,
        //            Plan = p.Plan,
        //            NumeroSIM = p.NumeroSIM,
        //            TelefonoSIM = p.TelefonoSIM,
        //            SerieSIM = p.SerieSIM,


        //        };
        //    }

        //    return null;
        //}

        //public static Consulta convertirDatos2DTO(this Consulta p)
        //{
        //    if (p != null)
        //    {
        //        return new Consulta
        //        {
        //            Chasis = p.Chasis,
        //            Fecha = p.Fecha,
        //            CodigoVehiculo = p.CodigoVehiculo,
        //            EstadoVehiculo = p.EstadoVehiculo,
        //            NegocioId = p.NegocioId,

        //        };
        //    }

        //    return null;
        //}


        public static UsuarioDTO convertirDTO(this UsuarioAPI u)
        {
            if (u != null)
            {
                return new UsuarioDTO
                {
                    Token = u.Token,
                    Usuario = u.Usuario,
                    TipoCuenta = u.TipoCuenta
                };
            }
            return null;
        }


    }
}
