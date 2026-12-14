using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerDetail
{
    /// <summary>
    /// This field is expected to be NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerSeason")]
    public PlayerSeasonPlayerDetail? PlayerSeason { get; init; }

    /// <summary>
    /// The latest news associated with this player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestNews")]
    public IReadOnlyList<News>? LatestNews { get; init; }

    /// <summary>
    /// The unique PlayerID of the player as assigned by SportsDataIO. Note: this ID will stay with the player throughout their entire career.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team that the player is on. Note: If this player is a free agent; this field is NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// Player's jersey number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Number")]
    public int? Number { get; init; }

    /// <summary>
    /// Player's first name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// Player's last name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The primary position of the player. Possible Values: C; CB; DB; DE; DL; DT; FB; FS; G; ILB; K; KR; LB; LS; NT; OL; OLB; OT; P; QB; RB; S; SS; T; TE; WR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

    /// <summary>
    /// The player's current status.  Possible values include Active, Inactive, Injured Reserve, Physically Unable to Perform, Practice Squad, Suspended, Non Football Injury, Non-Football Illness, Commissioner Exempt List, Exempt/Left Team, Paternity, Bereavement, Reserve/COVID-19, and Voluntary Opt Out. Inactive indicates that this player is a free agent.  Active indicates that this player is on his team's active roster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Height in feet, inches
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Height")]
    public string? Height { get; init; }

    /// <summary>
    /// Player's weight in pounds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Weight")]
    public int? Weight { get; init; }

    /// <summary>
    /// Player's date of birth
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public string? BirthDate { get; init; }

    /// <summary>
    /// College team the player played for prior to turning professional
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("College")]
    public string? College { get; init; }

    /// <summary>
    /// Number of years experience.  Note: This number is incremented every year; in the Spring; when we load the rookies following the NFL Draft. Rookies will have Experience = 0; while second year players will have Experience = 2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Experience")]
    public int? Experience { get; init; }

    /// <summary>
    /// The player's fantasy football position. Possible values: QB; RB; WR; TE; DL; LB; DB; K; P; OL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPosition")]
    public string? FantasyPosition { get; init; }

    /// <summary>
    /// Whether or not the player is on the active roster of the NFL team (True/False)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// The category of the player's position (OFF; DEF; ST)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PositionCategory")]
    public string? PositionCategory { get; init; }

    /// <summary>
    /// Player's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The player's current age
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Age")]
    public int? Age { get; init; }

    /// <summary>
    /// The player's experience converted to a string
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExperienceString")]
    public string? ExperienceString { get; init; }

    /// <summary>
    /// The player's date of birth converted to a string
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDateString")]
    public string? BirthDateString { get; init; }

    /// <summary>
    /// This field is deprecated. Note: Headshots are now delivered through IMAGN. Please see our Headshots products for further information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhotoUrl")]
    public string? PhotoUrl { get; init; }

    /// <summary>
    /// The week the player is on bye for the upcoming or current season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ByeWeek")]
    public int? ByeWeek { get; init; }

    /// <summary>
    /// The opposing team the player is playing against in the upcoming week
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingGameOpponent")]
    public string? UpcomingGameOpponent { get; init; }

    /// <summary>
    /// The week of the player's upcoming game (this will be the upcoming week unless the player is on Bye that week, which would bump it to the next week)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingGameWeek")]
    public int? UpcomingGameWeek { get; init; }

    /// <summary>
    /// The first initial and last name of the player (J. Doe)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortName")]
    public string? ShortName { get; init; }

    /// <summary>
    /// The average draft position of the player in re-draft leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPosition")]
    public double? AverageDraftPosition { get; init; }

    /// <summary>
    /// The category (Offense, Defense or Special Teams) of the players DepthPositionCategory (OFF, DEF, ST)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthPositionCategory")]
    public string? DepthPositionCategory { get; init; }

    /// <summary>
    /// The position this player is listed at on his team's depth chart (e.g. QB; LWR; RDE; LILB, K)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthPosition")]
    public string? DepthPosition { get; init; }

    /// <summary>
    /// The order this player is at his position (1 = Starter; 2 = Backup; 3 = 3rd String; 4 = 4th String; 5 = 5th String)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthOrder")]
    public int? DepthOrder { get; init; }

    /// <summary>
    /// The display order of the positions (for display purposes)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthDisplayOrder")]
    public int? DepthDisplayOrder { get; init; }

    /// <summary>
    /// The team who currently employs this player. This value is null when this player is unemployed (for example a free agent or retired player).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentTeam")]
    public string? CurrentTeam { get; init; }

    /// <summary>
    /// The team who drafted this player. Note: If this player was an Undrafted Free Agent; then it's the team who first signed him as a rookie.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollegeDraftTeam")]
    public string? CollegeDraftTeam { get; init; }

    /// <summary>
    /// The year this player entered the NFL as a rookie
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollegeDraftYear")]
    public int? CollegeDraftYear { get; init; }

    /// <summary>
    /// The round this player was drafted in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollegeDraftRound")]
    public int? CollegeDraftRound { get; init; }

    /// <summary>
    /// The overall pick in the draft this player was selected
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollegeDraftPick")]
    public int? CollegeDraftPick { get; init; }

    /// <summary>
    /// Whether this player was an undrafted free agent. This value is True if the player was not drafted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsUndraftedFreeAgent")]
    public bool? IsUndraftedFreeAgent { get; init; }

    /// <summary>
    /// The feet component of a player's height (if player is 6'3", then this value would be 6)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HeightFeet")]
    public int? HeightFeet { get; init; }

    /// <summary>
    /// The inches component of a player's height (if player is 6'3", then this value would be 3)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HeightInches")]
    public int? HeightInches { get; init; }

    /// <summary>
    /// The player's upcoming opponent's rank in fantasy points allowed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingOpponentRank")]
    public int? UpcomingOpponentRank { get; init; }

    /// <summary>
    /// The player's upcoming opponent's rank in fantasy points allowed to his fantasy position
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingOpponentPositionRank")]
    public int? UpcomingOpponentPositionRank { get; init; }

    /// <summary>
    /// The player's current status.  Possible values include Active, Inactive, Injured Reserve, Physically Unable to Perform, Practice Squad, Suspended, Non Football Injury, Non-Football Illness, Commissioner Exempt List, Exempt/Left Team, Paternity, Bereavement, Reserve/COVID-19, and Voluntary Opt Out. Inactive indicates that this player is a free agent.  Active indicates that this player is on his team's active roster.  Can also include injury status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentStatus")]
    public string? CurrentStatus { get; init; }

    /// <summary>
    /// The player's salary for the upcoming week in accordance with a $50,000 salary cap. This is used for daily fantasy sports salary cap contests. Salaries represent those published by DraftKings. When DraftKings doesn't publish a salary for a given game; the most recent DraftKings salary is used. We recommend using our new DFS endpoints instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingSalary")]
    public int? UpcomingSalary { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the FantasyAlarm news feed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyAlarmPlayerID")]
    public int? FantasyAlarmPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the SportRadar API
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportRadarPlayerID")]
    public string? SportRadarPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the Rotoworld news feed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotoworldPlayerID")]
    public int? RotoworldPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the RotoWire news feed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotoWirePlayerID")]
    public int? RotoWirePlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the STATS data feeds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatsPlayerID")]
    public int? StatsPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to the SportsDirect data feeds, now part of Nielsen GraceNote
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsDirectPlayerID")]
    public int? SportsDirectPlayerId { get; init; }

    /// <summary>
    /// The player's unique PlayerID for cross reference use with XML Team data feeds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XmlTeamPlayerID")]
    public int? XmlTeamPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to FanDuel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelPlayerID")]
    public int? FanDuelPlayerId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to DraftKings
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
    /// The player's current injury status, in the form of likelihood that player plays (Probable, Questionable, Doubtful, Out)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStatus")]
    public string? InjuryStatus { get; init; }

    /// <summary>
    /// The body part that is injured for the player (Knee; Groin; Calf; Hamstring; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryBodyPart")]
    public string? InjuryBodyPart { get; init; }

    /// <summary>
    /// The day that the player's injury started or was first discovered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStartDate")]
    public string? InjuryStartDate { get; init; }

    /// <summary>
    /// A brief description of the player's injury and expected availability
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryNotes")]
    public string? InjuryNotes { get; init; }

    /// <summary>
    /// The player's full name in FanDuel's daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelName")]
    public string? FanDuelName { get; init; }

    /// <summary>
    /// The player's full name in DraftKings' daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsName")]
    public string? DraftKingsName { get; init; }

    /// <summary>
    /// The player's name in Yahoo's daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooName")]
    public string? YahooName { get; init; }

    /// <summary>
    /// The order this player is at his team's FantasyPosition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPositionDepthOrder")]
    public int? FantasyPositionDepthOrder { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryPractice")]
    public string? InjuryPractice { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryPracticeDescription")]
    public string? InjuryPracticeDescription { get; init; }

    /// <summary>
    /// Whether the player has been declared inactive. This value is updated in the hours leading up to game start time; as teams announce their inactive players.  Note: This is only updated for offensive skill position players (QB; RB; WR; TE).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeclaredInactive")]
    public bool? DeclaredInactive { get; init; }

    /// <summary>
    /// The player's FanDuel salary for the upcoming week. Note: We recommend using our new DFS endpoints instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingFanDuelSalary")]
    public int? UpcomingFanDuelSalary { get; init; }

    /// <summary>
    /// The player's DraftKings salary for the upcoming week. Note: We recommend using our new DFS endpoints instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingDraftKingsSalary")]
    public int? UpcomingDraftKingsSalary { get; init; }

    /// <summary>
    /// The player's Yahoo salary for the upcoming week. We recommend using our new DFS endpoints instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingYahooSalary")]
    public int? UpcomingYahooSalary { get; init; }

    /// <summary>
    /// The unique ID of the team that the player is on. Note: If the player is a free agent; this field is NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to FantasyDraft
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftPlayerID")]
    public int? FantasyDraftPlayerId { get; init; }

    /// <summary>
    /// The player's full name in FantasyDraft's daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftName")]
    public string? FantasyDraftName { get; init; }

    /// <summary>
    /// The player's cross reference PlayerID to USA Today headshot data feeds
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

    public virtual bool Equals(PlayerDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlayerSeason.ValueEquals(other.PlayerSeason)
            && LatestNews.ValueEquals(other.LatestNews)
            && PlayerId.ValueEquals(other.PlayerId)
            && Team.ValueEquals(other.Team)
            && Number.ValueEquals(other.Number)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Position.ValueEquals(other.Position)
            && Status.ValueEquals(other.Status)
            && Height.ValueEquals(other.Height)
            && Weight.ValueEquals(other.Weight)
            && BirthDate.ValueEquals(other.BirthDate)
            && College.ValueEquals(other.College)
            && Experience.ValueEquals(other.Experience)
            && FantasyPosition.ValueEquals(other.FantasyPosition)
            && Active.ValueEquals(other.Active)
            && PositionCategory.ValueEquals(other.PositionCategory)
            && Name.ValueEquals(other.Name)
            && Age.ValueEquals(other.Age)
            && ExperienceString.ValueEquals(other.ExperienceString)
            && BirthDateString.ValueEquals(other.BirthDateString)
            && PhotoUrl.ValueEquals(other.PhotoUrl)
            && ByeWeek.ValueEquals(other.ByeWeek)
            && UpcomingGameOpponent.ValueEquals(other.UpcomingGameOpponent)
            && UpcomingGameWeek.ValueEquals(other.UpcomingGameWeek)
            && ShortName.ValueEquals(other.ShortName)
            && AverageDraftPosition.ValueEquals(other.AverageDraftPosition)
            && DepthPositionCategory.ValueEquals(other.DepthPositionCategory)
            && DepthPosition.ValueEquals(other.DepthPosition)
            && DepthOrder.ValueEquals(other.DepthOrder)
            && DepthDisplayOrder.ValueEquals(other.DepthDisplayOrder)
            && CurrentTeam.ValueEquals(other.CurrentTeam)
            && CollegeDraftTeam.ValueEquals(other.CollegeDraftTeam)
            && CollegeDraftYear.ValueEquals(other.CollegeDraftYear)
            && CollegeDraftRound.ValueEquals(other.CollegeDraftRound)
            && CollegeDraftPick.ValueEquals(other.CollegeDraftPick)
            && IsUndraftedFreeAgent.ValueEquals(other.IsUndraftedFreeAgent)
            && HeightFeet.ValueEquals(other.HeightFeet)
            && HeightInches.ValueEquals(other.HeightInches)
            && UpcomingOpponentRank.ValueEquals(other.UpcomingOpponentRank)
            && UpcomingOpponentPositionRank.ValueEquals(other.UpcomingOpponentPositionRank)
            && CurrentStatus.ValueEquals(other.CurrentStatus)
            && UpcomingSalary.ValueEquals(other.UpcomingSalary)
            && FantasyAlarmPlayerId.ValueEquals(other.FantasyAlarmPlayerId)
            && SportRadarPlayerId.ValueEquals(other.SportRadarPlayerId)
            && RotoworldPlayerId.ValueEquals(other.RotoworldPlayerId)
            && RotoWirePlayerId.ValueEquals(other.RotoWirePlayerId)
            && StatsPlayerId.ValueEquals(other.StatsPlayerId)
            && SportsDirectPlayerId.ValueEquals(other.SportsDirectPlayerId)
            && XmlTeamPlayerId.ValueEquals(other.XmlTeamPlayerId)
            && FanDuelPlayerId.ValueEquals(other.FanDuelPlayerId)
            && DraftKingsPlayerId.ValueEquals(other.DraftKingsPlayerId)
            && YahooPlayerId.ValueEquals(other.YahooPlayerId)
            && InjuryStatus.ValueEquals(other.InjuryStatus)
            && InjuryBodyPart.ValueEquals(other.InjuryBodyPart)
            && InjuryStartDate.ValueEquals(other.InjuryStartDate)
            && InjuryNotes.ValueEquals(other.InjuryNotes)
            && FanDuelName.ValueEquals(other.FanDuelName)
            && DraftKingsName.ValueEquals(other.DraftKingsName)
            && YahooName.ValueEquals(other.YahooName)
            && FantasyPositionDepthOrder.ValueEquals(other.FantasyPositionDepthOrder)
            && InjuryPractice.ValueEquals(other.InjuryPractice)
            && InjuryPracticeDescription.ValueEquals(other.InjuryPracticeDescription)
            && DeclaredInactive.ValueEquals(other.DeclaredInactive)
            && UpcomingFanDuelSalary.ValueEquals(other.UpcomingFanDuelSalary)
            && UpcomingDraftKingsSalary.ValueEquals(other.UpcomingDraftKingsSalary)
            && UpcomingYahooSalary.ValueEquals(other.UpcomingYahooSalary)
            && TeamId.ValueEquals(other.TeamId)
            && GlobalTeamId.ValueEquals(other.GlobalTeamId)
            && FantasyDraftPlayerId.ValueEquals(other.FantasyDraftPlayerId)
            && FantasyDraftName.ValueEquals(other.FantasyDraftName)
            && UsaTodayPlayerId.ValueEquals(other.UsaTodayPlayerId)
            && UsaTodayHeadshotUrl.ValueEquals(other.UsaTodayHeadshotUrl)
            && UsaTodayHeadshotNoBackgroundUrl.ValueEquals(other.UsaTodayHeadshotNoBackgroundUrl)
            && UsaTodayHeadshotUpdated.ValueEquals(other.UsaTodayHeadshotUpdated)
            && UsaTodayHeadshotNoBackgroundUpdated.ValueEquals(other.UsaTodayHeadshotNoBackgroundUpdated)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlayerSeason);
        hash.AddValue(LatestNews);
        hash.AddValue(PlayerId);
        hash.AddValue(Team);
        hash.AddValue(Number);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Position);
        hash.AddValue(Status);
        hash.AddValue(Height);
        hash.AddValue(Weight);
        hash.AddValue(BirthDate);
        hash.AddValue(College);
        hash.AddValue(Experience);
        hash.AddValue(FantasyPosition);
        hash.AddValue(Active);
        hash.AddValue(PositionCategory);
        hash.AddValue(Name);
        hash.AddValue(Age);
        hash.AddValue(ExperienceString);
        hash.AddValue(BirthDateString);
        hash.AddValue(PhotoUrl);
        hash.AddValue(ByeWeek);
        hash.AddValue(UpcomingGameOpponent);
        hash.AddValue(UpcomingGameWeek);
        hash.AddValue(ShortName);
        hash.AddValue(AverageDraftPosition);
        hash.AddValue(DepthPositionCategory);
        hash.AddValue(DepthPosition);
        hash.AddValue(DepthOrder);
        hash.AddValue(DepthDisplayOrder);
        hash.AddValue(CurrentTeam);
        hash.AddValue(CollegeDraftTeam);
        hash.AddValue(CollegeDraftYear);
        hash.AddValue(CollegeDraftRound);
        hash.AddValue(CollegeDraftPick);
        hash.AddValue(IsUndraftedFreeAgent);
        hash.AddValue(HeightFeet);
        hash.AddValue(HeightInches);
        hash.AddValue(UpcomingOpponentRank);
        hash.AddValue(UpcomingOpponentPositionRank);
        hash.AddValue(CurrentStatus);
        hash.AddValue(UpcomingSalary);
        hash.AddValue(FantasyAlarmPlayerId);
        hash.AddValue(SportRadarPlayerId);
        hash.AddValue(RotoworldPlayerId);
        hash.AddValue(RotoWirePlayerId);
        hash.AddValue(StatsPlayerId);
        hash.AddValue(SportsDirectPlayerId);
        hash.AddValue(XmlTeamPlayerId);
        hash.AddValue(FanDuelPlayerId);
        hash.AddValue(DraftKingsPlayerId);
        hash.AddValue(YahooPlayerId);
        hash.AddValue(InjuryStatus);
        hash.AddValue(InjuryBodyPart);
        hash.AddValue(InjuryStartDate);
        hash.AddValue(InjuryNotes);
        hash.AddValue(FanDuelName);
        hash.AddValue(DraftKingsName);
        hash.AddValue(YahooName);
        hash.AddValue(FantasyPositionDepthOrder);
        hash.AddValue(InjuryPractice);
        hash.AddValue(InjuryPracticeDescription);
        hash.AddValue(DeclaredInactive);
        hash.AddValue(UpcomingFanDuelSalary);
        hash.AddValue(UpcomingDraftKingsSalary);
        hash.AddValue(UpcomingYahooSalary);
        hash.AddValue(TeamId);
        hash.AddValue(GlobalTeamId);
        hash.AddValue(FantasyDraftPlayerId);
        hash.AddValue(FantasyDraftName);
        hash.AddValue(UsaTodayPlayerId);
        hash.AddValue(UsaTodayHeadshotUrl);
        hash.AddValue(UsaTodayHeadshotNoBackgroundUrl);
        hash.AddValue(UsaTodayHeadshotUpdated);
        hash.AddValue(UsaTodayHeadshotNoBackgroundUpdated);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
