using System.Text.Json.Serialization;
using SportsDataIo.Core.Enum;

namespace SportsDataIo.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Include>))]
public sealed record Include : StringEnum<Include>
{
    private Include(string value) : base(value)
    {
    }

    public static readonly Include Available = new("available");

    public static readonly Include Unlisted = new("unlisted");

    public static Include FromValue(string value) => FromValueCore(value);
}
