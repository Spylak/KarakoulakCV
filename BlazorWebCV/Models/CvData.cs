using System;
using System.Collections.Generic;
using System.Globalization;

namespace BlazorWebCV.Models;

/// <summary>
/// Single source of truth for everything shown on the site and on the printable CV (/cv).
/// Bound from the "Cv" section of wwwroot/appsettings.json.
/// </summary>
public sealed class CvData
{
    public string Name { get; set; } = "";
    public string Title { get; set; } = "";
    public string Location { get; set; } = "";
    public string Photo { get; set; } = "";
    /// <summary>Longer pitch shown in the site hero.</summary>
    public string Summary { get; set; } = "";
    /// <summary>Shorter profile paragraph for the printed CV.</summary>
    public string CvProfile { get; set; } = "";
    public string Email { get; set; } = "";
    /// <summary>Printed on the CV only; never rendered on the site.</summary>
    public string Phone { get; set; } = "";
    public string SourceCodeUrl { get; set; } = "";
    public List<LinkItem> Links { get; set; } = [];
    /// <summary>Extra label/value rows for the CV's personal information block.</summary>
    public List<DetailItem> CvDetails { get; set; } = [];
    public List<Job> Experience { get; set; } = [];
    public List<EducationItem> Education { get; set; } = [];
    public List<SkillGroup> Skills { get; set; } = [];
    public List<LanguageItem> Languages { get; set; } = [];
}

public sealed class LinkItem
{
    /// <summary>github | linkedin | website — selects the icon.</summary>
    public string Kind { get; set; } = "";
    public string Label { get; set; } = "";
    public string Url { get; set; } = "";
    public string Display { get; set; } = "";
}

public sealed class DetailItem
{
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
}

public sealed class Job
{
    public string Role { get; set; } = "";
    public string Company { get; set; } = "";
    public string Location { get; set; } = "";
    /// <summary>MM/yyyy</summary>
    public string Start { get; set; } = "";
    /// <summary>MM/yyyy, or empty while ongoing.</summary>
    public string? End { get; set; }
    public List<string> Highlights { get; set; } = [];
    public List<string> Stack { get; set; } = [];
}

public sealed class EducationItem
{
    public string Degree { get; set; } = "";
    public string School { get; set; } = "";
    public string? SchoolShort { get; set; }
    public string? Url { get; set; }
    public string Start { get; set; } = "";
    public string? End { get; set; }
    public string? Note { get; set; }
}

public sealed class SkillGroup
{
    public string Name { get; set; } = "";
    public List<string> Items { get; set; } = [];
}

public sealed class LanguageItem
{
    public string Name { get; set; } = "";
    public string Level { get; set; } = "";
}

public static class Period
{
    // Fixed English month names: avoids depending on which ICU data the browser locale loads.
    private static readonly string[] Months =
        ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

    private static DateOnly? Parse(string? value) =>
        DateOnly.TryParseExact(value, "MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? d
            : null;

    private static string Month(string value) =>
        Parse(value) is { } d ? $"{Months[d.Month - 1]} {d.Year}" : value;

    /// <summary>"Dec 2024 – Present"</summary>
    public static string Pretty(string start, string? end) =>
        $"{Month(start)} – {(string.IsNullOrWhiteSpace(end) ? "Present" : Month(end))}";

    /// <summary>"12/2024 – present" (compact form for print).</summary>
    public static string Compact(string start, string? end) =>
        $"{start} – {(string.IsNullOrWhiteSpace(end) ? "present" : end)}";

    /// <summary>"2 yrs 1 mo", counted inclusively like LinkedIn does.</summary>
    public static string Duration(string start, string? end)
    {
        if (Parse(start) is not { } s) return "";
        var e = Parse(end) ?? DateOnly.FromDateTime(DateTime.Today);
        var months = (e.Year - s.Year) * 12 + e.Month - s.Month + 1;
        if (months <= 0) return "";
        var (y, m) = (months / 12, months % 12);
        var parts = new List<string>(2);
        if (y > 0) parts.Add(y == 1 ? "1 yr" : $"{y} yrs");
        if (m > 0) parts.Add(m == 1 ? "1 mo" : $"{m} mos");
        return string.Join(" ", parts);
    }
}
