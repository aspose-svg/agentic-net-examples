# Merging — Aspose.SVG for .NET C# Examples

> 14 C# examples for **merging** with [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0: combining several SVG documents into one output. Each example was built, run and its output files checked on `net10.0`.

## Statistics

| Metric | Value |
|--------|-------|
| Examples | 14 |
| Aspose.SVG Version | 26.9.0 |
| Target Framework | net10.0 |
| Last Updated | 2026-12-07 |

## Real-World Use Cases

- Merging SVG pages into a single PDF or image
- Assembling sprites or sheets from separate SVG files
- Combining generated parts into one deliverable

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
| [Combine two SVG renderings into a single PdfDevice and generate a PDF containing both graphics on separate pages; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](combine-two-svg-renderings-into-a-single-pdfdevice-and-generate-a-pdf-cont-55490/combine-two-svg-renderings-into-a-single-pdfdevice-and-generate-a-pdf-cont-55490.cs) | [1 file(s)](combine-two-svg-renderings-into-a-single-pdfdevice-and-generate-a-pdf-cont-55490/outputs/) |
| [Create a PdfDevice, load three SVG files as SVGDocument instances, render each as a new page, and close device; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](create-a-pdfdevice-load-three-svg-files-as-svgdocument-instances-render-ea-55492/create-a-pdfdevice-load-three-svg-files-as-svgdocument-instances-render-ea-55492.cs) | [1 file(s)](create-a-pdfdevice-load-three-svg-files-as-svgdocument-instances-render-ea-55492/outputs/) |
| [Initialize a SvgRenderer, load three SVG files, render them sequentially to a PdfDevice, then close it; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](initialize-a-svgrenderer-load-three-svg-files-render-them-sequentially-to-55485/initialize-a-svgrenderer-load-three-svg-files-render-them-sequentially-to-55485.cs) | [1 file(s)](initialize-a-svgrenderer-load-three-svg-files-render-them-sequentially-to-55485/outputs/) |
| [Initialize SvgRenderer, load five SVG files, render each onto a PdfDevice, then close device to produce PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](initialize-svgrenderer-load-five-svg-files-render-each-onto-a-pdfdevice-th-55494/initialize-svgrenderer-load-five-svg-files-render-each-onto-a-pdfdevice-th-55494.cs) | [2 file(s)](initialize-svgrenderer-load-five-svg-files-render-each-onto-a-pdfdevice-th-55494/outputs/) |
| [Initialize SvgRenderer, load two SVG files, render them onto a PdfDevice, and close device to create two‑page PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](initialize-svgrenderer-load-two-svg-files-render-them-onto-a-pdfdevice-and-55489/initialize-svgrenderer-load-two-svg-files-render-them-onto-a-pdfdevice-and-55489.cs) | [1 file(s)](initialize-svgrenderer-load-two-svg-files-render-them-onto-a-pdfdevice-and-55489/outputs/) |
| [load five distinct SVG documents as SVGDocument instances, render each onto a PdfDevice, and finalize the PDF output; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](load-five-distinct-svg-documents-as-svgdocument-instances-render-each-onto-55486/load-five-distinct-svg-documents-as-svgdocument-instances-render-each-onto-55486.cs) | [3 file(s)](load-five-distinct-svg-documents-as-svgdocument-instances-render-each-onto-55486/outputs/) |
| [Load five SVG files, render each onto a PdfDevice as separate pages, and close device to finalize PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](load-five-svg-files-render-each-onto-a-pdfdevice-as-separate-pages-and-clo-55488/load-five-svg-files-render-each-onto-a-pdfdevice-as-separate-pages-and-clo-55488.cs) | [2 file(s)](load-five-svg-files-render-each-onto-a-pdfdevice-as-separate-pages-and-clo-55488/outputs/) |
| [Load four SVG inputs, render them to a PdfDevice as separate pages, and close device to produce PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](load-four-svg-inputs-render-them-to-a-pdfdevice-as-separate-pages-and-clos-55493/load-four-svg-inputs-render-them-to-a-pdfdevice-as-separate-pages-and-clos-55493.cs) | [1 file(s)](load-four-svg-inputs-render-them-to-a-pdfdevice-as-separate-pages-and-clos-55493/outputs/) |
| [Load three local SVG documents using the same local CSS user stylesheet, pass all three documents to SvgRenderer.Render with a PdfDevice, and save a three-page PDF.](load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762/load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762.cs) | [2 file(s)](load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762/outputs/) |
| [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) | [1 file(s)](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/outputs/) |
| [Use Renderer.Render with a PdfDevice to merge SVG content and create a PDF that maintains searchable text layers; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-create-a-pdf-55491/use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-create-a-pdf-55491.cs) | [1 file(s)](use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-create-a-pdf-55491/outputs/) |
| [Use Renderer.Render with a PdfDevice to merge SVG content and produce a searchable PDF preserving vector graphics; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-produce-a-se-55487/use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-produce-a-se-55487.cs) | [1 file(s)](use-renderer-render-with-a-pdfdevice-to-merge-svg-content-and-produce-a-se-55487/outputs/) |
| [Use SvgRenderer to merge SVG documents and export the combined vector output directly to XPS format; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](use-svgrenderer-to-merge-svg-documents-and-export-the-combined-vector-outp-55495/use-svgrenderer-to-merge-svg-documents-and-export-the-combined-vector-outp-55495.cs) | [1 file(s)](use-svgrenderer-to-merge-svg-documents-and-export-the-combined-vector-outp-55495/outputs/) |
| [Use SvgRenderer to merge SVG files and export the result as an XPS file while preserving vector quality; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the output device after writing the local file.](use-svgrenderer-to-merge-svg-files-and-export-the-result-as-an-xps-file-wh-55496/use-svgrenderer-to-merge-svg-files-and-export-the-result-as-an-xps-file-wh-55496.cs) | [1 file(s)](use-svgrenderer-to-merge-svg-files-and-export-the-result-as-an-xps-file-wh-55496/outputs/) |

## Quick Reference

| API | Shown in |
|-----|----------|
| `new SVGDocument("input.svg")` | [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) |
| `new SvgRenderer() + renderer.Render(device, …)` | [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) |
| `new PdfDevice(…)` | [Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.](load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761/load-three-svg-files-merge-them-into-a-single-pdf-document-and-write-the-c-54761.cs) |
| `new Configuration()` | [Load three local SVG documents using the same local CSS user stylesheet, pass all three documents to SvgRenderer.Render with a PdfDevice, and save a three-page PDF.](load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762/load-three-local-svg-documents-using-the-same-local-css-user-stylesheet-pa-54762.cs) |

## Related Categories

- [Conversion](../conversion/) — converting and rendering SVG to raster images, PDF and XPS, and vectorizing raster images to SVG
- [Documents](../documents/) — loading, saving and managing SVG documents and their external resources

## Resources

- [Aspose.SVG for .NET documentation](https://docs.aspose.com/svg/net/)
- [Aspose.SVG for .NET API reference](https://reference.aspose.com/svg/net/)
- [Aspose.SVG on NuGet](https://www.nuget.org/packages/Aspose.SVG)
- [Category agents.md](agents.md) — instructions for AI agents
- [Repository README](../README.md) — all categories

---

*14 examples · [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0 · Updated 2026-12-07*
