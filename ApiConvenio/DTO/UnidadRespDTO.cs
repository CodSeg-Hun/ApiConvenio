using Newtonsoft.Json;
using System;

namespace ApiConvenio.DTO
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    public class UnidadRespDTO
    {
        [JsonProperty(PropertyName = "TIPO")]
        public string tipo { get; set; }

        [JsonProperty(PropertyName = "CHASIS")]
        public string chasis { get; set; }

    }
}
