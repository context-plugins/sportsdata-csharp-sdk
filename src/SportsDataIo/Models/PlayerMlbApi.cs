using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerMlbApi
{
    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID will stay with the player throughout their MLB career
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
    /// Indicates the player's status of being on an Major League Active Roster. Possible values include: Active, 40 Man Active, Non-Roster Invitee, Minors, Inactive, 7 Day Injury List, 10 Day Injury List, 15 Day Injury List, 60 Day Injury List, Restricted List, Paternity List, Bereavement List, Military List
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The team's unique TeamID as assigned by SportsDataIO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team that the player belongs to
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
    /// The player's position category. Possible values: DH, IF, OF, P, PH, PR
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PositionCategory")]
    public string? PositionCategory { get; init; }

    /// <summary>
    /// The player's position associated with the given game or season. Possible values: 1B; 2B; 3B; C; CF; DH; IF; LF; OF; P; PH; PR; RF; RP; SP; SS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with MLB AM
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MLBAMID")]
    public int? Mlbamid { get; init; }

    /// <summary>
    /// The player's first name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The player's last name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The player's batting hand. Possible values: R, L, S
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BatHand")]
    public string? BatHand { get; init; }

    /// <summary>
    /// The player's throwing hand. Possible values: R, L, S
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThrowHand")]
    public string? ThrowHand { get; init; }

    /// <summary>
    /// The player's height in inches
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Height")]
    public int? Height { get; init; }

    /// <summary>
    /// The weight of the player in pounds (lbs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Weight")]
    public int? Weight { get; init; }

    /// <summary>
    /// The player's date of birth
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public string? BirthDate { get; init; }

    /// <summary>
    /// The city in which the player was born
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthCity")]
    public string? BirthCity { get; init; }

    /// <summary>
    /// The state in which the player was born. Note: State will be NULL for all countries outside of North America and Australia
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthState")]
    public string? BirthState { get; init; }

    /// <summary>
    /// The country in which the player was born
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthCountry")]
    public string? BirthCountry { get; init; }

    /// <summary>
    /// The high school that the player attended. Note: If the player attended a college, this field will be NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HighSchool")]
    public string? HighSchool { get; init; }

    /// <summary>
    /// The college that the player attended. Note: If player did not attend college this field will contain "None" and a high school will be added if applicable
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("College")]
    public string? College { get; init; }

    /// <summary>
    /// The date that this player made his MLB debut.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProDebut")]
    public string? ProDebut { get; init; }

    /// <summary>
    /// Field is expected to be NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salary")]
    public int? Salary { get; init; }

    /// <summary>
    /// Field is expected to be NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhotoUrl")]
    public string? PhotoUrl { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with Stats Player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportRadarPlayerID")]
    public string? SportRadarPlayerId { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with Rotoworld.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotoworldPlayerID")]
    public int? RotoworldPlayerId { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with RotoWire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotoWirePlayerID")]
    public int? RotoWirePlayerId { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with FantasyAlarm
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyAlarmPlayerID")]
    public int? FantasyAlarmPlayerId { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with Stats Player.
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
    /// The player's unique PlayerID for cross reference use with Xml Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XmlTeamPlayerID")]
    public int? XmlTeamPlayerId { get; init; }

    /// <summary>
    /// The player's current injury status; in the form of likelihood that player plays. Possible values: Probable; Questionable; Doubtful; Out
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStatus")]
    public string? InjuryStatus { get; init; }

    /// <summary>
    /// Indicates the player's injured body part. (e.g. ankle; knee; elbow; etc.)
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
    /// Brief description of the player's injury and expected availability
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryNotes")]
    public string? InjuryNotes { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with FanDuel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelPlayerID")]
    public int? FanDuelPlayerId { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with DraftKings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsPlayerID")]
    public int? DraftKingsPlayerId { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with Yahoo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooPlayerID")]
    public int? YahooPlayerId { get; init; }

    /// <summary>
    /// The unique ID of a player's next upcoming game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingGameID")]
    public int? UpcomingGameId { get; init; }

    /// <summary>
    /// The player's name on FanDuel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelName")]
    public string? FanDuelName { get; init; }

    /// <summary>
    /// The player's name on DraftKings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsName")]
    public string? DraftKingsName { get; init; }

    /// <summary>
    /// The player's name as displayed on/by Yahoo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooName")]
    public string? YahooName { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The player's name on Fantasy Draft
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftName")]
    public string? FantasyDraftName { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with Fantasy Draft
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftPlayerID")]
    public int? FantasyDraftPlayerId { get; init; }

    /// <summary>
    /// The player's years of experience
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Experience")]
    public string? Experience { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
