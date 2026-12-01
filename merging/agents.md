---
category: merging
display_name: Merging
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 14
generated: 2026-12-01
parent: ../agents.md
---

# Merging

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Merging**: combining several SVG documents into one output.

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Merging** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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

The most common workflow in this category: **Load → convert (image / PDF / XPS)**.

## Namespaces Used

| Namespace | Examples | Purpose |
|-----------|----------|---------|
| `Aspose.Svg` | 14 | SVGDocument and the SVG element types |
| `Aspose.Svg.Rendering` | 14 | renderers and devices |
| `System` | 14 | Console, Math, exceptions |
| `Aspose.Svg.Rendering.Pdf` | 12 | PDF device |
| `System.IO` | 4 | files, streams and paths |
| `Aspose.Svg.Rendering.Xps` | 2 | XPS device |
| `Aspose.Svg.Services` | 1 | configuration services (fonts, user agent, network) |

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) |
| `new SvgRenderer() + renderer.Render(device, …)` | [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) |
| `new PdfDevice(…)` | [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) |
| `new Configuration()` | [Load three local SVG documents using the same local CSS user stylesheet, pass all three documents to SvgRenderer.Render with a PdfDevice, and save a three-page PDF.](load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762/load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Combine two SVG renderings into a single PdfDevice and generate a PDF containing both graphics on separate pages; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](combine-two-svg-renderings-into-a-single-pdfdevice-and-generate-a-pdf-cont-55490/combine-two-svg-renderings-into-a-single-pdfdevice-and-generate-a-pdf-cont-55490.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Create a PdfDevice, load three SVG files as SVGDocument instances, render each as a new page, and close device; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](create-a-pdfdevice-load-three-svg-files-as-svgdocument-instances-render-ea-55492/create-a-pdfdevice-load-three-svg-files-as-svgdocument-instances-render-ea-55492.cs) | `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Initialize a SvgRenderer, load three SVG files, render them sequentially to a PdfDevice, then close it; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](initialize-a-svgrenderer-load-three-svg-files-render-them-sequentially-to-55485/initialize-a-svgrenderer-load-three-svg-files-render-them-sequentially-to-55485.cs) | `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Initialize SvgRenderer, load five SVG files, render each onto a PdfDevice, then close device to produce PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](initialize-svgrenderer-load-five-svg-files-render-each-onto-a-pdfdevice-th-55494/initialize-svgrenderer-load-five-svg-files-render-each-onto-a-pdfdevice-th-55494.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Initialize SvgRenderer, load two SVG files, render them onto a PdfDevice, and close device to create two‑page PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](initialize-svgrenderer-load-two-svg-files-render-them-onto-a-pdfdevice-and-55489/initialize-svgrenderer-load-two-svg-files-render-them-onto-a-pdfdevice-and-55489.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [load five distinct SVG documents as SVGDocument instances, render each onto a PdfDevice, and finalize the PDF output; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](load-five-distinct-svg-documents-as-svgdocument-instances-render-each-onto-55486/load-five-distinct-svg-documents-as-svgdocument-instances-render-each-onto-55486.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Load five SVG files, render each onto a PdfDevice as separate pages, and close device to finalize PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](load-five-svg-files-render-each-onto-a-pdfdevice-as-separate-pages-and-clo-55488/load-five-svg-files-render-each-onto-a-pdfdevice-as-separate-pages-and-clo-55488.cs) | `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Load four SVG inputs, render them to a PdfDevice as separate pages, and close device to produce PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](load-four-svg-inputs-render-them-to-a-pdfdevice-as-separate-pages-and-clos-55493/load-four-svg-inputs-render-them-to-a-pdfdevice-as-separate-pages-and-clos-55493.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Load three local SVG documents using the same local CSS user stylesheet, pass all three documents to SvgRenderer.Render with a PdfDevice, and save a three-page PDF.](load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762/load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Use Renderer.Render with a PdfDevice to merge SVG content and create a PDF that maintains searchable text layers; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-create-a-pdf-55491/use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-create-a-pdf-55491.cs) | `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Use Renderer.Render with a PdfDevice to merge SVG content and produce a searchable PDF preserving vector graphics; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-produce-a-se-55487/use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-produce-a-se-55487.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)`, `new PdfDevice(…)` |
| [Use SvgRenderer to merge SVG documents and export the combined vector output directly to XPS format; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](use-svgrenderer-to-merge-svg-documents-and-export-the-combined-vector-outp-55495/use-svgrenderer-to-merge-svg-documents-and-export-the-combined-vector-outp-55495.cs) | `new SvgRenderer() + renderer.Render(device, …)` |
| [Use SvgRenderer to merge SVG files and export the result as an XPS file while preserving vector quality; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](use-svgrenderer-to-merge-svg-files-and-export-the-result-as-an-xps-file-wh-55496/use-svgrenderer-to-merge-svg-files-and-export-the-result-as-an-xps-file-wh-55496.cs) | `new SVGDocument("input.svg")`, `new SvgRenderer() + renderer.Render(device, …)` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Merging SVG pages into a single PDF or image
- Assembling sprites or sheets from separate SVG files
- Combining generated parts into one deliverable

---

Updated 2026-12-01 · 14 examples · [↑ Root agents.md](../agents.md)
