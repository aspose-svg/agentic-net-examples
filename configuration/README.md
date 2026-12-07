# Configuration — Aspose.SVG for .NET C# Examples

> 3 C# examples for **configuration** with [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0: configuring the environment SVG documents load and render in (Configuration, services, sandboxing and user-agent settings). Each example was built, run and its output files checked on `net10.0`.

## Statistics

| Metric | Value |
|--------|-------|
| Examples | 3 |
| Aspose.SVG Version | 26.9.0 |
| Target Framework | net10.0 |
| Last Updated | 2026-12-07 |

## Real-World Use Cases

- Loading untrusted SVG files with scripts and external resources restricted
- Setting fonts folders and user style sheets for consistent rendering
- Controlling network access while documents load

## How to Run an Example

1. Create a console project and add the Aspose.SVG package:

   ```bash
   dotnet new console -n SvgExample
   cd SvgExample
   dotnet add package Aspose.SVG --version 26.9.0
   ```

   On Linux and macOS, use the `Aspose.SVG.Drawing.SkiaSharp` package instead.
2. Replace `Program.cs` with the example's `.cs` file.
3. Copy the sample input file(s) the example names from [`input/`](../input/) into the project folder.
4. Run `dotnet run`. The output files are written to the project folder.

The examples target `net10.0` and were built and run with Aspose.SVG 26.9.0.

## Sample Input Files

Examples that load a file such as `input.svg` or `image.png`, whether to read it or to change it and save a new file, use the sample files in the [`input/`](../input/) folder. Copy the file named in the code into the folder you run the example from: the project folder with `dotnet run`, or `bin\Debug\<framework>\` in Visual Studio (or set the file to *Copy to Output Directory*). The files in an example's `outputs/` folder are its results; a file there with an input's name (for example `input.svg`) is the changed version, not the original. Use the original from `input/`, because the examples look for its element ids (such as `rect1` or `circle1`).

## Examples

| Task | Outputs |
|------|---------|
| [Configure a local fonts lookup folder before loading an SVG, add a global text CSS rule, outline the text with SVGSaveOptions.VectorizeText, and save SVG.](configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999/configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999.cs) | [1 file(s)](configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999/outputs/) |
| [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) | [1 file(s)](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/outputs/) |
| [Create a Configuration before loading an SVG, set IUserAgentService.CharSet to match its input encoding, load the local document with that configuration, and save SVG.](create-a-configuration-before-loading-an-svg-set-iuseragentservice-charset-54986/create-a-configuration-before-loading-an-svg-set-iuseragentservice-charset-54986.cs) | [1 file(s)](create-a-configuration-before-loading-an-svg-set-iuseragentservice-charset-54986/outputs/) |

## Quick Reference

| API | Shown in |
|-----|----------|
| `new SVGDocument("input.svg")` | [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) |
| `document.Save(…)` | [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) |
| `new SVGSaveOptions { VectorizeText = true }` | [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) |
| `document.CreateElementNS(…)` | [Configure a local fonts lookup folder before loading an SVG, add a global text CSS rule, outline the text with SVGSaveOptions.VectorizeText, and save SVG.](configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999/configure-a-local-fonts-lookup-folder-before-loading-an-svg-add-a-global-t-54999.cs) |
| `new Configuration()` | [Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline its text with SVGSaveOptions.VectorizeText, and save SVG.](configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979/configure-iuseragentservice-fontssettings-setfontslookupfolder-before-load-54979.cs) |

## Related Categories

- [Documents](../documents/) — loading, saving and managing SVG documents and their external resources
- [Styles](../styles/) — styling SVG with CSS: style sheets, classes, inline styles and fonts
- [Text](../text/) — SVG text: fonts, text on a path, and converting text to outlines (VectorizeText)

## Resources

- [Aspose.SVG for .NET documentation](https://docs.aspose.com/svg/net/)
- [Aspose.SVG for .NET API reference](https://reference.aspose.com/svg/net/)
- [Aspose.SVG on NuGet](https://www.nuget.org/packages/Aspose.SVG)
- [Category agents.md](agents.md) — instructions for AI agents
- [Repository README](../README.md) — all categories

---

*3 examples · [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0 · Updated 2026-12-07*
