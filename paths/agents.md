---
category: paths
display_name: Paths
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 35
generated: 2026-12-07
parent: ../agents.md
---

# Paths

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Paths**: creating and editing SVG paths and basic shapes.

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Paths** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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
| `Aspose.Svg` | 35 | SVGDocument and the SVG element types |
| `System` | 33 | Console, Math, exceptions |
| `Aspose.Svg.Builder` | 31 | fluent SVG Builder API |
| `System.Drawing` | 31 | Color for the builder API |
| `Aspose.Svg.Saving` | 2 | save options (SVG, image, PDF, XPS) |
| `Aspose.Svg.Saving.ResourceHandlers` | 2 | resource handlers for saving |
| `System.IO` | 2 | files, streams and paths |
| `System.Linq` | 2 | LINQ queries |

## Common Mistakes

Verified corrections learned while generating this category:

### After building a path element, attach it to the SVG root using AppendChild; do not use the Build overload that expects a parent element.

❌ Wrong:
```csharp
.Build(svg);
```

✅ Right:
```csharp
var pathElement = new SVGPathElementBuilder(...).Build(document);
svg.AppendChild(pathElement);
```

### Avoid the usage that caused CS1503: Argument 1: cannot convert from 'Aspose.Svg.Builder.PathBuilder' to 'string'

❌ Wrong:
```csharp
using System;
using System.IO;
// Build the path data: move to (20,20) then a cubic Bézier curve, then close.
// The string that will be placed in the 'd' attribute.
```

✅ Right:
```csharp
// Build the path data: move to (20,20), cubic Bézier curve, then close.
// Convert the built commands to a string for the 'd' attribute.
.D(pb => pb.AddPathSegment(d))   // assign the generated path data
.Fill(f => f.None())            // no fill
```

### Avoid the usage that caused CS1061: 'PathBuilder' does not contain a definition for 'D' and no accessible extension method 'D' accepting a first argument of type 'PathBuilder' could be found (are you missing a using directive or an asse

❌ Wrong:
```csharp
using System.IO;
.M(50, 250)                         // Move to
.C(150, 50, 250, 50, 350, 250)      // Cubic Bézier curve
.L(350, 250)                         // Line to (redundant, keeps point)
```

✅ Right:
```csharp
.M(50, 250)                                   // Move to
.C(150, 50, 250, 50, 350, 250)                // Cubic Bézier curve
.L(350, 250)                                   // Line to (redundant, keeps point)
.A(50, 50, 0, false, true, 300, 200)          // Arc (largeArcFlag, sweepFlag)
```

### When creating a &lt;path&gt; element with SVGPathElementBuilder, pass the Document to Build, not the SVG root element.

❌ Wrong:
```csharp
.Build(svg);
```

