using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ESignature.BLL.Dto.Enum
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PersonType
    {
        Fiziki = 1,
        Huquqi = 2
    }
}
