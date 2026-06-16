using MediaColor = System.Windows.Media.Color;
using MediaColors = System.Windows.Media.Colors;

namespace GradientGenerator;

public static class GradientTemplates
{
    public static readonly MediaColor[] Rainbow =
    {
        MediaColors.Red,
        MediaColors.Orange,
        MediaColors.Yellow,
        MediaColors.Green,
        MediaColors.Cyan,
        MediaColors.Blue,
        MediaColors.Purple
    };

    public static readonly MediaColor[] HeatMap =
    {
        MediaColor.FromRgb(50, 50, 50),
        MediaColor.FromRgb(255, 0, 0),
        MediaColor.FromRgb(255, 255, 0),
        MediaColor.FromRgb(255, 255, 255)
    };

    public static readonly MediaColor[] Terminal =
    {
        MediaColor.FromRgb(30, 30, 30),
        MediaColor.FromRgb(15, 155, 15)
    };

    public static readonly MediaColor[] Mantle =
    {
        MediaColor.FromRgb(36, 198, 220),
        MediaColor.FromRgb(81, 74, 157)
    };

    public static readonly MediaColor[] Combi =
    {
        MediaColor.FromRgb(0, 65, 106),
        MediaColor.FromRgb(121, 159, 12),
        MediaColor.FromRgb(255, 224, 0)
    };

    public static IReadOnlyDictionary<string, MediaColor[]> Templates { get; } = new Dictionary<string, MediaColor[]>
    {
        ["Rainbow"] = Rainbow,
        ["Heat Map"] = HeatMap,
        ["Terminal"] = Terminal,
        ["Mantle"] = Mantle,
        ["Combi"] = Combi
    };
}
