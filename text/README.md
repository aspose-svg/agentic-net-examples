# Text — Aspose.SVG for .NET C# Examples

> 29 C# examples for **text** with [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0: SVG text: fonts, text on a path, and converting text to outlines (VectorizeText). Each example was built, run and its output files checked on `net10.0`.

## Statistics

| Metric | Value |
|--------|-------|
| Examples | 29 |
| Aspose.SVG Version | 26.9.0 |
| Target Framework | net10.0 |
| Last Updated | 2026-12-07 |

## Real-World Use Cases

- Generating labels and captions in SVG graphics
- Converting text to paths so the SVG renders the same everywhere
- Placing text along curves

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
| [Convert an SVG document containing text to vector paths by enabling SVGSaveOptions.VectorizeText and save the SVG.](convert-an-svg-document-containing-text-to-vector-paths-by-enabling-svgsav-54546/convert-an-svg-document-containing-text-to-vector-paths-by-enabling-svgsav-54546.cs) | [1 file(s)](convert-an-svg-document-containing-text-to-vector-paths-by-enabling-svgsav-54546/outputs/) |
| [Convert an SVG document with text and shapes to vector paths by enabling SVGSaveOptions.VectorizeText and save the SVG.](convert-an-svg-document-with-text-and-shapes-to-vector-paths-by-enabling-s-54550/convert-an-svg-document-with-text-and-shapes-to-vector-paths-by-enabling-s-54550.cs) | [1 file(s)](convert-an-svg-document-with-text-and-shapes-to-vector-paths-by-enabling-s-54550/outputs/) |
| [Convert an SVG file with multiple text elements to vector paths using SVGSaveOptions.VectorizeText and store the SVG.](convert-an-svg-file-with-multiple-text-elements-to-vector-paths-using-svgs-54547/convert-an-svg-file-with-multiple-text-elements-to-vector-paths-using-svgs-54547.cs) | [1 file(s)](convert-an-svg-file-with-multiple-text-elements-to-vector-paths-using-svgs-54547/outputs/) |
| [Load an SVG, add a &lt;style&gt; block defining a text stroke, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the stroked SVG.](load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076/load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076.cs) | [1 file(s)](load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076/outputs/) |
| [Load an SVG, add an @font-face rule referencing a local font folder, apply the font to text, and save the SVG with its local font resources through a resource handler.](load-an-svg-add-an-font-face-rule-referencing-a-local-font-folder-apply-th-55066/load-an-svg-add-an-font-face-rule-referencing-a-local-font-folder-apply-th-55066.cs) | [1 file(s)](load-an-svg-add-an-font-face-rule-referencing-a-local-font-folder-apply-th-55066/outputs/) · [1 not included](load-an-svg-add-an-font-face-rule-referencing-a-local-font-folder-apply-th-55066/outputs/README.md) |
| [Load an SVG, append a &lt;style&gt; element defining font fallback rules, and save the modified SVG.](load-an-svg-append-a-style-element-defining-font-fallback-rules-and-save-t-55069/load-an-svg-append-a-style-element-defining-font-fallback-rules-and-save-t-55069.cs) | [1 file(s)](load-an-svg-append-a-style-element-defining-font-fallback-rules-and-save-t-55069/outputs/) |
| [Load an SVG, apply a blur filter to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the filtered SVG.](load-an-svg-apply-a-blur-filter-to-a-text-element-set-svgsaveoptions-vecto-55079/load-an-svg-apply-a-blur-filter-to-a-text-element-set-svgsaveoptions-vecto-55079.cs) | [1 file(s)](load-an-svg-apply-a-blur-filter-to-a-text-element-set-svgsaveoptions-vecto-55079/outputs/) |
| [Load an SVG, apply a contrast filter to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the high-contrast SVG.](load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086/load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086.cs) | [1 file(s)](load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086/outputs/) |
| [Load an SVG, apply a drop shadow filter to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the shadowed SVG.](load-an-svg-apply-a-drop-shadow-filter-to-vectorized-text-set-svgsaveoptio-55084/load-an-svg-apply-a-drop-shadow-filter-to-vectorized-text-set-svgsaveoptio-55084.cs) | [1 file(s)](load-an-svg-apply-a-drop-shadow-filter-to-vectorized-text-set-svgsaveoptio-55084/outputs/) |
| [Load an SVG, apply a gradient fill to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the gradient SVG.](load-an-svg-apply-a-gradient-fill-to-a-text-element-set-svgsaveoptions-vec-55082/load-an-svg-apply-a-gradient-fill-to-a-text-element-set-svgsaveoptions-vec-55082.cs) | [1 file(s)](load-an-svg-apply-a-gradient-fill-to-a-text-element-set-svgsaveoptions-vec-55082/outputs/) |
| [Load an SVG, apply a hue rotation filter to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the hue-adjusted SVG.](load-an-svg-apply-a-hue-rotation-filter-to-vectorized-text-set-svgsaveopti-55085/load-an-svg-apply-a-hue-rotation-filter-to-vectorized-text-set-svgsaveopti-55085.cs) | [1 file(s)](load-an-svg-apply-a-hue-rotation-filter-to-vectorized-text-set-svgsaveopti-55085/outputs/) |
| [Load an SVG, apply a mask to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the masked SVG.](load-an-svg-apply-a-mask-to-a-text-element-set-svgsaveoptions-vectorizetex-55081/load-an-svg-apply-a-mask-to-a-text-element-set-svgsaveoptions-vectorizetex-55081.cs) | [1 file(s)](load-an-svg-apply-a-mask-to-a-text-element-set-svgsaveoptions-vectorizetex-55081/outputs/) |
| [Load an SVG, apply a saturation increase to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the saturated SVG.](load-an-svg-apply-a-saturation-increase-to-vectorized-text-set-svgsaveopti-55087/load-an-svg-apply-a-saturation-increase-to-vectorized-text-set-svgsaveopti-55087.cs) | [1 file(s)](load-an-svg-apply-a-saturation-increase-to-vectorized-text-set-svgsaveopti-55087/outputs/) |
| [Load an SVG, apply opacity to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the resulting SVG.](load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080/load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080.cs) | [1 file(s)](load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080/outputs/) |
| [Load an SVG, create a styled text element with underline decoration, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the SVG.](load-an-svg-create-a-styled-text-element-with-underline-decoration-set-svg-55074/load-an-svg-create-a-styled-text-element-with-underline-decoration-set-svg-55074.cs) | [1 file(s)](load-an-svg-create-a-styled-text-element-with-underline-decoration-set-svg-55074/outputs/) |
| [Load an SVG, create a text element with a clip-path, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the clipped SVG.](load-an-svg-create-a-text-element-with-a-clip-path-set-svgsaveoptions-vect-55094/load-an-svg-create-a-text-element-with-a-clip-path-set-svgsaveoptions-vect-55094.cs) | [1 file(s)](load-an-svg-create-a-text-element-with-a-clip-path-set-svgsaveoptions-vect-55094/outputs/) |
| [Load an SVG, create a text element with a pattern fill, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the patterned SVG.](load-an-svg-create-a-text-element-with-a-pattern-fill-set-svgsaveoptions-v-55093/load-an-svg-create-a-text-element-with-a-pattern-fill-set-svgsaveoptions-v-55093.cs) | [1 file(s)](load-an-svg-create-a-text-element-with-a-pattern-fill-set-svgsaveoptions-v-55093/outputs/) |
| [Load an SVG, create a text element with a pattern stroke, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the patterned-stroke SVG.](load-an-svg-create-a-text-element-with-a-pattern-stroke-set-svgsaveoptions-55095/load-an-svg-create-a-text-element-with-a-pattern-stroke-set-svgsaveoptions-55095.cs) | [1 file(s)](load-an-svg-create-a-text-element-with-a-pattern-stroke-set-svgsaveoptions-55095/outputs/) |
| [Load an SVG, create a text element with a specific font family, add to root, and save SVG.](load-an-svg-create-a-text-element-with-a-specific-font-family-add-to-root-55072/load-an-svg-create-a-text-element-with-a-specific-font-family-add-to-root-55072.cs) | [1 file(s)](load-an-svg-create-a-text-element-with-a-specific-font-family-add-to-root-55072/outputs/) |
| [Load an SVG, create a text element with rotation transform, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the rotated SVG.](load-an-svg-create-a-text-element-with-rotation-transform-set-svgsaveoptio-55075/load-an-svg-create-a-text-element-with-rotation-transform-set-svgsaveoptio-55075.cs) | [1 file(s)](load-an-svg-create-a-text-element-with-rotation-transform-set-svgsaveoptio-55075/outputs/) |
| [Load an SVG, create multiple text elements with different embedded fonts, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the composite SVG.](load-an-svg-create-multiple-text-elements-with-different-embedded-fonts-se-55073/load-an-svg-create-multiple-text-elements-with-different-embedded-fonts-se-55073.cs) | [1 file(s)](load-an-svg-create-multiple-text-elements-with-different-embedded-fonts-se-55073/outputs/) · [4 not included](load-an-svg-create-multiple-text-elements-with-different-embedded-fonts-se-55073/outputs/README.md) |
| [Load an SVG, embed multiple custom fonts via @font-face, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the multi-font SVG.](load-an-svg-embed-multiple-custom-fonts-via-font-face-set-svgsaveoptions-v-55068/load-an-svg-embed-multiple-custom-fonts-via-font-face-set-svgsaveoptions-v-55068.cs) | [1 not included](load-an-svg-embed-multiple-custom-fonts-via-font-face-set-svgsaveoptions-v-55068/outputs/README.md) |
| [Load an SVG, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, scale the text using a transform attribute, and save the scaled SVG.](load-an-svg-set-svgsaveoptions-vectorizetext-to-true-for-svgdocument-save-55088/load-an-svg-set-svgsaveoptions-vectorizetext-to-true-for-svgdocument-save-55088.cs) | [1 file(s)](load-an-svg-set-svgsaveoptions-vectorizetext-to-true-for-svgdocument-save-55088/outputs/) |
| [Load an SVG, set VectorizeText = true on SVGSaveOptions, and save the vectorized SVG.](load-an-svg-set-vectorizetext-true-on-svgsaveoptions-and-save-the-vectorized-svg/load-an-svg-set-vectorizetext-true-on-svgsaveoptions-and-save-the-vectorized-svg.cs) | [1 file(s)](load-an-svg-set-vectorizetext-true-on-svgsaveoptions-and-save-the-vectorized-svg/outputs/) |
| [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) | [1 file(s)](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/outputs/) |
| [Process an SVG logo containing text elements, set SVGSaveOptions.VectorizeText to true, and export the fully vectorized SVG.](process-an-svg-logo-containing-text-elements-set-svgsaveoptions-vectorizet-54551/process-an-svg-logo-containing-text-elements-set-svgsaveoptions-vectorizet-54551.cs) | [1 file(s)](process-an-svg-logo-containing-text-elements-set-svgsaveoptions-vectorizet-54551/outputs/) |
| [Transform an SVG diagram with embedded fonts to pure vector paths by enabling SVGSaveOptions.VectorizeText and save the SVG.](transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548/transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548.cs) | [1 file(s)](transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548/outputs/) · [2 not included](transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548/outputs/README.md) |
| [Transform an SVG infographic with multiple text blocks into vector paths using SVGSaveOptions.VectorizeText and save the output SVG.](transform-an-svg-infographic-with-multiple-text-blocks-into-vector-paths-u-54552/transform-an-svg-infographic-with-multiple-text-blocks-into-vector-paths-u-54552.cs) | [1 file(s)](transform-an-svg-infographic-with-multiple-text-blocks-into-vector-paths-u-54552/outputs/) |
| [Use the SVG Builder API to add a text element with specific font settings and save as builder_text.svg.](use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678/use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678.cs) | [1 file(s)](use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678/outputs/) |

