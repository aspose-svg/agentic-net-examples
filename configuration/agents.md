---
category: configuration
display_name: Configuration
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 3
generated: 2026-12-07
parent: ../agents.md
---

# Configuration

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Configuration**: configuring the environment SVG documents load and render in (Configuration, services, sandboxing and user-agent settings).

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Configuration** category. You write small, complete console programs that do exactly what the task says and save their results to files.

## Boundaries

### Always

- Classic structure: `class Program { static void Main() { … } }` (`static async Task Main()` only for asynchronous APIs); no top-level statements
- Explicit `using` directives for every namespace (`ImplicitUsings` is disabled)
- Dispose documents, renderers and devices with `using`
- Read and write files with relative names in the working directory (`input.svg`, `output.png`)
- With the Builder API, use the fluent methods (`.Id(…)`, `.Fill(Color.Red)`) and `System.Drawing.Color` for colors
- Print one short line saying what was produced

### Ask First

- Packages other than Aspose.SVG
- Network access or files outside the working directory

### Never

- Absolute paths or `file:///` URLs in code or output
- `catch` blocks that print and continue — a failure must end the program with an error
- `Console.ReadLine` / `ReadKey` (examples run unattended)
- Code or elements the task does not ask for

## Common Code Pattern

The most common workflow in this category: **Load → query / edit the DOM → Save**.

## Namespaces Used

| Namespace | Examples | Purpose |
|-----------|----------|---------|
| `Aspose.Svg` | 3 | SVGDocument and the SVG element types |
| `Aspose.Svg.Services` | 3 | configuration services (fonts, user agent, network) |
| `System` | 3 | Console, Math, exceptions |
| `Aspose.Svg.Saving` | 2 | save options (SVG, image, PDF, XPS) |
| `System.IO` | 1 | files, streams and paths |

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) |
| `document.Save(…)` | [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) |
| `new SVGSaveOptions { VectorizeText = true }` | [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) |
| `document.CreateElementNS(…)` | [Configure a local fonts lookup folder before loading an SVG, add a global text CSS rule, outline the text with SVGSaveOptions.VectorizeText, and save SVG.](configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999/configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999.cs) |
| `new Configuration()` | [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Configure a local fonts lookup folder before loading an SVG, add a global text CSS rule, outline the text with SVGSaveOptions.VectorizeText, and save SVG.](configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999/configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Create a Configuration before loading an SVG, set IUserAgentService.CharSet to match its input encoding, load the local document with that configuration, and save SVG.](create-a-configuration-before-loading-an-svg-set-iuseragentservice-charset-54986/create-a-configuration-before-loading-an-svg-set-iuseragentservice-charset-54986.cs) | `document.Save(…)`, `new Configuration()` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Loading untrusted SVG files with scripts and external resources restricted
- Setting fonts folders and user style sheets for consistent rendering
- Controlling network access while documents load

---

Updated 2026-12-07 · 3 examples · [↑ Root agents.md](../agents.md)
