---
category: text
display_name: Text
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 29
generated: 2026-12-07
parent: ../agents.md
---

# Text

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Text**: SVG text: fonts, text on a path, and converting text to outlines (VectorizeText).

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Text** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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
| `Aspose.Svg` | 29 | SVGDocument and the SVG element types |
| `System` | 27 | Console, Math, exceptions |
| `Aspose.Svg.Saving` | 26 | save options (SVG, image, PDF, XPS) |
| `Aspose.Svg.Builder` | 10 | fluent SVG Builder API |
| `Aspose.Svg.Services` | 5 | configuration services (fonts, user agent, network) |
| `System.IO` | 4 | files, streams and paths |
| `Aspose.Svg.Filters` | 3 | filter primitives |
| `Aspose.Svg.Dom` | 3 | DOM nodes, elements and attributes |
| `Aspose.Svg.Drawing` | 2 | Aspose.SVG drawing types |
| `System.Drawing` | 2 | Color for the builder API |
| `Aspose.Svg.Saving.ResourceHandlers` | 1 | resource handlers for saving |
| `System.Text` | 1 | StringBuilder, encodings |

## Common Mistakes

Verified corrections learned while generating this category:

### When accessing elements returned by SVGDocument.RootElement.GetElementsByTagName, use the collection indexer instead of a non‑existent Item method.

❌ Wrong:
```csharp
defs = defsList.Item(0) as SVGElement;
```

✅ Right:
```csharp
defs = defsList[0] as SVGElement;
```

### Do not use the non‑existent `Count` property on the `HTMLCollection` returned by `GetElementsByTagName`; use its `Length` property instead.

❌ Wrong:
```csharp
document.RootElement.GetElementsByTagName("defs").Count > 0
```

✅ Right:
```csharp
var defsCollection = document.RootElement.GetElementsByTagName("defs");
bool hasDefs = defsCollection.Length > 0;
```

### Do not use the fluent `Filter` extension on an SVG element; it is only defined for builder types that implement `IAttributeSetter`/`IPresentationAttributeSetter`. Use `SetAttribute` to assign a filter to an element.

❌ Wrong:
```csharp
textElement.Filter(f => f.FilterId("contrastFilter"));
```

✅ Right:
```csharp
textElement.SetAttribute("filter", "url(#contrastFilter)");
```

### To set the textual content of an SVG &lt;text&gt; element, assign to the TextContent property of the built SVGTextElement; the builder does not expose a Text method.

❌ Wrong:
```csharp
textBuilder.AddText(t => t.Text("Clipped"));
```

✅ Right:
```csharp
SVGTextElement textElement = (SVGTextElement)textBuilder.Build(document);
textElement.TextContent = "Clipped";
```

### Iterate over an Aspose.Svg.HTMLCollection with an int index (or cast) because the collection is indexed by int, not by uint.

❌ Wrong:
```csharp
for (uint i = 0; i < textElements.Length; i++) { var text = textElements.Item(i) as SVGTextElement; }
```

✅ Right:
```csharp
for (int i = 0; i < textElements.Length; i++) { var text = textElements[i] as SVGTextElement; }
```

### Do not invoke SVGBuilderExtensions.AddStyle&lt;TBuilder&gt; on an SVG element instance; the method requires a builder type that implements ISVGElementBuilder (or IShapeContentElementBuilder). Use a style element created via CreateElementNS and append it, or obtain a builder from the element before calling AddStyle.

❌ Wrong:
```csharp
document.RootElement.AddStyle(s => s.AddRule("text", r => r.Stroke(Color.Red).StrokeWidth(2)))
```

✅ Right:
```csharp
var style = (SVGElement)document.CreateElementNS("http://www.w3.org/2000/svg", "style");
style.TextContent = "text { stroke: red; stroke-width: 2; fill: navy; }";
document.RootElement.AppendChild(style);
```

### When accessing elements of an Aspose.Svg.HTMLCollection, use the indexer [] instead of the non‑existent Item method.

❌ Wrong:
```csharp
var defs = document.RootElement.GetElementsByTagName("defs").Item(0) as Aspose.Svg.SVGDefsElement;
```

✅ Right:
```csharp
var defsCollection = document.RootElement.GetElementsByTagName("defs");
SVGDefsElement defs = defsCollection[0] as SVGDefsElement;
```

### Avoid the usage that caused CS0311: The type 'Aspose.Svg.SVGSVGElement' cannot be used as type parameter 'TBuilder' in the generic type or method 'SVGBuilderExtensions.AddStyle&lt;TBuilder&gt;(TBuilder, Action&lt;SVGStyleElementBuilder&gt;)'. There

❌ Wrong:
```csharp
using System.IO;
using System.Drawing;
using Aspose.Svg.DataTypes;
// -----------------------------------------------------------------
```