> **Not included:** 8 output file(s) of 4 example(s) are not in this repository: font files, and SVGs that embed a font as base64 data, because fonts copied from Windows may not be redistributed. The code is complete; running the example creates the missing files with the fonts on your computer. Follow the *not included* link for the file names.

## Quick Reference

| API | Shown in |
|-----|----------|
| `new SVGDocument("input.svg")` | [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) |
| `new SVGDocument()` | [Use the SVG Builder API to add a text element with specific font settings and save as builder_text.svg.](use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678/use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678.cs) |
| `document.Save(…)` | [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) |
| `new SVGSVGElementBuilder()` | [Use the SVG Builder API to add a text element with specific font settings and save as builder_text.svg.](use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678/use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678.cs) |
| `new SVGSaveOptions { VectorizeText = true }` | [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) |
| `document.GetElementById(…)` | [Load an SVG, apply a contrast filter to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the high-contrast SVG.](load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086/load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086.cs) |
| `document.CreateElementNS(…)` | [Load an SVG, add a &lt;style&gt; block defining a text stroke, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the stroked SVG.](load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076/load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076.cs) |
| `element.SetAttribute(…)` | [Load an SVG, apply opacity to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the resulting SVG.](load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080/load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080.cs) |
| `new Configuration()` | [Transform an SVG diagram with embedded fonts to pure vector paths by enabling SVGSaveOptions.VectorizeText and save the SVG.](transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548/transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548.cs) |

