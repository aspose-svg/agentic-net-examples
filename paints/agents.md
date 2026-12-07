---
category: paints
display_name: Paints
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 30
generated: 2026-12-07
parent: ../agents.md
---

# Paints

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Paints**: fills, strokes and patterns of SVG elements.

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Paints** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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

The most common workflow in this category: **Create → build with the Builder API → Save**.

## Namespaces Used

| Namespace | Examples | Purpose |
|-----------|----------|---------|
| `Aspose.Svg` | 30 | SVGDocument and the SVG element types |
| `System` | 30 | Console, Math, exceptions |
| `Aspose.Svg.Builder` | 25 | fluent SVG Builder API |
| `System.Drawing` | 22 | Color for the builder API |
| `Aspose.Svg.Dom` | 2 | DOM nodes, elements and attributes |
| `Aspose.Svg.Drawing` | 1 | Aspose.SVG drawing types |
| `System.IO` | 1 | files, streams and paths |

## Common Mistakes

Verified corrections learned while generating this category:

### When setting a fill colour, use the overload that accepts a System.Drawing.Color instead of a string literal.

❌ Wrong:
```csharp
.Fill("#00AAFF")
```

✅ Right:
```csharp
.Fill(Color.FromArgb(0, 170, 255))
```

### When configuring a shape's fill with a PaintBuilder, use the Fill overload that takes an Action&lt;SVGFill&gt; and call PaintServerId(paintBuilder.Build()) inside the delegate; do not use a lambda that merely returns the PaintBuilder.

❌ Wrong:
```csharp
.Fill(_ => paintBuilder)
```

