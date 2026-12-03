namespace VoxelStore.Tool;

public sealed class CampaignDefaults
{
    public int Version { get; set; }
    public CampaignTarget Target { get; set; } = new();
    public CampaignIntentDefaults Intent { get; set; } = new();

    // Explicitly recognized only so a clear error can reject shadow rosters.
    public List<string>? Roster { get; set; }
    public List<string>? Models { get; set; }
    public List<string>? ModelNames { get; set; }

    public static CampaignDefaults Load(
        string path,
        StoreEngine engine)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new InvalidDataException(
                "Campaign defaults path is required.");
        CampaignDefaults value =
            ContractYaml.Load<CampaignDefaults>(path);
        value.Validate(engine);
        return value;
    }

    public ModelIntentRequest ForModel(string modelName) =>
        new()
        {
            ModelName = modelName,
            Domain = Intent.Domain,
            Role = Intent.Role,
            Morphology = Intent.Morphology,
            Traits = Intent.Traits.ToList(),
            Form = Intent.Form,
            StyleFamily = Intent.Style.Family,
            StyleProfile = Intent.Style.Profile,
            InterfaceProfile = Intent.InterfaceProfile,
            Presentation = Intent.Presentation,
            PoseProfile = Intent.PoseProfile,
            RequiredPoseFamilies =
                Intent.RequiredPoseFamilies.ToList(),
            OptionalPoseFamilies =
                Intent.OptionalPoseFamilies.ToList(),
            ProposedPoseProfile = Intent.ProposedPoseProfile,
            TargetCollection = Target.Collection,
            TargetRequirement = Target.Requirement
        };

    private void Validate(StoreEngine engine)
    {
        if (Version != 1)
            throw new InvalidDataException(
                "Campaign defaults must use version 1.");
        if (Roster != null ||
            Models != null ||
            ModelNames != null)
        {
            throw new InvalidDataException(
                "campaign.yaml must not contain a model roster; OpenSpec tasks.md owns ModelNames and order.");
        }
        if (string.IsNullOrWhiteSpace(Target.Collection) ||
            string.IsNullOrWhiteSpace(Target.Requirement))
        {
            throw new InvalidDataException(
                "Campaign target.collection and target.requirement are required.");
        }

        ModelIntentResolution probe =
            engine.ResolveModelIntent(
                ForModel("CampaignIntentProbe01"));
        if (!probe.ReadyForProductTarget)
        {
            string details = string.Join(
                "; ",
                probe.MissingIntent
                    .Select(value => "missing " + value)
                    .Concat(probe.Conflicts));
            throw new InvalidDataException(
                "Campaign Model Intent defaults are invalid: " +
                details);
        }
        if (probe.TargetCoverageMatch != true)
        {
            throw new InvalidDataException(
                "Campaign Model Intent defaults do not satisfy the target Collection requirement.");
        }
    }
}

public sealed class CampaignTarget
{
    public string Collection { get; set; } = string.Empty;
    public string Requirement { get; set; } = string.Empty;
}

public sealed class CampaignIntentDefaults
{
    public string Domain { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Morphology { get; set; } = string.Empty;
    public List<string> Traits { get; set; } = new();
    public string? Form { get; set; }
    public CampaignStyleDefaults Style { get; set; } = new();
    public string? InterfaceProfile { get; set; }
    public string Presentation { get; set; } = string.Empty;
    public string? PoseProfile { get; set; }
    public List<string> RequiredPoseFamilies { get; set; } = new();
    public List<string> OptionalPoseFamilies { get; set; } = new();
    public string? ProposedPoseProfile { get; set; }
}

public sealed class CampaignStyleDefaults
{
    public string Family { get; set; } = string.Empty;
    public string Profile { get; set; } = string.Empty;
}