## Common Mistakes

**When accessing elements returned by SVGDocument.RootElement.GetElementsByTagName, use the collection indexer instead of a non‑existent Item method.**

```csharp
// Wrong
defs = defsList.Item(0) as SVGElement;
// Right
defs = defsList[0] as SVGElement;
```

**Do not use the non‑existent `Count` property on the `HTMLCollection` returned by `GetElementsByTagName`; use its `Length` property instead.**

```csharp
// Wrong
document.RootElement.GetElementsByTagName("defs").Count > 0
// Right
var defsCollection = document.RootElement.GetElementsByTagName("defs");
bool hasDefs = defsCollection.Length > 0;
```

**Do not use the fluent `Filter` extension on an SVG element; it is only defined for builder types that implement `IAttributeSetter`/`IPresentationAttributeSetter`. Use `SetAttribute` to assign a filter to an element.**

```csharp
// Wrong
textElement.Filter(f => f.FilterId("contrastFilter"));
// Right
textElement.SetAttribute("filter", "url(#contrastFilter)");
```

**To set the textual content of an SVG &lt;text&gt; element, assign to the TextContent property of the built SVGTextElement; the builder does not expose a Text method.**

```csharp
// Wrong
textBuilder.AddText(t => t.Text("Clipped"));
// Right
SVGTextElement textElement = (SVGTextElement)textBuilder.Build(document);
textElement.TextContent = "Clipped";
```

## Related Categories

- [Styles](../styles/) — styling SVG with CSS: style sheets, classes, inline styles and fonts
- [Conversion](../conversion/) — converting and rendering SVG to raster images, PDF and XPS, and vectorizing raster images to SVG
- [Paths](../paths/) — creating and editing SVG paths and basic shapes

## Resources

- [Aspose.SVG for .NET documentation](https://docs.aspose.com/svg/net/)
- [Aspose.SVG for .NET API reference](https://reference.aspose.com/svg/net/)
- [Aspose.SVG on NuGet](https://www.nuget.org/packages/Aspose.SVG)
- [Category agents.md](agents.md) — instructions for AI agents
- [Repository README](../README.md) — all categories

---

*29 examples · [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0 · Updated 2026-12-07*
