using System.Text.Json.Serialization;
using Sportsdata.Core.Enum;

namespace Sportsdata.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeModel>))]
public sealed record TypeModel : StringEnum<TypeModel>
{
    private TypeModel(string value) : base(value)
    {
    }

    public static readonly TypeModel Current = new("current");

    public static readonly TypeModel Upcoming = new("upcoming");

    public static readonly TypeModel Completed = new("completed");

    public static readonly TypeModel Recent = new("recent");

    public static readonly TypeModel All = new("all");

    public static TypeModel FromValue(string value) => FromValueCore(value);
}
