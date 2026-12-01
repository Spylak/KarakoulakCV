# KarakoulakCV

Personal portfolio and CV for Spyridon Karakoulak, live at [karakoulak.com](https://www.karakoulak.com).
It is built with .NET 10 Blazor WebAssembly and [MudBlazor](https://mudblazor.com), and is deployed to Azure Static Web Apps.

## Editing content

All content lives in one place: the `Cv` section of [`BlazorWebCV/wwwroot/appsettings.json`](BlazorWebCV/wwwroot/appsettings.json).
It drives both pages:

| Route | What it is |
|-------|-----------|
| `/`   | The portfolio site (hero, experience, skills, education, contact) |
| `/cv` | A one-page A4 printable CV. "Download CV" opens `/cv?print=1`, which shows the print dialog so you can save a PDF |

`Phone` and `CvDetails` appear on the printable CV only.

## Run locally

```bash
cd BlazorWebCV
dotnet run
```

## Project layout

```
BlazorWebCV/
  Models/CvData.cs        typed model for the Cv config section
  Pages/Index.razor       portfolio page
  Pages/CvPrint.razor     printable CV (/cv), styled by wwwroot/css/cv.css
  Shared/MainLayout.razor app bar and light/dark theme (follows the OS, remembers your choice)
  Shared/SiteTheme.cs     MudBlazor palette and typography
  wwwroot/staticwebapp.config.json  SPA fallback for Azure Static Web Apps
```
