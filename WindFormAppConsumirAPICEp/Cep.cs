using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace WindFormAppConsumirAPICEp
{
    public class Cep
    {
        [JsonPropertyName("cep")]
        public string cepNumero { get; set; }

        [JsonPropertyName("State")]
        public string state { get; set; }

        [JsonPropertyName("City")]

        public string city { get; set; }

        [JsonPropertyName("neighborhood")]

        public string neighborhood { get; set; }

        [JsonPropertyName("street")]

        public string street { get; set; }
        [JsonPropertyName("servidor")]

        public string service { get; set; }




    }
}
