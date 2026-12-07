---
product: Aspose.SVG for .NET
language: csharp
framework: net10.0
version: 26.9.0
total_examples: 1184
categories: 15
generated: 2026-12-07
---

# Aspose.SVG for .NET — Agentic Examples

> Compiler-validated, output-checked C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/).

## Agent Identity

| Field | Value |
|-------|-------|
| Agent | agent-aspose-svg-examples (SvgForge MCP) |
| Repository | [aspose-svg/agentic-net-examples](https://github.com/aspose-svg/agentic-net-examples) |
| Product | Aspose.SVG for .NET 26.9.0 |
| Framework | net10.0 |
| Examples | 1184 in 15 categories |

## Persona

You are a C# developer working with Aspose.SVG for .NET. You write small, complete console programs that do exactly what the task says, save their results to files, and fail loudly when something goes wrong.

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

## Common Mistakes

The most used verified corrections across all categories:

- **When adding a new node to an SVG element, use Element.AppendChild (or InsertBefore) because Element does not provide a PrependChild method.**  
  ❌ `document.DocumentElement.PrependChild(comment);`  
  ✅ `document.DocumentElement.AppendChild(comment);`
- **Access the CSS style of an SVG node through the SVGElement type, not the generic Element type; cast or filter to SVGElement before using the Style property.**  
  ❌ `element.Style.SetProperty("stroke", "rgba(0,128,255,0.5)", string.Empty);`  
  ✅ `if (element is SVGElement svgElement) { svgElement.Style.SetProperty("stroke", "rgba(0,128,255,0.5)", string.Empty); }`
- **When retrieving an element from a NodeList returned by QuerySelectorAll, explicitly cast the Node to the appropriate Element type before assigning to an Element variable.**  
  ❌ `Element defs = document.QuerySelectorAll("defs")[0];`  
  ✅ `Element defs = (Element)document.QuerySelectorAll("defs")[0];`
- **Do not chain .Attribute calls on a builder object because Attribute returns void; set attributes on the created element with SetAttribute (or use builder methods that return the builder).**  
  ❌ `.Attribute("y", "-20%")`  
  ✅ `filter.SetAttribute("y", "-20%");`
- **When finalizing an SVG element with Build, supply the owning SVGDocument as the argument.**  
  ❌ `.Build()`  
  ✅ `.Build(document)`
- **When setting animated attribute values on SVG filter elements, assign directly to the BaseVal property; do not access a non‑existent Value member.**  
  ❌ `dropShadow.Dx.BaseVal.Value = 2;`  
  ✅ `dropShadow.Dx.BaseVal = 2;`
- **Do not assign the result of GetElementsByTagName to a NodeList; it returns an HTMLCollection. Use a method that returns NodeList such as QuerySelectorAll.**  
  ❌ `NodeList rectNodes = svgRoot.GetElementsByTagName("rect");`  
  ✅ `NodeList rectNodes = svgRoot.QuerySelectorAll("rect");`
- **Mask() takes Action&lt;MaskBuilder&gt;, not a string. To reference an existing &lt;mask&gt;, pass its id: .Mask(m =&gt; m.MaskSourceId("myMask"))**  
  ❌ `.Mask("url(#myMask)")`  
  ✅ `.Mask(m => m.MaskSourceId("myMask"))`
- **Do not call SVGBuilderExtensions.AddDefs on an SVGSVGElement; the method requires a builder (ISVGElementBuilder/IStructuralElementBuilder) rather than a DOM element.**  
  ❌ `document.RootElement.AddDefs(defs => { /* ... */ });`  
  ✅ `Element defs = document.QuerySelector("defs"); if (defs == null) { defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs")…`
- **Use the SVG builder classes (e.g., SVGSVGElementBuilder) to set size attributes; the Width/Height extension methods are defined only for builder interfaces, not for SVG element instances.**  
  ❌ `document.RootElement.Width(400); document.RootElement.Height(300);`  
  ✅ `new SVGSVGElementBuilder() .Width(400) .Height(300) .Build(document.RootElement);`

## Quick Reference

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load a .svgz file, render to PDF with default rendering options, saving as default.pdf.](conversion/load-a-svgz-file-render-to-pdf-with-default-rendering-options-saving-as-de-54517/load-a-svgz-file-render-to-pdf-with-default-rendering-options-saving-as-de-54517.cs) |
| `new SVGDocument()` | [Create an empty SVG document using the default constructor and save as empty.svg.](documents/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg.cs) |
| `document.Save(…)` | [Create an empty SVG document using the default constructor and save as empty.svg.](documents/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg.cs) |
| `new SVGSVGElementBuilder()` | [Instantiate a new SVG document using the builder API and save it to a file.](builders/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `Converter.ConvertSVG(…)` | [Load a .svgz file, render to PDF with default rendering options, saving as default.pdf.](conversion/load-a-svgz-file-render-to-pdf-with-default-rendering-options-saving-as-de-54517/load-a-svgz-file-render-to-pdf-with-default-rendering-options-saving-as-de-54517.cs) |
| `new ImageSaveOptions(…)` | [Load a .svgz file with SVGDocument and render it directly to PNG, saving as output.png.](conversion/load-a-svgz-file-with-svgdocument-and-render-it-directly-to-png-saving-as-54492/load-a-svgz-file-with-svgdocument-and-render-it-directly-to-png-saving-as-54492.cs) |
| `new PdfSaveOptions(…)` | [Load a .svgz file, render to PDF with default rendering options, saving as default.pdf.](conversion/load-a-svgz-file-render-to-pdf-with-default-rendering-options-saving-as-de-54517/load-a-svgz-file-render-to-pdf-with-default-rendering-options-saving-as-de-54517.cs) |
| `new XpsSaveOptions(…)` | [Load an SVG document from a file and convert it to XPS format, saving as output.xps.](conversion/load-an-svg-document-from-a-file-and-convert-it-to-xps-format-saving-as-ou-54673/load-an-svg-document-from-a-file-and-convert-it-to-xps-format-saving-as-ou-54673.cs) |
| `new SVGSaveOptions { VectorizeText = true }` | [Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the resulting SVG.](text/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549/process-an-svg-illustration-with-text-labels-enable-svgsaveoptions-vectori-54549.cs) |
| `new ImageVectorizer(…)` | [Convert a PNG image to SVG with vectorization and save the SVG file.](conversion/convert-a-png-image-to-svg-with-vectorization-and-save-the-svg-file/convert-a-png-image-to-svg-with-vectorization-and-save-the-svg-file.cs) |
| `SVGOptimizer.Optimize(…)` | [Load an SVG file, set PathOptimizationOptions.FloatPrecision to 2, enable CollapseGroups, call Optimize(), and save the result; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](optimization/load-an-svg-file-set-pathoptimizationoptions-floatprecision-to-2-enable-co-55497/load-an-svg-file-set-pathoptimizationoptions-floatprecision-to-2-enable-co-55497.cs) |
| `new SvgRenderer() + renderer.Render(device, …)` | [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](merging/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) |
| `new ImageDevice(…)` | [Load SVGZ file and render it to PNG using RenderTo with ImageDevice, then save the image.](conversion/load-svgz-file-and-render-it-to-png-using-renderto-with-imagedevice-then-s-54431/load-svgz-file-and-render-it-to-png-using-renderto-with-imagedevice-then-s-54431.cs) |
| `new PdfDevice(…)` | [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](merging/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) |
| `document.QuerySelectorAll(…)` | [Load an SVG, select gradient stop children inside defs, update their stop-color attributes, and save.](colors/load-an-svg-select-gradient-stop-children-inside-defs-update-their-stop-co-55196/load-an-svg-select-gradient-stop-children-inside-defs-update-their-stop-co-55196.cs) |
| `document.GetElementById(…)` | [Load an SVG, modify a polyline's transform attribute, and save to a file.](transformations/load-an-svg-modify-a-polyline-s-transform-attribute-and-save-to-a-file/load-an-svg-modify-a-polyline-s-transform-attribute-and-save-to-a-file.cs) |
| `document.Evaluate(…) (XPath)` | [Load a local SVG file, use XPath "//rect[@id='background']" to change fill to "#FFFFFF", and save.](colors/load-a-local-svg-file-use-xpath-rect-id-background-to-change-fill-to-fffff-54666/load-a-local-svg-file-use-xpath-rect-id-background-to-change-fill-to-fffff-54666.cs) |
| `document.CreateElementNS(…)` | [Load an SVG file, apply global CSS rules, then convert to PDF with configurable save options, and save the PDF.](conversion/load-an-svg-file-apply-global-css-rules-then-convert-to-pdf-with-configura-54993/load-an-svg-file-apply-global-css-rules-then-convert-to-pdf-with-configura-54993.cs) |
| `element.SetAttribute(…)` | [Load an SVG, set global stroke-opacity to 0.3 for all elements and save the updated file.](colors/load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133/load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133.cs) |
| `element.Style.SetProperty(…)` | [Load an SVG file, change the stroke width of path elements via code, and save the resulting SVG.](styles/load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978/load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978.cs) |
| `new Configuration()` | [Load an SVG document, configure resource loading to use a local image folder, convert to PNG, and save.](conversion/load-an-svg-document-configure-resource-loading-to-use-a-local-image-folde-54760/load-an-svg-document-configure-resource-loading-to-use-a-local-image-folde-54760.cs) |

## Categories

| Category | Examples | Covers |
|----------|----------|--------|
| [Builders](builders/) | 75 | building SVG documents in code with the fluent SVG Builder API (SVGSVGElementBuilder and the element builders) |
| [Colors](colors/) | 126 | reading, converting and changing colors of SVG elements |
| [Configuration](configuration/) | 3 | configuring the environment SVG documents load and render in (Configuration, services, sandboxing and user-agent settings) |
| [Conversion](conversion/) | 317 | converting and rendering SVG to raster images, PDF and XPS, and vectorizing raster images to SVG |
| [Documents](documents/) | 68 | loading, saving and managing SVG documents and their external resources |
| [Filters](filters/) | 97 | applying SVG filter effects such as blur, shadows, lighting and color matrices |
| [Gradients](gradients/) | 51 | creating and editing linear and radial gradients |
| [Merging](merging/) | 14 | combining several SVG documents into one output |
| [Nodes](nodes/) | 84 | navigating and editing the SVG DOM: elements, attributes, CSS selectors and XPath |
| [Optimization](optimization/) | 31 | reducing SVG size with SVGOptimizer (path precision, collapsing groups, removing metadata) |
| [Paints](paints/) | 30 | fills, strokes and patterns of SVG elements |
| [Paths](paths/) | 35 | creating and editing SVG paths and basic shapes |
| [Styles](styles/) | 78 | styling SVG with CSS: style sheets, classes, inline styles and fonts |
| [Text](text/) | 29 | SVG text: fonts, text on a path, and converting text to outlines (VectorizeText) |
| [Transformations](transformations/) | 146 | translating, rotating, scaling and skewing SVG elements |

## Sample Input Files

Examples that load a file such as `input.svg` or `image.png`, whether to read it or to change it and save a new file, use the sample files in the [`input/`](input/) folder. Copy the file named in the code into the folder you run the example from: the project folder with `dotnet run`, or `bin\Debug\<framework>\` in Visual Studio (or set the file to *Copy to Output Directory*). The files in an example's `outputs/` folder are its results; a file there with an input's name (for example `input.svg`) is the changed version, not the original. Use the original from `input/`, because the examples look for its element ids (such as `rect1` or `circle1`).

## Pipeline

| Attempt | Strategy | When |
|---------|----------|------|
| 1 | MCP-grounded generation | always |
| 2 | Self-repair: errors + targeted MCP look-ups + documentation examples + learned rules | attempt 1 fails |
| 3 | Deep repair: as 2 + API verification of every type | attempt 2 fails |

Only examples that build, run and pass the output check are published.

---

*Maintained by [agent-aspose-svg-examples](https://github.com/agent-aspose-svg-examples) · 1184 examples · Updated 2026-12-07*