✅ Right:
```csharp
.Build(document);
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load an SVG, edit a path's d attribute, and save the document to a memory stream; write the resulting stream bytes to a local SVG file.](load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714/load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714.cs) |
| `new SVGDocument()` | [Add a C segment using the C method with appropriate control points; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904/add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904.cs) |
| `document.Save(…)` | [Load a local SVG file, edit path data of a specific &lt;path&gt; element, and save.](load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save/load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save.cs) |
| `new SVGSVGElementBuilder()` | [Add a C segment using the C method with appropriate control points; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904/add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904.cs) |
| `element.SetAttribute(…)` | [Load a local SVG file, edit path data of a specific &lt;path&gt; element, and save.](load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save/load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Add a C segment using the C method with appropriate control points; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904/add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Append an Arc segment by calling the A method with radius and angle parameters; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](append-an-arc-segment-by-calling-the-a-method-with-radius-and-angle-parame-54906/append-an-arc-segment-by-calling-the-a-method-with-radius-and-angle-parame-54906.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Apply fluent chaining while creating a path with M, L, and Z; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](apply-fluent-chaining-while-creating-a-path-with-m-l-and-z-assign-pathbuil-54913/apply-fluent-chaining-while-creating-a-path-with-m-l-and-z-assign-pathbuil-54913.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Attach multiple PathBuilder instances to separate &lt;path&gt; elements within the same SVG document; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](attach-multiple-pathbuilder-instances-to-separate-path-elements-within-the-54923/attach-multiple-pathbuilder-instances-to-separate-path-elements-within-the-54923.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Attach the constructed PathBuilder to a &lt;path&gt; element using SVGPathElementBuilder; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](attach-the-constructed-pathbuilder-to-a-path-element-using-svgpathelementb-54908/attach-the-constructed-pathbuilder-to-a-path-element-using-svgpathelementb-54908.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build a path starting with M, then an Arc, a Q, and ending with Z; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](build-a-path-starting-with-m-then-an-arc-a-q-and-ending-with-z-assign-path-54925/build-a-path-starting-with-m-then-an-arc-a-q-and-ending-with-z-assign-path-54925.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build an SVG document that includes a text element following a custom path; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](build-an-svg-document-that-includes-a-text-element-following-a-custom-path-54919/build-an-svg-document-that-includes-a-text-element-following-a-custom-path-54919.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build an SVG textPath by linking a &lt;text&gt; element to a PathBuilder baseline; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](build-an-svg-textpath-by-linking-a-text-element-to-a-pathbuilder-baseline-54911/build-an-svg-textpath-by-linking-a-text-element-to-a-pathbuilder-baseline-54911.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Close the current path by invoking Z to create a sealed shape; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](close-the-current-path-by-invoking-z-to-create-a-sealed-shape-assign-pathb-54907/close-the-current-path-by-invoking-z-to-create-a-sealed-shape-assign-pathb-54907.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Combine a Q segment with a L to form a smooth corner shape; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](combine-a-q-segment-with-a-l-to-form-a-smooth-corner-shape-assign-pathbuil-54920/combine-a-q-segment-with-a-l-to-form-a-smooth-corner-shape-assign-pathbuil-54920.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Combine multiple path segments on the same PathBuilder by chaining fluent commands; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](combine-multiple-path-segments-on-the-same-pathbuilder-by-chaining-fluent-54909/combine-multiple-path-segments-on-the-same-pathbuilder-by-chaining-fluent-54909.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Combine three separate PathBuilder instances into a single &lt;g&gt; group using nested builders; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](combine-three-separate-pathbuilder-instances-into-a-single-g-group-using-n-54929/combine-three-separate-pathbuilder-instances-into-a-single-g-group-using-n-54929.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Construct a circle approximation path using multiple C segments for smooth curvature; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](construct-a-circle-approximation-path-using-multiple-c-segments-for-smooth-54918/construct-a-circle-approximation-path-using-multiple-c-segments-for-smooth-54918.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Construct a nonempty SVG path with PathBuilder, add it with SVGSVGElementBuilder, build the document, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](construct-a-nonempty-svg-path-with-pathbuilder-add-it-with-svgsvgelementbu-54930/construct-a-nonempty-svg-path-with-pathbuilder-add-it-with-svgsvgelementbu-54930.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a compound shape by combining a C curve and an Arc segment; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-a-compound-shape-by-combining-a-c-curve-and-an-arc-segment-assign-p-54915/create-a-compound-shape-by-combining-a-c-curve-and-an-arc-segment-assign-p-54915.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a nested SVG structure where an inner SVGSVGElementBuilder contains its own PathBuilder; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-a-nested-svg-structure-where-an-inner-svgsvgelementbuilder-contains-54927/create-a-nested-svg-structure-where-an-inner-svgsvgelementbuilder-contains-54927.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a path that includes an Arc followed by a C for complex contour; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-a-path-that-includes-an-arc-followed-by-a-c-for-complex-contour-ass-54921/create-a-path-that-includes-an-arc-followed-by-a-c-for-complex-contour-ass-54921.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a PathBuilder within the SVG builder and call M to set the start point; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-a-pathbuilder-within-the-svg-builder-and-call-m-to-set-the-start-po-54902/create-a-pathbuilder-within-the-svg-builder-and-call-m-to-set-the-start-po-54902.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create an SVGDocument, build a visible triangular path with PathBuilder.M, L and Z, attach it to the root, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-an-svgdocument-build-a-visible-triangular-path-with-pathbuilder-m-l-54901/create-an-svgdocument-build-a-visible-triangular-path-with-pathbuilder-m-l-54901.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Demonstrate fluent chaining of M, C, and Z in an SVG file; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](demonstrate-fluent-chaining-of-m-c-and-z-in-an-svg-file-assign-pathbuilder-54924/demonstrate-fluent-chaining-of-m-c-and-z-in-an-svg-file-assign-pathbuilder-54924.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Embed a &lt;g&gt; group element containing a path using the Builder‑within‑builder pattern; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](embed-a-g-group-element-containing-a-path-using-the-builder-within-builder-54917/embed-a-g-group-element-containing-a-path-using-the-builder-within-builder-54917.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Generate a polyline shape by chaining multiple L commands on a PathBuilder; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](generate-a-polyline-shape-by-chaining-multiple-l-commands-on-a-pathbuilder-54922/generate-a-polyline-shape-by-chaining-multiple-l-commands-on-a-pathbuilder-54922.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Generate a simple triangle by defining three L commands and closing the path; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](generate-a-simple-triangle-by-defining-three-l-commands-and-closing-the-pa-54910/generate-a-simple-triangle-by-defining-three-l-commands-and-closing-the-pa-54910.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Generate an SVG document containing both a triangle and a Bézier curve using separate PathBuilders; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](generate-an-svg-document-containing-both-a-triangle-and-a-b-zier-curve-usi-54916/generate-an-svg-document-containing-both-a-triangle-and-a-b-zier-curve-usi-54916.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Insert a Q segment using the Q method for smooth curve creation; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](insert-a-q-segment-using-the-q-method-for-smooth-curve-creation-assign-pat-54905/insert-a-q-segment-using-the-q-method-for-smooth-curve-creation-assign-pat-54905.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Load a local SVG file, edit path data of a specific &lt;path&gt; element, and save.](load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save/load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, edit a path's d attribute, and save the document to a memory stream; write the resulting stream bytes to a local SVG file.](load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714/load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, update an existing shape's path data, and save to a memory stream; write the resulting stream bytes to a local SVG file.](load-an-svg-update-an-existing-shape-s-path-data-and-save-to-a-memory-stre-54699/load-an-svg-update-an-existing-shape-s-path-data-and-save-to-a-memory-stre-54699.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, update the d attribute of a complex path, and save to a file.](load-an-svg-update-the-d-attribute-of-a-complex-path-and-save-to-a-file/load-an-svg-update-the-d-attribute-of-a-complex-path-and-save-to-a-file.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Produce an SVG document containing a textPath linking a &lt;text&gt; element to a triangular path; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](produce-an-svg-document-containing-a-textpath-linking-a-text-element-to-a-54928/produce-an-svg-document-containing-a-textpath-linking-a-text-element-to-a-54928.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use L to draw straight lines from the current point to specified coordinates; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](use-l-to-draw-straight-lines-from-the-current-point-to-specified-coordinat-54903/use-l-to-draw-straight-lines-from-the-current-point-to-specified-coordinat-54903.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use nested builders to construct a complex SVG containing multiple &lt;path&gt; elements; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](use-nested-builders-to-construct-a-complex-svg-containing-multiple-path-el-54912/use-nested-builders-to-construct-a-complex-svg-containing-multiple-path-el-54912.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use PathBuilder.AddPathSegment to add valid custom SVG path data, assign PathBuilder.Build() to a path's d attribute, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](use-pathbuilder-addpathsegment-to-add-valid-custom-svg-path-data-assign-pa-54914/use-pathbuilder-addpathsegment-to-add-valid-custom-svg-path-data-assign-pa-54914.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use SVGPathElementBuilder to set the "d" attribute from a PathBuilder containing combined segments; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](use-svgpathelementbuilder-to-set-the-d-attribute-from-a-pathbuilder-contai-54926/use-svgpathelementbuilder-to-set-the-d-attribute-from-a-pathbuilder-contai-54926.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the SVG Builder API to generate a path with complex commands and save as builder_path.svg.](use-the-svg-builder-api-to-generate-a-path-with-complex-commands-and-save-54681/use-the-svg-builder-api-to-generate-a-path-with-complex-commands-and-save-54681.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Drawing custom shapes and outlines from coordinates
- Editing path data of existing artwork
- Generating plots and curves as SVG paths

---

Updated 2026-12-07 · 35 examples · [↑ Root agents.md](../agents.md)
