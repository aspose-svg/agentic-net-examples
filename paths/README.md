# Paths — Aspose.SVG for .NET C# Examples

> 35 C# examples for **paths** with [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0: creating and editing SVG paths and basic shapes. Each example was built, run and its output files checked on `net10.0`.

## Statistics

| Metric | Value |
|--------|-------|
| Examples | 35 |
| Aspose.SVG Version | 26.9.0 |
| Target Framework | net10.0 |
| Last Updated | 2026-12-07 |

## Real-World Use Cases

- Drawing custom shapes and outlines from coordinates
- Editing path data of existing artwork
- Generating plots and curves as SVG paths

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
| [Add a C segment using the C method with appropriate control points; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904/add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904.cs) | [1 file(s)](add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904/outputs/) |
| [Append an Arc segment by calling the A method with radius and angle parameters; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](append-an-arc-segment-by-calling-the-a-method-with-radius-and-angle-parame-54906/append-an-arc-segment-by-calling-the-a-method-with-radius-and-angle-parame-54906.cs) | [1 file(s)](append-an-arc-segment-by-calling-the-a-method-with-radius-and-angle-parame-54906/outputs/) |
| [Apply fluent chaining while creating a path with M, L, and Z; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](apply-fluent-chaining-while-creating-a-path-with-m-l-and-z-assign-pathbuil-54913/apply-fluent-chaining-while-creating-a-path-with-m-l-and-z-assign-pathbuil-54913.cs) | [1 file(s)](apply-fluent-chaining-while-creating-a-path-with-m-l-and-z-assign-pathbuil-54913/outputs/) |
| [Attach multiple PathBuilder instances to separate &lt;path&gt; elements within the same SVG document; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](attach-multiple-pathbuilder-instances-to-separate-path-elements-within-the-54923/attach-multiple-pathbuilder-instances-to-separate-path-elements-within-the-54923.cs) | [1 file(s)](attach-multiple-pathbuilder-instances-to-separate-path-elements-within-the-54923/outputs/) |
| [Attach the constructed PathBuilder to a &lt;path&gt; element using SVGPathElementBuilder; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](attach-the-constructed-pathbuilder-to-a-path-element-using-svgpathelementb-54908/attach-the-constructed-pathbuilder-to-a-path-element-using-svgpathelementb-54908.cs) | [1 file(s)](attach-the-constructed-pathbuilder-to-a-path-element-using-svgpathelementb-54908/outputs/) |
| [Build a path starting with M, then an Arc, a Q, and ending with Z; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](build-a-path-starting-with-m-then-an-arc-a-q-and-ending-with-z-assign-path-54925/build-a-path-starting-with-m-then-an-arc-a-q-and-ending-with-z-assign-path-54925.cs) | [1 file(s)](build-a-path-starting-with-m-then-an-arc-a-q-and-ending-with-z-assign-path-54925/outputs/) |
| [Build an SVG document that includes a text element following a custom path; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](build-an-svg-document-that-includes-a-text-element-following-a-custom-path-54919/build-an-svg-document-that-includes-a-text-element-following-a-custom-path-54919.cs) | [1 file(s)](build-an-svg-document-that-includes-a-text-element-following-a-custom-path-54919/outputs/) |
| [Build an SVG textPath by linking a &lt;text&gt; element to a PathBuilder baseline; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](build-an-svg-textpath-by-linking-a-text-element-to-a-pathbuilder-baseline-54911/build-an-svg-textpath-by-linking-a-text-element-to-a-pathbuilder-baseline-54911.cs) | [1 file(s)](build-an-svg-textpath-by-linking-a-text-element-to-a-pathbuilder-baseline-54911/outputs/) |
| [Close the current path by invoking Z to create a sealed shape; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](close-the-current-path-by-invoking-z-to-create-a-sealed-shape-assign-pathb-54907/close-the-current-path-by-invoking-z-to-create-a-sealed-shape-assign-pathb-54907.cs) | [1 file(s)](close-the-current-path-by-invoking-z-to-create-a-sealed-shape-assign-pathb-54907/outputs/) |
| [Combine a Q segment with a L to form a smooth corner shape; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](combine-a-q-segment-with-a-l-to-form-a-smooth-corner-shape-assign-pathbuil-54920/combine-a-q-segment-with-a-l-to-form-a-smooth-corner-shape-assign-pathbuil-54920.cs) | [1 file(s)](combine-a-q-segment-with-a-l-to-form-a-smooth-corner-shape-assign-pathbuil-54920/outputs/) |
| [Combine multiple path segments on the same PathBuilder by chaining fluent commands; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](combine-multiple-path-segments-on-the-same-pathbuilder-by-chaining-fluent-54909/combine-multiple-path-segments-on-the-same-pathbuilder-by-chaining-fluent-54909.cs) | [1 file(s)](combine-multiple-path-segments-on-the-same-pathbuilder-by-chaining-fluent-54909/outputs/) |
| [Combine three separate PathBuilder instances into a single &lt;g&gt; group using nested builders; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](combine-three-separate-pathbuilder-instances-into-a-single-g-group-using-n-54929/combine-three-separate-pathbuilder-instances-into-a-single-g-group-using-n-54929.cs) | [1 file(s)](combine-three-separate-pathbuilder-instances-into-a-single-g-group-using-n-54929/outputs/) |
| [Construct a circle approximation path using multiple C segments for smooth curvature; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](construct-a-circle-approximation-path-using-multiple-c-segments-for-smooth-54918/construct-a-circle-approximation-path-using-multiple-c-segments-for-smooth-54918.cs) | [1 file(s)](construct-a-circle-approximation-path-using-multiple-c-segments-for-smooth-54918/outputs/) |
| [Construct a nonempty SVG path with PathBuilder, add it with SVGSVGElementBuilder, build the document, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](construct-a-nonempty-svg-path-with-pathbuilder-add-it-with-svgsvgelementbu-54930/construct-a-nonempty-svg-path-with-pathbuilder-add-it-with-svgsvgelementbu-54930.cs) | [1 file(s)](construct-a-nonempty-svg-path-with-pathbuilder-add-it-with-svgsvgelementbu-54930/outputs/) |
| [Create a compound shape by combining a C curve and an Arc segment; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-a-compound-shape-by-combining-a-c-curve-and-an-arc-segment-assign-p-54915/create-a-compound-shape-by-combining-a-c-curve-and-an-arc-segment-assign-p-54915.cs) | [1 file(s)](create-a-compound-shape-by-combining-a-c-curve-and-an-arc-segment-assign-p-54915/outputs/) |
| [Create a nested SVG structure where an inner SVGSVGElementBuilder contains its own PathBuilder; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-a-nested-svg-structure-where-an-inner-svgsvgelementbuilder-contains-54927/create-a-nested-svg-structure-where-an-inner-svgsvgelementbuilder-contains-54927.cs) | [1 file(s)](create-a-nested-svg-structure-where-an-inner-svgsvgelementbuilder-contains-54927/outputs/) |
| [Create a path that includes an Arc followed by a C for complex contour; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-a-path-that-includes-an-arc-followed-by-a-c-for-complex-contour-ass-54921/create-a-path-that-includes-an-arc-followed-by-a-c-for-complex-contour-ass-54921.cs) | [1 file(s)](create-a-path-that-includes-an-arc-followed-by-a-c-for-complex-contour-ass-54921/outputs/) |
| [Create a PathBuilder within the SVG builder and call M to set the start point; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-a-pathbuilder-within-the-svg-builder-and-call-m-to-set-the-start-po-54902/create-a-pathbuilder-within-the-svg-builder-and-call-m-to-set-the-start-po-54902.cs) | [1 file(s)](create-a-pathbuilder-within-the-svg-builder-and-call-m-to-set-the-start-po-54902/outputs/) |
| [Create an SVGDocument, build a visible triangular path with PathBuilder.M, L and Z, attach it to the root, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](create-an-svgdocument-build-a-visible-triangular-path-with-pathbuilder-m-l-54901/create-an-svgdocument-build-a-visible-triangular-path-with-pathbuilder-m-l-54901.cs) | [2 file(s)](create-an-svgdocument-build-a-visible-triangular-path-with-pathbuilder-m-l-54901/outputs/) |
| [Demonstrate fluent chaining of M, C, and Z in an SVG file; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](demonstrate-fluent-chaining-of-m-c-and-z-in-an-svg-file-assign-pathbuilder-54924/demonstrate-fluent-chaining-of-m-c-and-z-in-an-svg-file-assign-pathbuilder-54924.cs) | [1 file(s)](demonstrate-fluent-chaining-of-m-c-and-z-in-an-svg-file-assign-pathbuilder-54924/outputs/) |
| [Embed a &lt;g&gt; group element containing a path using the Builder‑within‑builder pattern; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](embed-a-g-group-element-containing-a-path-using-the-builder-within-builder-54917/embed-a-g-group-element-containing-a-path-using-the-builder-within-builder-54917.cs) | [1 file(s)](embed-a-g-group-element-containing-a-path-using-the-builder-within-builder-54917/outputs/) |
| [Generate a polyline shape by chaining multiple L commands on a PathBuilder; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](generate-a-polyline-shape-by-chaining-multiple-l-commands-on-a-pathbuilder-54922/generate-a-polyline-shape-by-chaining-multiple-l-commands-on-a-pathbuilder-54922.cs) | [1 file(s)](generate-a-polyline-shape-by-chaining-multiple-l-commands-on-a-pathbuilder-54922/outputs/) |
| [Generate a simple triangle by defining three L commands and closing the path; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](generate-a-simple-triangle-by-defining-three-l-commands-and-closing-the-pa-54910/generate-a-simple-triangle-by-defining-three-l-commands-and-closing-the-pa-54910.cs) | [1 file(s)](generate-a-simple-triangle-by-defining-three-l-commands-and-closing-the-pa-54910/outputs/) |
| [Generate an SVG document containing both a triangle and a Bézier curve using separate PathBuilders; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](generate-an-svg-document-containing-both-a-triangle-and-a-b-zier-curve-usi-54916/generate-an-svg-document-containing-both-a-triangle-and-a-b-zier-curve-usi-54916.cs) | [1 file(s)](generate-an-svg-document-containing-both-a-triangle-and-a-b-zier-curve-usi-54916/outputs/) |
| [Insert a Q segment using the Q method for smooth curve creation; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](insert-a-q-segment-using-the-q-method-for-smooth-curve-creation-assign-pat-54905/insert-a-q-segment-using-the-q-method-for-smooth-curve-creation-assign-pat-54905.cs) | [1 file(s)](insert-a-q-segment-using-the-q-method-for-smooth-curve-creation-assign-pat-54905/outputs/) |
| [Load a local SVG file, edit path data of a specific &lt;path&gt; element, and save.](load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save/load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save.cs) | [1 file(s)](load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save/outputs/) |
| [Load an SVG, edit a path's d attribute, and save the document to a memory stream; write the resulting stream bytes to a local SVG file.](load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714/load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714.cs) | [1 file(s)](load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714/outputs/) |
| [Load an SVG, update an existing shape's path data, and save to a memory stream; write the resulting stream bytes to a local SVG file.](load-an-svg-update-an-existing-shape-s-path-data-and-save-to-a-memory-stre-54699/load-an-svg-update-an-existing-shape-s-path-data-and-save-to-a-memory-stre-54699.cs) | [1 file(s)](load-an-svg-update-an-existing-shape-s-path-data-and-save-to-a-memory-stre-54699/outputs/) |
| [Load an SVG, update the d attribute of a complex path, and save to a file.](load-an-svg-update-the-d-attribute-of-a-complex-path-and-save-to-a-file/load-an-svg-update-the-d-attribute-of-a-complex-path-and-save-to-a-file.cs) | [1 file(s)](load-an-svg-update-the-d-attribute-of-a-complex-path-and-save-to-a-file/outputs/) |
| [Produce an SVG document containing a textPath linking a &lt;text&gt; element to a triangular path; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](produce-an-svg-document-containing-a-textpath-linking-a-text-element-to-a-54928/produce-an-svg-document-containing-a-textpath-linking-a-text-element-to-a-54928.cs) | [1 file(s)](produce-an-svg-document-containing-a-textpath-linking-a-text-element-to-a-54928/outputs/) |
| [Use L to draw straight lines from the current point to specified coordinates; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](use-l-to-draw-straight-lines-from-the-current-point-to-specified-coordinat-54903/use-l-to-draw-straight-lines-from-the-current-point-to-specified-coordinat-54903.cs) | [1 file(s)](use-l-to-draw-straight-lines-from-the-current-point-to-specified-coordinat-54903/outputs/) |
| [Use nested builders to construct a complex SVG containing multiple &lt;path&gt; elements; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](use-nested-builders-to-construct-a-complex-svg-containing-multiple-path-el-54912/use-nested-builders-to-construct-a-complex-svg-containing-multiple-path-el-54912.cs) | [1 file(s)](use-nested-builders-to-construct-a-complex-svg-containing-multiple-path-el-54912/outputs/) |
| [Use PathBuilder.AddPathSegment to add valid custom SVG path data, assign PathBuilder.Build() to a path's d attribute, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](use-pathbuilder-addpathsegment-to-add-valid-custom-svg-path-data-assign-pa-54914/use-pathbuilder-addpathsegment-to-add-valid-custom-svg-path-data-assign-pa-54914.cs) | [1 file(s)](use-pathbuilder-addpathsegment-to-add-valid-custom-svg-path-data-assign-pa-54914/outputs/) |
| [Use SVGPathElementBuilder to set the "d" attribute from a PathBuilder containing combined segments; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](use-svgpathelementbuilder-to-set-the-d-attribute-from-a-pathbuilder-contai-54926/use-svgpathelementbuilder-to-set-the-d-attribute-from-a-pathbuilder-contai-54926.cs) | [1 file(s)](use-svgpathelementbuilder-to-set-the-d-attribute-from-a-pathbuilder-contai-54926/outputs/) |
| [Use the SVG Builder API to generate a path with complex commands and save as builder_path.svg.](use-the-svg-builder-api-to-generate-a-path-with-complex-commands-and-save-54681/use-the-svg-builder-api-to-generate-a-path-with-complex-commands-and-save-54681.cs) | [1 file(s)](use-the-svg-builder-api-to-generate-a-path-with-complex-commands-and-save-54681/outputs/) |

## Quick Reference

| API | Shown in |
|-----|----------|
| `new SVGDocument("input.svg")` | [Load an SVG, edit a path's d attribute, and save the document to a memory stream; write the resulting stream bytes to a local SVG file.](load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714/load-an-svg-edit-a-path-s-d-attribute-and-save-the-document-to-a-memory-st-54714.cs) |
| `new SVGDocument()` | [Add a C segment using the C method with appropriate control points; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904/add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904.cs) |
| `document.Save(…)` | [Load a local SVG file, edit path data of a specific &lt;path&gt; element, and save.](load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save/load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save.cs) |
| `new SVGSVGElementBuilder()` | [Add a C segment using the C method with appropriate control points; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.](add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904/add-a-c-segment-using-the-c-method-with-appropriate-control-points-assign-54904.cs) |
| `element.SetAttribute(…)` | [Load a local SVG file, edit path data of a specific &lt;path&gt; element, and save.](load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save/load-a-local-svg-file-edit-path-data-of-a-specific-path-element-and-save.cs) |

## Common Mistakes

**After building a path element, attach it to the SVG root using AppendChild; do not use the Build overload that expects a parent element.**

```csharp
// Wrong
.Build(svg);
// Right
var pathElement = new SVGPathElementBuilder(...).Build(document);
svg.AppendChild(pathElement);
```

**Avoid the usage that caused CS1503: Argument 1: cannot convert from 'Aspose.Svg.Builder.PathBuilder' to 'string'**

```csharp
// Wrong
using System;
using System.IO;
// Build the path data: move to (20,20) then a cubic Bézier curve, then close.
// The string that will be placed in the 'd' attribute.
// Right
// Build the path data: move to (20,20), cubic Bézier curve, then close.
// Convert the built commands to a string for the 'd' attribute.
.D(pb => pb.AddPathSegment(d))   // assign the generated path data
.Fill(f => f.None())            // no fill
```

**Avoid the usage that caused CS1061: 'PathBuilder' does not contain a definition for 'D' and no accessible extension method 'D' accepting a first argument of type 'PathBuilder' could be found (are you missing a using directive or an asse**

```csharp
// Wrong
using System.IO;
.M(50, 250)                         // Move to
.C(150, 50, 250, 50, 350, 250)      // Cubic Bézier curve
.L(350, 250)                         // Line to (redundant, keeps point)
// Right
.M(50, 250)                                   // Move to
.C(150, 50, 250, 50, 350, 250)                // Cubic Bézier curve
.L(350, 250)                                   // Line to (redundant, keeps point)
.A(50, 50, 0, false, true, 300, 200)          // Arc (largeArcFlag, sweepFlag)
```

**When creating a &lt;path&gt; element with SVGPathElementBuilder, pass the Document to Build, not the SVG root element.**

```csharp
// Wrong
.Build(svg);
// Right
.Build(document);
```

## Related Categories

- [Builders](../builders/) — building SVG documents in code with the fluent SVG Builder API (SVGSVGElementBuilder and the element builders)
- [Transformations](../transformations/) — translating, rotating, scaling and skewing SVG elements
- [Optimization](../optimization/) — reducing SVG size with SVGOptimizer (path precision, collapsing groups, removing metadata)

## Resources

- [Aspose.SVG for .NET documentation](https://docs.aspose.com/svg/net/)
- [Aspose.SVG for .NET API reference](https://reference.aspose.com/svg/net/)
- [Aspose.SVG on NuGet](https://www.nuget.org/packages/Aspose.SVG)
- [Category agents.md](agents.md) — instructions for AI agents
- [Repository README](../README.md) — all categories

---

*35 examples · [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0 · Updated 2026-12-07*
