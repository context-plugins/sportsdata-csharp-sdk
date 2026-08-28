using System.Text.Json.Serialization;
using SportsData.Core.Enum;

namespace SportsData.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Playerstoinclude>))]
public sealed record Playerstoinclude : StringEnum<Playerstoinclude>
{
    private Playerstoinclude(string value) : base(value)
    {
    }

    public static readonly Playerstoinclude All = new("all");

    public static readonly Playerstoinclude Fantasy = new("fantasy");

    public static readonly Playerstoinclude Idp = new("idp");

    public static Playerstoinclude FromValue(string value) => FromValueCore(value);
}
