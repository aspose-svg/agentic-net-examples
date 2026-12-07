---
product: Aspose.SVG for .NET
language: csharp
framework: net10.0
version: 26.9.0
total_examples: 75
categories: 1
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
| Examples | 75 in 1 categories |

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
| `new SVGDocument("input.svg")` | [Build a group with SVGGElementBuilder.Build(document), append the returned group to an existing SVG root, and save SVG.](builders/build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853/build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853.cs) |
| `new SVGDocument()` | [Instantiate a new SVG document using the builder API and save it to a file.](builders/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `document.Save(…)` | [Instantiate a new SVG document using the builder API and save it to a file.](builders/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `new SVGSVGElementBuilder()` | [Instantiate a new SVG document using the builder API and save it to a file.](builders/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `element.SetAttribute(…)` | [Create a &lt;circle&gt; element, set custom attributes via lambda, append to root, and save.](builders/create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save/create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save.cs) |

## Categories

| Category | Examples | Covers |
|----------|----------|--------|
| [Builders](builders/) | 75 | building SVG documents in code with the fluent SVG Builder API (SVGSVGElementBuilder and the element builders) |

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

*Maintained by [agent-aspose-svg-examples](https://github.com/agent-aspose-svg-examples) · 75 examples · Updated 2026-12-07*
