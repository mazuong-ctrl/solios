using solios.Models;

namespace solios.Services;

public interface ISiteContentService
{
    HomeViewModel GetHome();
}

/// <summary>
/// Toàn bộ nội dung lấy từ file thiết kế "SOLIOS - Aliens".
/// Muốn sửa chữ / giá / đối thủ thì chỉ cần sửa ở đây.
/// </summary>
public class SiteContentService : ISiteContentService
{
    private static readonly HomeViewModel Content = new()
    {
        Product = new Product
        {
            Name = "Solios Daily Calm Sunscreen",
            ShortName = "Daily Sunscreen",
            Tagline = "Light on Skin, Strong in Sun.",
            Description = "Solios is a modern sunscreen brand that brings gentle and effective sun protection for everyday life.",
            Spf = "SPF 50+",
            Pa = "PA++++",
            VolumeMl = 50,
            PriceVnd = 329_000m,
            PriceLabel = "Accessible Premium Pricing",
            Directions = "Apply evenly to the face 15 minutes before sun exposure. Reapply every 2–3 hours.",
            Highlights =
            [
                new("shield", "UV Protection"),
                new("feather", "Lightweight Formula"),
                new("drop", "Gentle on Skin"),
            ],
            LabelFeatures =
            [
                new("shield", "Broad-spectrum UVA/UVB protection (SPF 50+ PA++++)"),
                new("leaf", "Lightweight, non-greasy formula"),
                new("drop", "Suitable for daily use & all skin types"),
            ],
            PricePosition =
            [
                new("shield", "Positioned above mass-market sunscreen"),
                new("leaf", "Aligned with Korean-inspired competitors"),
                new("layers", "Leaves room for promotions, retailer margins, and quality perception"),
            ],
        },

        BrandStatement = "is a Korean-inspired sunscreen brand positioned in the accessible premium segment, offering reliable daily UV protection, lightweight comfort, and minimalist design at a reasonable price.",
        ClosingLine = "SOLIOS is not the cheapest option, but a trustworthy and stylish daily sunscreen with balanced value.",

        AudienceTitle = "Skincare-Conscious Young Adults (20–32)",
        Audience =
        [
            new("people", "Primary target", "Young professionals aged 23–32 who regularly invest in skincare"),
            new("cap", "Secondary target", "University students aged 20–24 with moderate-to-higher skincare budgets"),
            new("leaf", "Value cues", "Value quality, comfort, minimalist design, and daily UV protection"),
        ],

        Channels =
        [
            new("cart", "Online", "TikTok Shop, Shopee & official channels"),
            new("store", "Offline", "Beauty retailers & pop-up stores"),
        ],

        Roadmap =
        [
            new("tube", "Year 1", "Launch core sunscreen & build trust"),
            new("bottles", "Year 2", "Expand into sun stick & tone-up"),
            new("sprout", "Year 3", "Develop sustainable packaging & formulas"),
        ],

        Competitors =
        [
            new() { Name = "Bioré UV Aqua Rich Watery Essence", Image = "comp-1.png", Size = "50g", PriceVnd = 174_000m, Positioning = "Affordable / Mass-market" },
            new() { Name = "SKIN1004 Air-Fit Suncream Plus", Image = "comp-2.png", Size = "50 mL", PriceVnd = 274_000m, Positioning = "Mid-range K-beauty" },
            new() { Name = "Beauty of Joseon Relief Sun", Image = "comp-3.png", Size = "50 mL", PriceVnd = 329_000m, Positioning = "Accessible Premium K-beauty" },
            new() { Name = "La Roche-Posay Anthelios XL", Image = "comp-4.png", Size = "50 mL", PriceVnd = 549_000m, Positioning = "Higher-priced dermocosmetic" },
        ],

        TeamName = "Aliens",
        Team =
        [
            new("Nguyễn Ngọc Hà Châu", "SWS01886"),
            new("Nguyễn Đỗ Minh Ngọc", "SWS01981"),
            new("Phạm Huỳnh Xuân Hồng", "SWS01802"),
            new("Phan Ngọc Phương Uyên", "SWS01324"),
            new("Nguyễn Ngọc Bảo Vy", "SWS02153"),
        ],
    };

    public HomeViewModel GetHome() => Content;
}