✅ Right:
```csharp
using Aspose.Svg.Filters;
// ---------------------------------------------------------------
// 1. Create a <defs> element (if not already present)
// ---------------------------------------------------------------
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) |
| `new SVGDocument()` | [Use the SVG Builder API to add a text element with specific font settings and save as builder_text.svg.](use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678/use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678.cs) |
| `document.Save(…)` | [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) |
| `new SVGSVGElementBuilder()` | [Use the SVG Builder API to add a text element with specific font settings and save as builder_text.svg.](use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678/use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678.cs) |
| `new SVGSaveOptions { VectorizeText = true }` | [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) |
| `document.GetElementById(…)` | [Load an SVG, apply a contrast filter to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the high-contrast SVG.](load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086/load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086.cs) |
| `document.CreateElementNS(…)` | [Load an SVG, add a &lt;style&gt; block defining a text stroke, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the stroked SVG.](load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076/load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076.cs) |
| `element.SetAttribute(…)` | [Load an SVG, apply opacity to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the resulting SVG.](load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080/load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080.cs) |
| `new Configuration()` | [Transform an SVG diagram with embedded fonts to pure vector paths by enabling SVGSaveOptions.VectorizeText and save the SVG.](transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548/transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Convert an SVG document containing text to vector paths by enabling SVGSaveOptions.VectorizeText and save the SVG.](convert-an-svg-document-containing-text-to-vector-paths-by-enabling-svgsav-54546/convert-an-svg-document-containing-text-to-vector-paths-by-enabling-svgsav-54546.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Convert an SVG document with text and shapes to vector paths by enabling SVGSaveOptions.VectorizeText and save the SVG.](convert-an-svg-document-with-text-and-shapes-to-vector-paths-by-enabling-s-54550/convert-an-svg-document-with-text-and-shapes-to-vector-paths-by-enabling-s-54550.cs) | `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Convert an SVG file with multiple text elements to vector paths using SVGSaveOptions.VectorizeText and store the SVG.](convert-an-svg-file-with-multiple-text-elements-to-vector-paths-using-svgs-54547/convert-an-svg-file-with-multiple-text-elements-to-vector-paths-using-svgs-54547.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, add a &lt;style&gt; block defining a text stroke, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the stroked SVG.](load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076/load-an-svg-add-a-style-block-defining-a-text-stroke-set-svgsaveoptions-ve-55076.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, add an @font-face rule referencing a local font folder, apply the font to text, and save the SVG with its local font resources through a resource handler.](load-an-svg-add-an-font-face-rule-referencing-a-local-font-folder-apply-th-55066/load-an-svg-add-an-font-face-rule-referencing-a-local-font-folder-apply-th-55066.cs) | `document.Save(…)`, `new Configuration()` |
| [Load an SVG, append a &lt;style&gt; element defining font fallback rules, and save the modified SVG.](load-an-svg-append-a-style-element-defining-font-fallback-rules-and-save-t-55069/load-an-svg-append-a-style-element-defining-font-fallback-rules-and-save-t-55069.cs) | `document.Save(…)`, `new SVGSVGElementBuilder()`, `document.CreateElementNS(…)` |
| [Load an SVG, apply a blur filter to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the filtered SVG.](load-an-svg-apply-a-blur-filter-to-a-text-element-set-svgsaveoptions-vecto-55079/load-an-svg-apply-a-blur-filter-to-a-text-element-set-svgsaveoptions-vecto-55079.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, apply a contrast filter to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the high-contrast SVG.](load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086/load-an-svg-apply-a-contrast-filter-to-vectorized-text-set-svgsaveoptions-55086.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, apply a drop shadow filter to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the shadowed SVG.](load-an-svg-apply-a-drop-shadow-filter-to-vectorized-text-set-svgsaveoptio-55084/load-an-svg-apply-a-drop-shadow-filter-to-vectorized-text-set-svgsaveoptio-55084.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, apply a gradient fill to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the gradient SVG.](load-an-svg-apply-a-gradient-fill-to-a-text-element-set-svgsaveoptions-vec-55082/load-an-svg-apply-a-gradient-fill-to-a-text-element-set-svgsaveoptions-vec-55082.cs) | `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }`, `document.CreateElementNS(…)` |
| [Load an SVG, apply a hue rotation filter to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the hue-adjusted SVG.](load-an-svg-apply-a-hue-rotation-filter-to-vectorized-text-set-svgsaveopti-55085/load-an-svg-apply-a-hue-rotation-filter-to-vectorized-text-set-svgsaveopti-55085.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, apply a mask to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the masked SVG.](load-an-svg-apply-a-mask-to-a-text-element-set-svgsaveoptions-vectorizetex-55081/load-an-svg-apply-a-mask-to-a-text-element-set-svgsaveoptions-vectorizetex-55081.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, apply a saturation increase to vectorized text, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the saturated SVG.](load-an-svg-apply-a-saturation-increase-to-vectorized-text-set-svgsaveopti-55087/load-an-svg-apply-a-saturation-increase-to-vectorized-text-set-svgsaveopti-55087.cs) | `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }`, `document.CreateElementNS(…)` |
| [Load an SVG, apply opacity to a text element, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the resulting SVG.](load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080/load-an-svg-apply-opacity-to-a-text-element-set-svgsaveoptions-vectorizete-55080.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, create a styled text element with underline decoration, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the SVG.](load-an-svg-create-a-styled-text-element-with-underline-decoration-set-svg-55074/load-an-svg-create-a-styled-text-element-with-underline-decoration-set-svg-55074.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, create a text element with a clip-path, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the clipped SVG.](load-an-svg-create-a-text-element-with-a-clip-path-set-svgsaveoptions-vect-55094/load-an-svg-create-a-text-element-with-a-clip-path-set-svgsaveoptions-vect-55094.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, create a text element with a pattern fill, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the patterned SVG.](load-an-svg-create-a-text-element-with-a-pattern-fill-set-svgsaveoptions-v-55093/load-an-svg-create-a-text-element-with-a-pattern-fill-set-svgsaveoptions-v-55093.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Load an SVG, create a text element with a pattern stroke, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the patterned-stroke SVG.](load-an-svg-create-a-text-element-with-a-pattern-stroke-set-svgsaveoptions-55095/load-an-svg-create-a-text-element-with-a-pattern-stroke-set-svgsaveoptions-55095.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, create a text element with a specific font family, add to root, and save SVG.](load-an-svg-create-a-text-element-with-a-specific-font-family-add-to-root-55072/load-an-svg-create-a-text-element-with-a-specific-font-family-add-to-root-55072.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, create a text element with rotation transform, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the rotated SVG.](load-an-svg-create-a-text-element-with-rotation-transform-set-svgsaveoptio-55075/load-an-svg-create-a-text-element-with-rotation-transform-set-svgsaveoptio-55075.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, create multiple text elements with different embedded fonts, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the composite SVG.](load-an-svg-create-multiple-text-elements-with-different-embedded-fonts-se-55073/load-an-svg-create-multiple-text-elements-with-different-embedded-fonts-se-55073.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, embed multiple custom fonts via @font-face, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the multi-font SVG.](load-an-svg-embed-multiple-custom-fonts-via-font-face-set-svgsaveoptions-v-55068/load-an-svg-embed-multiple-custom-fonts-via-font-face-set-svgsaveoptions-v-55068.cs) | `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }`, `document.CreateElementNS(…)` |
| [Load an SVG, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, scale the text using a transform attribute, and save the scaled SVG.](load-an-svg-set-svgsaveoptions-vectorizetext-to-true-for-svgdocument-save-55088/load-an-svg-set-svgsaveoptions-vectorizetext-to-true-for-svgdocument-save-55088.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Load an SVG, set VectorizeText = true on SVGSaveOptions, and save the vectorized SVG.](load-an-svg-set-vectorizetext-true-on-svgsaveoptions-and-save-the-vectorized-svg/load-an-svg-set-vectorizetext-true-on-svgsaveoptions-and-save-the-vectorized-svg.cs) | `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Process an SVG logo containing text elements, set SVGSaveOptions.VectorizeText to true, and export the fully vectorized SVG.](process-an-svg-logo-containing-text-elements-set-svgsaveoptions-vectorizet-54551/process-an-svg-logo-containing-text-elements-set-svgsaveoptions-vectorizet-54551.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Transform an SVG diagram with embedded fonts to pure vector paths by enabling SVGSaveOptions.VectorizeText and save the SVG.](transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548/transform-an-svg-diagram-with-embedded-fonts-to-pure-vector-paths-by-enabl-54548.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Transform an SVG infographic with multiple text blocks into vector paths using SVGSaveOptions.VectorizeText and save the output SVG.](transform-an-svg-infographic-with-multiple-text-blocks-into-vector-paths-u-54552/transform-an-svg-infographic-with-multiple-text-blocks-into-vector-paths-u-54552.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSaveOptions { VectorizeText = true }` |
| [Use the SVG Builder API to add a text element with specific font settings and save as builder_text.svg.](use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678/use-the-svg-builder-api-to-add-a-text-element-with-specific-font-settings-54678.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Generating labels and captions in SVG graphics
- Converting text to paths so the SVG renders the same everywhere
- Placing text along curves

---

Updated 2026-12-07 · 29 examples · [↑ Root agents.md](../agents.md)
