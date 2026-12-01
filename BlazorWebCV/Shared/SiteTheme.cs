using MudBlazor;

namespace BlazorWebCV.Shared;

public static class SiteTheme
{
    private static readonly string[] Font = ["Inter", "system-ui", "-apple-system", "Segoe UI", "Roboto", "sans-serif"];

    public static readonly MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#4f46e5",
            PrimaryContrastText = "#ffffff",
            Secondary = "#0891b2",
            Background = "#f8fafc",
            BackgroundGray = "#f1f5f9",
            Surface = "#ffffff",
            AppbarBackground = "rgba(248,250,252,0.8)",
            AppbarText = "#0f172a",
            TextPrimary = "#0f172a",
            TextSecondary = "#475569",
            ActionDefault = "#475569",
            Divider = "#e2e8f0",
            DividerLight = "#f1f5f9",
            LinesDefault = "#e2e8f0",
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#818cf8",
            PrimaryContrastText = "#0b0f19",
            Secondary = "#22d3ee",
            Background = "#0b0f19",
            BackgroundGray = "#111827",
            Surface = "#111827",
            AppbarBackground = "rgba(11,15,25,0.75)",
            AppbarText = "#e5e7eb",
            DrawerBackground = "#111827",
            TextPrimary = "#e5e7eb",
            TextSecondary = "#9ca3af",
            ActionDefault = "#9ca3af",
            Divider = "#1f2937",
            DividerLight = "#111827",
            LinesDefault = "#1f2937",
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
