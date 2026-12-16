using MudBlazor;

namespace BlazorWebCV.Shared;

public static class SiteTheme
{
    private static readonly string[] Font = ["Inter", "system-ui", "-apple-system", "Segoe UI", "Roboto", "sans-serif"];

    public static readonly MudTheme Theme = new()
    {
        // Light: taken from the outfit — tweed brown, cognac leather, cream shirt, linen-grey backdrop.
        PaletteLight = new PaletteLight
        {
            Primary = "#8a4a24",
            PrimaryContrastText = "#fbf7f2",
            Secondary = "#6f5646",
            Background = "#f4efe9",
            BackgroundGray = "#ebe3da",
            Surface = "#fbf8f4",
            AppbarBackground = "rgba(244,239,233,0.82)",
            AppbarText = "#2b1d16",
            DrawerBackground = "#fbf8f4",
            TextPrimary = "#2b1d16",
            TextSecondary = "#6b5547",
            ActionDefault = "#6b5547",
            Divider = "#ddd2c6",
            DividerLight = "#ebe3da",
            LinesDefault = "#ddd2c6",
        },
        // Dark (default): the warm espresso-to-peach studio glow from the portrait.
        PaletteDark = new PaletteDark
        {
            Primary = "#f0a07a",
            PrimaryContrastText = "#2a1510",
            Secondary = "#d9a58a",
            Background = "#22130f",
            BackgroundGray = "#2b1913",
            Surface = "#331e17",
            AppbarBackground = "rgba(34,19,15,0.78)",
            AppbarText = "#f6e8de",
            DrawerBackground = "#2b1913",
            TextPrimary = "#f6e8de",
            TextSecondary = "#cfb3a3",
            ActionDefault = "#cfb3a3",
            Divider = "#4a2e24",
            DividerLight = "#2b1913",
            LinesDefault = "#4a2e24",
        },
        Typography = new Typography
        {
            Default = new DefaultTypography { FontFamily = Font },
            H1 = new H1Typography { FontFamily = Font },
            H2 = new H2Typography { FontFamily = Font },
            H3 = new H3Typography { FontFamily = Font },
            H4 = new H4Typography { FontFamily = Font },
            H5 = new H5Typography { FontFamily = Font },
            H6 = new H6Typography { FontFamily = Font },
            Button = new ButtonTypography { FontFamily = Font, TextTransform = "none" },
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "12px",
            AppbarHeight = "64px",
        },
    };
}