✅ Right:
```csharp
.Fill(p => { p.PaintServerId(paintBuilder.Build()); })
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument()` | [Create reusable "waves" pattern, reference it in multiple shapes' fills, and output the SVG.](create-reusable-waves-pattern-reference-it-in-multiple-shapes-fills-and-ou-55050/create-reusable-waves-pattern-reference-it-in-multiple-shapes-fills-and-ou-55050.cs) |
| `document.Save(…)` | [Create reusable "waves" pattern, reference it in multiple shapes' fills, and output the SVG.](create-reusable-waves-pattern-reference-it-in-multiple-shapes-fills-and-ou-55050/create-reusable-waves-pattern-reference-it-in-multiple-shapes-fills-and-ou-55050.cs) |
| `new SVGSVGElementBuilder()` | [Create reusable "waves" pattern, reference it in multiple shapes' fills, and output the SVG.](create-reusable-waves-pattern-reference-it-in-multiple-shapes-fills-and-ou-55050/create-reusable-waves-pattern-reference-it-in-multiple-shapes-fills-and-ou-55050.cs) |
| `document.CreateElementNS(…)` | [Apply a linear gradient to a polyline stroke while keeping its fill solid, then save SVG.](apply-a-linear-gradient-to-a-polyline-stroke-while-keeping-its-fill-solid-55051/apply-a-linear-gradient-to-a-polyline-stroke-while-keeping-its-fill-solid-55051.cs) |
| `element.SetAttribute(…)` | [Apply a linear gradient to a polyline stroke while keeping its fill solid, then save SVG.](apply-a-linear-gradient-to-a-polyline-stroke-while-keeping-its-fill-solid-55051/apply-a-linear-gradient-to-a-polyline-stroke-while-keeping-its-fill-solid-55051.cs) |
| `element.Style.SetProperty(…)` | [Apply a linear gradient to a polyline stroke while keeping its fill solid, then save SVG.](apply-a-linear-gradient-to-a-polyline-stroke-while-keeping-its-fill-solid-55051/apply-a-linear-gradient-to-a-polyline-stroke-while-keeping-its-fill-solid-55051.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Add a pattern with PaintBuilder, reference it via PaintServerId for fill and stroke of a shape, then save.](add-a-pattern-with-paintbuilder-reference-it-via-paintserverid-for-fill-an-55058/add-a-pattern-with-paintbuilder-reference-it-via-paintserverid-for-fill-an-55058.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Apply a linear gradient to a polyline stroke while keeping its fill solid, then save SVG.](apply-a-linear-gradient-to-a-polyline-stroke-while-keeping-its-fill-solid-55051/apply-a-linear-gradient-to-a-polyline-stroke-while-keeping-its-fill-solid-55051.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Apply a linear gradient to text fill while using a solid stroke, then save the SVG file.](apply-a-linear-gradient-to-text-fill-while-using-a-solid-stroke-then-save-55061/apply-a-linear-gradient-to-text-fill-while-using-a-solid-stroke-then-save-55061.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Apply a pattern fill to a path element while using a solid stroke color, and generate SVG.](apply-a-pattern-fill-to-a-path-element-while-using-a-solid-stroke-color-an-55046/apply-a-pattern-fill-to-a-path-element-while-using-a-solid-stroke-color-an-55046.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build a red‑to‑blue linear gradient using PaintBuilder, apply to path stroke, and write SVG.](build-a-red-to-blue-linear-gradient-using-paintbuilder-apply-to-path-strok-55040/build-a-red-to-blue-linear-gradient-using-paintbuilder-apply-to-path-strok-55040.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build an SVG applying a pattern defined with AddPattern to one shape and a gradient to another; save the resulting artifact to a local file.](build-an-svg-applying-a-pattern-defined-with-addpattern-to-one-shape-and-a-55048/build-an-svg-applying-a-pattern-defined-with-addpattern-to-one-shape-and-a-55048.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build an SVG where a rectangle uses a pattern fill and a circle uses gradient fill, then save.](build-an-svg-where-a-rectangle-uses-a-pattern-fill-and-a-circle-uses-gradi-55057/build-an-svg-where-a-rectangle-uses-a-pattern-fill-and-a-circle-uses-gradi-55057.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build an SVG with a shape having both pattern fill and gradient stroke, then generate file.](build-an-svg-with-a-shape-having-both-pattern-fill-and-gradient-stroke-the-55064/build-an-svg-with-a-shape-having-both-pattern-fill-and-gradient-stroke-the-55064.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Combine a pattern fill on one shape and a linear gradient on another within a single SVG; save the resulting artifact to a local file.](combine-a-pattern-fill-on-one-shape-and-a-linear-gradient-on-another-withi-55042/combine-a-pattern-fill-on-one-shape-and-a-linear-gradient-on-another-withi-55042.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Combine fluent builder calls to set fill pattern, stroke gradient, and opacity on a shape, then generate SVG.](combine-fluent-builder-calls-to-set-fill-pattern-stroke-gradient-and-opaci-55056/combine-fluent-builder-calls-to-set-fill-pattern-stroke-gradient-and-opaci-55056.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Configure a circle's fill with a gradient and its stroke with a pattern using PaintBuilder, then save.](configure-a-circle-s-fill-with-a-gradient-and-its-stroke-with-a-pattern-us-55053/configure-a-circle-s-fill-with-a-gradient-and-its-stroke-with-a-pattern-us-55053.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Configure a shape's fill using PaintServerId referencing a gradient, set solid stroke color, then save SVG.](configure-a-shape-s-fill-using-paintserverid-referencing-a-gradient-set-so-55063/configure-a-shape-s-fill-using-paintserverid-referencing-a-gradient-set-so-55063.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a gradient transitioning from transparent to opaque, apply to rectangle fill, and save SVG.](create-a-gradient-transitioning-from-transparent-to-opaque-apply-to-rectan-55055/create-a-gradient-transitioning-from-transparent-to-opaque-apply-to-rectan-55055.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a gradient with custom stop colors, apply it to a polygon stroke, and output the SVG.](create-a-gradient-with-custom-stop-colors-apply-it-to-a-polygon-stroke-and-55059/create-a-gradient-with-custom-stop-colors-apply-it-to-a-polygon-stroke-and-55059.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a pattern, reference it in a rectangle fill, and output the SVG file.](create-a-pattern-reference-it-in-a-rectangle-fill-and-output-the-svg-file/create-a-pattern-reference-it-in-a-rectangle-fill-and-output-the-svg-file.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a visible SVG line, define a linear gradient in defs, reference it from the line's stroke with PaintBuilder, and save SVG.](create-a-visible-svg-line-define-a-linear-gradient-in-defs-reference-it-fr-55044/create-a-visible-svg-line-define-a-linear-gradient-in-defs-reference-it-fr-55044.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create reusable "dots" pattern, reference it via PaintServerId in a polygon fill, then save.](create-reusable-dots-pattern-reference-it-via-paintserverid-in-a-polygon-f-55039/create-reusable-dots-pattern-reference-it-via-paintserverid-in-a-polygon-f-55039.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create reusable "waves" pattern, reference it in multiple shapes' fills, and output the SVG.](create-reusable-waves-pattern-reference-it-in-multiple-shapes-fills-and-ou-55050/create-reusable-waves-pattern-reference-it-in-multiple-shapes-fills-and-ou-55050.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create two distinct patterns, apply one to a rectangle and the other to a circle, then output SVG.](create-two-distinct-patterns-apply-one-to-a-rectangle-and-the-other-to-a-c-55045/create-two-distinct-patterns-apply-one-to-a-rectangle-and-the-other-to-a-c-55045.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a diagonal stripe pattern with PaintBuilder, fill a circle, and output the SVG.](define-a-diagonal-stripe-pattern-with-paintbuilder-fill-a-circle-and-outpu-55038/define-a-diagonal-stripe-pattern-with-paintbuilder-fill-a-circle-and-outpu-55038.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a gradient with PaintBuilder, assign it to multiple shapes' fills, and save the combined SVG.](define-a-gradient-with-paintbuilder-assign-it-to-multiple-shapes-fills-and-55065/define-a-gradient-with-paintbuilder-assign-it-to-multiple-shapes-fills-and-55065.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a linear gradient with offset stops, use PaintServerId for text fill, and save SVG.](define-a-linear-gradient-with-offset-stops-use-paintserverid-for-text-fill-55047/define-a-linear-gradient-with-offset-stops-use-paintserverid-for-text-fill-55047.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Define a pattern, apply it to a path element, and output the resulting SVG file.](define-a-pattern-apply-it-to-a-path-element-and-output-the-resulting-svg-file/define-a-pattern-apply-it-to-a-path-element-and-output-the-resulting-svg-file.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a pattern containing an image with a local file reference in defs, apply it to a rectangle fill, and save SVG with its local resources.](define-a-pattern-containing-an-image-with-a-local-file-reference-in-defs-a-55052/define-a-pattern-containing-an-image-with-a-local-file-reference-in-defs-a-55052.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Define a pattern repeating a small star shape, fill a complex path, and generate the SVG document.](define-a-pattern-repeating-a-small-star-shape-fill-a-complex-path-and-gene-55060/define-a-pattern-repeating-a-small-star-shape-fill-a-complex-path-and-gene-55060.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a reusable pattern containing circles and squares in defs through nested builder calls, apply its PaintServerId to an ellipse fill, and save SVG.](define-a-reusable-pattern-containing-circles-and-squares-in-defs-through-n-55043/define-a-reusable-pattern-containing-circles-and-squares-in-defs-through-n-55043.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a three‑stop linear gradient, assign it to rectangle fill, and generate SVG document.](define-a-three-stop-linear-gradient-assign-it-to-rectangle-fill-and-genera-55041/define-a-three-stop-linear-gradient-assign-it-to-rectangle-fill-and-genera-55041.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Fluently chain configuration to set rectangle fill pattern and stroke color in one statement, then save.](fluently-chain-configuration-to-set-rectangle-fill-pattern-and-stroke-colo-55049/fluently-chain-configuration-to-set-rectangle-fill-pattern-and-stroke-colo-55049.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Insert a pattern definition into an SVG and apply it to an element, then save the SVG.](insert-a-pattern-definition-into-an-svg-and-apply-it-to-an-element-then-sa-54617/insert-a-pattern-definition-into-an-svg-and-apply-it-to-an-element-then-sa-54617.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Instantiate PaintBuilder, add a star pattern, fill a rectangle, and save the SVG file.](instantiate-paintbuilder-add-a-star-pattern-fill-a-rectangle-and-save-the-55037/instantiate-paintbuilder-add-a-star-pattern-fill-a-rectangle-and-save-the-55037.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Setting fill and stroke styles on generated graphics
- Filling shapes and text with patterns
- Changing stroke widths, dash arrays and line caps in bulk

---

Updated 2026-12-07 · 30 examples · [↑ Root agents.md](../agents.md)
