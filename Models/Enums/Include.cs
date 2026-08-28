using System.Text.Json.Serialization;
using SportsData.Core.Enum;

namespace SportsData.Models.Enums;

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
