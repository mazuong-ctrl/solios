using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace solios.Models;

/// <summary>Một dòng tính năng có icon (dùng chung cho Hero, Label, Price position...).</summary>
public record FeatureItem(string Icon, string Text);

public class Product
{
    public string Name { get; init; } = "";
    public string ShortName { get; init; } = "";
    public string Tagline { get; init; } = "";
    public string Description { get; init; } = "";
    public string Spf { get; init; } = "";
    public string Pa { get; init; } = "";
    public int VolumeMl { get; init; }
    public decimal PriceVnd { get; init; }
    public string PriceLabel { get; init; } = "";
    public string Directions { get; init; } = "";
    public IReadOnlyList<FeatureItem> Highlights { get; init; } = [];
    public IReadOnlyList<FeatureItem> LabelFeatures { get; init; } = [];
    public IReadOnlyList<FeatureItem> PricePosition { get; init; } = [];

    public string PriceDisplay => PriceVnd.ToString("#,0", CultureInfo.InvariantCulture) + " VND";
}

public record AudienceSegment(string Icon, string Label, string Description);

public record SalesChannel(string Icon, string Title, string Description);

public record RoadmapStep(string Icon, string Year, string Description);

public class Competitor
{
    public string Name { get; init; } = "";
    public string Image { get; init; } = "";
    public string Size { get; init; } = "";
    public decimal PriceVnd { get; init; }
    public string Positioning { get; init; } = "";
    public bool IsSolios { get; init; }

    public string PriceDisplay => PriceVnd.ToString("#,0", CultureInfo.InvariantCulture) + " VND";
}

public record TeamMember(string Name, string StudentId)
{
    /// <summary>Lấy chữ cái đầu của tên (từ cuối cùng) để làm avatar.</summary>
    public string Initial => Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault()?[..1] ?? "?";
}

public class HomeViewModel
{
    public required Product Product { get; init; }
    public string BrandStatement { get; init; } = "";
    public string ClosingLine { get; init; } = "";
    public string AudienceTitle { get; init; } = "";
    public IReadOnlyList<AudienceSegment> Audience { get; init; } = [];
    public IReadOnlyList<SalesChannel> Channels { get; init; } = [];
    public IReadOnlyList<RoadmapStep> Roadmap { get; init; } = [];
    public IReadOnlyList<Competitor> Competitors { get; init; } = [];
    public string TeamName { get; init; } = "";
    public IReadOnlyList<TeamMember> Team { get; init; } = [];
}

public class SubscribeForm
{
    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(120)]
    public string Email { get; set; } = "";
}
