using System.Text.RegularExpressions;

namespace VoxelStore.Tool;

public sealed class PoseProfileIntent
{
    public string? AssetId { get; set; }
    public string Kind { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Morphology { get; set; } = string.Empty;
    public string? Form { get; set; }
    public List<string> Required { get; set; } = new();
    public List<string> Optional { get; set; } = new();
    public string? ProposedProfile { get; set; }
}

public sealed record PoseProfileCandidate(
    string Profile,
    string Outcome,
    string Kind,
    IReadOnlyList<string> Forms,
    IReadOnlyList<string> Required,
    IReadOnlyList<string> Optional,
    string Brief,
    string Reason);

public sealed record PoseProfileExclusion(
    string Profile,
    string Reason);

public sealed class PoseProfileResolution
{
    public string Outcome { get; init; } = "decision-required";
    public string? SelectedProfile { get; init; }
    public string? ProposedProfile { get; init; }
    public IReadOnlyList<string> RequiredFamilies { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> OptionalFamilies { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> UnknownFamilies { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> MissingIntent { get; init; } = Array.Empty<string>();
    public IReadOnlyList<PoseProfileCandidate> Candidates { get; init; } =
        Array.Empty<PoseProfileCandidate>();
    public IReadOnlyList<PoseProfileExclusion> Exclusions { get; init; } =
        Array.Empty<PoseProfileExclusion>();
    public string Rationale { get; init; } = string.Empty;
    public string NextAction { get; init; } = string.Empty;
    public bool SourceReady { get; init; }
}
public sealed class PoseProfileCreateRequest
{
    public string Profile { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public List<string> Morphologies { get; set; } = new();
    public List<string> Forms { get; set; } = new();
    public List<string> Required { get; set; } = new();
    public List<string> Optional { get; set; } = new();
    public string Brief { get; set; } = string.Empty;
}

public sealed record PoseProfileMutationResult(
    string Operation,
    string Profile,
    bool WouldChange,
    bool Written,
    IReadOnlyList<string> Forms,
    IReadOnlyList<string> Required,
    IReadOnlyList<string> Optional,
    string NextAction);

internal sealed class PoseProfileResolver
{
    private readonly PoseProfilePolicy policy;

    internal PoseProfileResolver(PoseProfilePolicy policy)
    {
        this.policy = policy;
    }

    internal PoseProfileResolution Analyze(PoseProfileIntent intent)
    {
        intent ??= new PoseProfileIntent();
        string kind = intent.Kind?.Trim() ?? string.Empty;
        string domain = intent.Domain?.Trim() ?? string.Empty;
        string role = intent.Role?.Trim() ?? string.Empty;
        string morphology = intent.Morphology?.Trim() ?? string.Empty;
        string? form = string.IsNullOrWhiteSpace(intent.Form)
            ? null
            : intent.Form.Trim();
        string[] required = Normalize(intent.Required);
        string[] optional = Normalize(intent.Optional);
        var missing = new List<string>();
        if (kind != "model")
            missing.Add("kind");
        if (string.IsNullOrWhiteSpace(domain))
            missing.Add("domain");
        if (string.IsNullOrWhiteSpace(role))
            missing.Add("role");
        if (string.IsNullOrWhiteSpace(morphology))
            missing.Add("morphology");
        if (role == "equipment" && string.IsNullOrWhiteSpace(form))
            missing.Add("form");
        if (required.Length == 0)
            missing.Add("requiredFamilies");
        if (required.Intersect(optional, StringComparer.Ordinal).Any())
            throw new InvalidDataException(
                "Required and optional animation families must not overlap.");

        string[] unknown = required.Concat(optional)
            .Where(family => !policy.Families.ContainsKey(family))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(family => family, StringComparer.Ordinal)
            .ToArray();

        if (missing.Count != 0)
            return Result(
                "incomplete",
                intent,
                required,
                optional,
                unknown,
                missing,
                Array.Empty<PoseProfileCandidate>(),
                Array.Empty<PoseProfileExclusion>(),
                "Pose profile resolution needs more explicit asset intent.");

        if (unknown.Length != 0)
            return Result(
                "new-family-required",
                intent,
                required,
                optional,
                unknown,
                Array.Empty<string>(),
                Array.Empty<PoseProfileCandidate>(),
                Array.Empty<PoseProfileExclusion>(),
                "One or more requested semantic capabilities do not exist in the Store family vocabulary.");

        var candidates = new List<PoseProfileCandidate>();
        var exclusions = new List<PoseProfileExclusion>();
        foreach ((string id, PoseProfileDefinition profile) in policy.Profiles
                     .OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (!string.Equals(profile.Kind, kind, StringComparison.Ordinal))
            {
                exclusions.Add(new(id, $"kind '{profile.Kind}' does not match '{kind}'"));
                continue;
            }
            if (!string.Equals(profile.Domain, domain, StringComparison.Ordinal) ||
                !string.Equals(profile.Role, role, StringComparison.Ordinal) ||
                !profile.Morphologies.Contains(morphology, StringComparer.Ordinal))
            {
                exclusions.Add(new(
                    id,
                    $"purpose '{profile.Domain}/{profile.Role}/{string.Join(',', profile.Morphologies)}' does not match '{domain}/{role}/{morphology}'"));
                continue;
            }
            if (!SameSet(profile.Required, required))
            {
                exclusions.Add(new(id, "required semantic family set differs"));
                continue;
            }
            if (optional.Any(family => !profile.Optional.Contains(family, StringComparer.Ordinal)))
            {
                exclusions.Add(new(id, "requested optional semantic family is not allowed"));
                continue;
            }

            string outcome;
            string reason;
            if (profile.Forms.Count != 0 &&
                !string.IsNullOrWhiteSpace(form) &&
                !profile.Forms.Contains(form!, StringComparer.Ordinal))
            {
                outcome = "extend-form";
                reason = $"motion archetype is structurally compatible; form '{form}' is not yet covered";
            }
            else
            {
                outcome = "reuse";
                reason = "purpose/form and semantic family structure are compatible";
            }
            candidates.Add(new(
                id,
                outcome,
                profile.Kind,
                profile.Forms.OrderBy(x => x, StringComparer.Ordinal).ToArray(),
                profile.Required.ToArray(),
                profile.Optional.ToArray(),
                profile.Brief,
                reason));
        }

        string outcomeResult = candidates.Count == 0 &&
                               !string.IsNullOrWhiteSpace(intent.ProposedProfile)
            ? "create-profile"
            : "decision-required";
        string rationale = outcomeResult == "create-profile"
            ? "No structurally compatible existing profile was found; the proposed profile requires explicit creation and pose approval."
            : candidates.Count == 0
                ? "No structurally compatible existing profile was found. Provide an explicit proposed profile to create reusable authority."
                : "Choose the semantically correct candidate from Intent; Tool does not infer choreography archetype.";
        return Result(
            outcomeResult,
            intent,
            required,
            optional,
            unknown,
            Array.Empty<string>(),
            candidates,
            exclusions,
            rationale);
    }

    internal PoseProfileResolution Resolve(
        PoseProfileIntent intent,
        string decision,
        string? profileId = null)
    {
        PoseProfileResolution analysis = Analyze(intent);
        if (analysis.Outcome is "incomplete" or "new-family-required")
            return analysis;

        if (decision == "create-profile")
        {
            string proposed = intent.ProposedProfile?.Trim() ?? string.Empty;
            ValidateProfileId(proposed, intent.Kind);
            if (policy.Profiles.ContainsKey(proposed))
                throw new InvalidDataException(
                    $"Pose profile '{proposed}' already exists.");
            return Result(
                "create-profile",
                intent,
                analysis.RequiredFamilies,
                analysis.OptionalFamilies,
                Array.Empty<string>(),
                Array.Empty<string>(),
                analysis.Candidates,
                analysis.Exclusions,
                "Explicit semantic decision creates a new reusable motion archetype.",
                selected: null,
                sourceReady: false);
        }

        if (decision is not ("reuse" or "extend-form"))
            throw new InvalidDataException(
                $"Unknown pose profile decision '{decision}'.");
        if (string.IsNullOrWhiteSpace(profileId))
            throw new InvalidDataException(
                $"Decision '{decision}' requires an explicit profile id.");

        PoseProfileCandidate candidate = analysis.Candidates.SingleOrDefault(
            candidate =>
                candidate.Profile == profileId &&
                candidate.Outcome == decision)
            ?? throw new InvalidDataException(
                $"Profile '{profileId}' is not a valid '{decision}' candidate for this intent.");
        return Result(
            decision,
            intent,
            analysis.RequiredFamilies,
            analysis.OptionalFamilies,
            Array.Empty<string>(),
            Array.Empty<string>(),
            analysis.Candidates,
            analysis.Exclusions,
            candidate.Reason,
            candidate.Profile,
            sourceReady: decision == "reuse");
    }

    internal static void ValidateProfileId(string id, string kind)
    {
        if (kind != "model" ||
            string.IsNullOrWhiteSpace(id) ||
            !Regex.IsMatch(id, "^[a-z]+\\.[a-z][a-z0-9-]*$"))
            throw new InvalidDataException(
                $"Invalid proposed pose profile '{id}' for kind '{kind}'.");
    }

    private static string[] Normalize(IEnumerable<string>? values) =>
        (values ?? Array.Empty<string>())
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .Select(value => value.Trim())
        .Distinct(StringComparer.Ordinal)
        .OrderBy(value => value, StringComparer.Ordinal)
        .ToArray();

    private static bool SameSet(
        IEnumerable<string> left,
        IEnumerable<string> right) =>
        new HashSet<string>(left, StringComparer.Ordinal)
            .SetEquals(right);

    private static PoseProfileResolution Result(
        string outcome,
        PoseProfileIntent intent,
        IReadOnlyList<string> required,
        IReadOnlyList<string> optional,
        IReadOnlyList<string> unknown,
        IReadOnlyList<string> missing,
        IReadOnlyList<PoseProfileCandidate> candidates,
        IReadOnlyList<PoseProfileExclusion> exclusions,
        string rationale,
        string? selected = null,
        bool sourceReady = false) =>
        new()
        {
            Outcome = outcome,
            SelectedProfile = selected,
            ProposedProfile = string.IsNullOrWhiteSpace(intent.ProposedProfile)
                ? null
                : intent.ProposedProfile.Trim(),
            RequiredFamilies = required,
            OptionalFamilies = optional,
            UnknownFamilies = unknown,
            MissingIntent = missing,
            Candidates = candidates,
            Exclusions = exclusions,
            Rationale = rationale,
            NextAction = outcome switch
            {
                "incomplete" => "provide-intent",
                "new-family-required" => "design-global-family",
                "decision-required" => "select-profile-decision",
                "reuse" => "continue-source",
                "extend-form" => "extend-profile-form",
                "create-profile" => "create-profile",
                _ => "inspect-resolution"
            },
            SourceReady = sourceReady
        };
}
