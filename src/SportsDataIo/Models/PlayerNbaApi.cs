using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerNbaApi
{
    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// Deprecated. Use SportRadarPlayerID instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsDataID")]
    public string? SportsDataId { get; init; }

    /// <summary>
    /// Indicates the player's status of being on an active roster. Possible values include: Active, Inactive
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The unique ID of the player's team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the player's team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The player's jersey number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Jersey")]
    public int? Jersey { get; init; }

    /// <summary>
    /// The player's position category. Possible values: C, F, G
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PositionCategory")]
    public string? PositionCategory { get; init; }

    /// <summary>
    /// The player's primary position. Possible values: PG; SG; SF; PF; C
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

    /// <summary>
    /// The player's first name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The player's last name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The player's height in inches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Height")]
    public int? Height { get; init; }

    /// <summary>
    /// The player's weight in pounds (lbs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Weight")]
    public int? Weight { get; init; }

    /// <summary>
    /// The player's date of birth.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public string? BirthDate { get; init; }

    /// <summary>
    /// The city in which the player was born.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthCity")]
    public string? BirthCity { get; init; }

    /// <summary>
    /// The state in which the player was born.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthState")]
    public string? BirthState { get; init; }

    /// <summary>
    /// The country in which the player was born.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthCountry")]
    public string? BirthCountry { get; init; }

    /// <summary>
    /// The high school that the player attended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HighSchool")]
    public string? HighSchool { get; init; }

    /// <summary>
    /// The college that the player attended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("College")]
    public string? College { get; init; }

    /// <summary>
    /// Deprecated (do not use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salary")]
    public int? Salary { get; init; }

    /// <summary>
    /// This field is deprecated. Photos are no longer available through it. Headshots are now delivered through IMAGN. Please see our Headshots products for further information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhotoUrl")]
    public string? PhotoUrl { get; init; }

    /// <summary>
    /// The number of years experience the player has in the NBA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Experience")]
    public int? Experience { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the SportRadar API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportRadarPlayerID")]
    public string? SportRadarPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the Rotoworld news feed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotoworldPlayerID")]
    public int? RotoworldPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the RotoWire news feed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotoWirePlayerID")]
    public int? RotoWirePlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the FantasyAlarm news feed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyAlarmPlayerID")]
    public int? FantasyAlarmPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the STATS data feeds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatsPlayerID")]
    public int? StatsPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the SportsDirect data feeds, now part of Nielsen GraceNote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsDirectPlayerID")]
    public int? SportsDirectPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the XML Team data feeds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XmlTeamPlayerID")]
    public int? XmlTeamPlayerId { get; init; }

    /// <summary>
    /// The player's current injury status; in the form of likelihood that player plays  Possible values: Probable; Questionable; Doubtful; Out
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStatus")]
    public string? InjuryStatus { get; init; }

    /// <summary>
    /// The body part that is injured (Knee, Groin, Calf, Hamstring, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryBodyPart")]
    public string? InjuryBodyPart { get; init; }

    /// <summary>
    /// The day that the injury started or first discovered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStartDate")]
    public string? InjuryStartDate { get; init; }

    /// <summary>
    /// Brief description of the player's injury and expected availability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryNotes")]
    public string? InjuryNotes { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to FanDuel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelPlayerID")]
    public int? FanDuelPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to DraftKings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsPlayerID")]
    public int? DraftKingsPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to Yahoo Daily Fantasy Sports Contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooPlayerID")]
    public int? YahooPlayerId { get; init; }

    /// <summary>
    /// The player's full name in FanDuel's daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelName")]
    public string? FanDuelName { get; init; }

    /// <summary>
    /// The player's full name in DraftKings' daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsName")]
    public string? DraftKingsName { get; init; }

    /// <summary>
    /// The player's full name in Yahoo's daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooName")]
    public string? YahooName { get; init; }

    /// <summary>
    /// The position of the player on the depth chart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthChartPosition")]
    public string? DepthChartPosition { get; init; }

    /// <summary>
    /// The order of the player on the depth chart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthChartOrder")]
    public int? DepthChartOrder { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The player's full name in FantasyDraft's daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftName")]
    public string? FantasyDraftName { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to Fantasy Draft.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftPlayerID")]
    public int? FantasyDraftPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to USA Today headshot data feeds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsaTodayPlayerID")]
    public int? UsaTodayPlayerId { get; init; }

    /// <summary>
    /// The player's headshot URL as provided by USA Today. License from USA Today is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsaTodayHeadshotUrl")]
    public string? UsaTodayHeadshotUrl { get; init; }

    /// <summary>
    /// The player's transparent background headshot URL as provided by USA Today. License from USA Today is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsaTodayHeadshotNoBackgroundUrl")]
    public string? UsaTodayHeadshotNoBackgroundUrl { get; init; }

    /// <summary>
    /// The last updated date of the player's headshot as provided by USA Today. License from USA Today is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsaTodayHeadshotUpdated")]
    public string? UsaTodayHeadshotUpdated { get; init; }

    /// <summary>
    /// The last updated date of the player's transparent background headshot as provided by USA Today. License from USA Today is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsaTodayHeadshotNoBackgroundUpdated")]
    public string? UsaTodayHeadshotNoBackgroundUpdated { get; init; }

    /// <summary>
    /// The player's personID on nba dot com
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NbaDotComPlayerID")]
    public int? NbaDotComPlayerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
