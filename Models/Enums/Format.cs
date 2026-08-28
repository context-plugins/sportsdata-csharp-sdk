using System.Text.Json.Serialization;
using SportsData.Core.Enum;

namespace SportsData.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed record Format : StringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Json = new("JSON");

    public static readonly Format Xml = new("XML");

    public static Format FromValue(string value) => FromValueCore(value);
}
