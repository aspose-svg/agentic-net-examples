---
category: documents
display_name: Documents
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 68
generated: 2026-12-07
parent: ../agents.md
---

# Documents

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Documents**: loading, saving and managing SVG documents and their external resources.

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Documents** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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
| `Aspose.Svg` | 68 | SVGDocument and the SVG element types |
| `System` | 68 | Console, Math, exceptions |
| `System.IO` | 29 | files, streams and paths |
| `Aspose.Svg.Saving` | 23 | save options (SVG, image, PDF, XPS) |
| `Aspose.Svg.Saving.ResourceHandlers` | 22 | resource handlers for saving |
| `Aspose.Svg.Dom` | 20 | DOM nodes, elements and attributes |
| `System.IO.Compression` | 14 | zip archives |
| `Aspose.Svg.Builder` | 9 | fluent SVG Builder API |
| `System.Linq` | 4 | LINQ queries |
| `System.Drawing` | 3 | Color for the builder API |
| `Aspose.Svg.Drawing` | 1 | Aspose.SVG drawing types |
| `Aspose.Svg.DataTypes` | 1 | SVG data types |
| `Aspose.Svg.Collections` | 1 | DOM collections |
| `System.Threading` | 1 | supporting types |

## Common Mistakes

Verified corrections learned while generating this category:

### When finalizing an SVG element with Build, supply the owning SVGDocument as the argument.

❌ Wrong:
```csharp
.Build()
```

✅ Right:
```csharp
.Build(document)
```

### Avoid the usage that caused CS0266: Cannot implicitly convert type 'Aspose.Svg.SVGElement' to 'Aspose.Svg.SVGGElement'. An explicit conversion exists (are you missing a cast?)

❌ Wrong:
```csharp
SVGGElement group = new SVGGElementBuilder()
SVGCircleElement circle = new SVGCircleElementBuilder()
SVGPolylineElement polyline = new SVGPolylineElementBuilder()
Console.WriteLine($"Saved output.zip");
```

✅ Right:
```csharp
SVGGElement group = (SVGGElement)new SVGGElementBuilder()
SVGCircleElement circle = (SVGCircleElement)new SVGCircleElementBuilder()
SVGPolylineElement polyline = (SVGPolylineElement)new SVGPolylineElementBuilder()
Console.WriteLine($"Saved {zipPath}");
```

### Import the Aspose.Svg.Builder namespace to access element builder types.

❌ Wrong:
```csharp
using Aspose.Svg; // missing Builder namespace
```

✅ Right:
```csharp
using Aspose.Svg.Builder;
```

### Do not call AddImage on an SVG element; the AddImage extension method requires a builder type that implements ISVGElementBuilder or ICompositeElementBuilder.

❌ Wrong:
```csharp
svgRoot.AddImage(img => { img.Href("image.bmp"); img.Height(120); });
```

✅ Right:
```csharp
SVGImageElement imageElement = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
imageElement.SetAttribute("href", "image.bmp");
imageElement.SetAttribute("height", "120");
svgRoot.AppendChild(imageElement);
```

### When accessing the original location of a resource in a custom ResourceHandler, use the 'OriginalReference' property of Aspose.Svg.Resource instead of a non‑existent 'Uri' property.

❌ Wrong:
```csharp
string uri = resource.Uri ?? string.Empty;
```

✅ Right:
```csharp
string reference = resource.OriginalReference ?? string.Empty;
```

### When setting preserveAspectRatio on an SVG element builder, pass the specific enum values instead of a raw string.

❌ Wrong:
```csharp
.SetPreserveAspectRatio("xMidYMid meet")
```

✅ Right:
```csharp
.SetPreserveAspectRatio(AspectRatioAlign.XMidYMid, AspectRatioScaling.Meet)
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load an SVG document from a file, save it to a memory stream, then write the stream to output_from_stream.svg.](load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693/load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693.cs) |
| `new SVGDocument()` | [Create an empty SVG document using the default constructor and save as empty.svg.](create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg.cs) |
| `document.Save(…)` | [Create an empty SVG document using the default constructor and save as empty.svg.](create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg.cs) |
| `document.QuerySelectorAll(…)` | [Load a local SVG file, add a new &lt;g&gt; group element and move existing shapes into it, and save.](load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650/load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650.cs) |
| `document.CreateElementNS(…)` | [Create a polyline, set its points attribute, append to root, and save to a file.](create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file/create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file.cs) |
| `element.SetAttribute(…)` | [Access the root element, set the xmlns attribute, and save the SVG to a file.](access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file/access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Access the root element, set the version attribute, and save the SVG to a memory stream; write the resulting stream bytes to a local SVG file.](access-the-root-element-set-the-version-attribute-and-save-the-svg-to-a-me-54724/access-the-root-element-set-the-version-attribute-and-save-the-svg-to-a-me-54724.cs) | `new SVGDocument()`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Access the root element, set the xmlns attribute, and save the SVG to a file.](access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file/access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Add a metadata comment to an SVG DOM, then save the SVG with the new comment.](add-a-metadata-comment-to-an-svg-dom-then-save-the-svg-with-the-new-comment/add-a-metadata-comment-to-an-svg-dom-then-save-the-svg-with-the-new-comment.cs) | `new SVGDocument()`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Add a new definition to an SVG, apply it to an element, and save the SVG.](add-a-new-definition-to-an-svg-apply-it-to-an-element-and-save-the-svg/add-a-new-definition-to-an-svg-apply-it-to-an-element-and-save-the-svg.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Apply ZipResourceHandler to compress embedded bitmap resources while saving the SVG to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](apply-zipresourcehandler-to-compress-embedded-bitmap-resources-while-savin-54708/apply-zipresourcehandler-to-compress-embedded-bitmap-resources-while-savin-54708.cs) | `document.Save(…)` |
| [Build an SVG document and package it into a local ZIP archive using the documented custom ResourceHandler implementation and System.IO.Compression; save the resulting artifact to a local file.](build-an-svg-document-and-package-it-into-a-local-zip-archive-using-the-do-54687/build-an-svg-document-and-package-it-into-a-local-zip-archive-using-the-do-54687.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Create a circle element, append it to the root, and save the SVG to a file.](create-a-circle-element-append-it-to-the-root-and-save-the-svg-to-a-file/create-a-circle-element-append-it-to-the-root-and-save-the-svg-to-a-file.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a circle, set cx and cy attributes, append to root, and save to a memory stream; write the resulting stream bytes to a local SVG file.](create-a-circle-set-cx-and-cy-attributes-append-to-root-and-save-to-a-memo-54728/create-a-circle-set-cx-and-cy-attributes-append-to-root-and-save-to-a-memo-54728.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Create a circle, set fill and opacity attributes, append to root, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-circle-set-fill-and-opacity-attributes-append-to-root-and-save-to-54735/create-a-circle-set-fill-and-opacity-attributes-append-to-root-and-save-to-54735.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a circle, set its radius attribute, append to root, and save to a memory stream; write the resulting stream bytes to a local SVG file.](create-a-circle-set-its-radius-attribute-append-to-root-and-save-to-a-memo-54718/create-a-circle-set-its-radius-attribute-append-to-root-and-save-to-a-memo-54718.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a circle, set stroke and fill attributes, append to root, and save to a file.](create-a-circle-set-stroke-and-fill-attributes-append-to-root-and-save-to-a-file/create-a-circle-set-stroke-and-fill-attributes-append-to-root-and-save-to-a-file.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a group containing a circle and a polyline, set opacity, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-group-containing-a-circle-and-a-polyline-set-opacity-and-save-to-54713/create-a-group-containing-a-circle-and-a-polyline-set-opacity-and-save-to-54713.cs) | `new SVGDocument()`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Create a group with a circle and an &lt;image&gt;, set group opacity, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-group-with-a-circle-and-an-image-set-group-opacity-and-save-to-a-54725/create-a-group-with-a-circle-and-an-image-set-group-opacity-and-save-to-a-54725.cs) | `new SVGDocument("input.svg")`, `new SVGDocument()`, `document.Save(…)` |
| [Create a new SVG document programmatically and save it as an SVG file.](create-a-new-svg-document-programmatically-and-save-it-as-an-svg-file/create-a-new-svg-document-programmatically-and-save-it-as-an-svg-file.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Create a new SVG programmatically with several elements, then save it as an SVG file.](create-a-new-svg-programmatically-with-several-elements-then-save-it-as-an-54623/create-a-new-svg-programmatically-with-several-elements-then-save-it-as-an-54623.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a polyline, define its points attribute, append to root, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-polyline-define-its-points-attribute-append-to-root-and-save-to-a-54716/create-a-polyline-define-its-points-attribute-append-to-root-and-save-to-a-54716.cs) | `document.Save(…)` |
| [Create a polyline, set its fill attribute, append to root, and save as a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-polyline-set-its-fill-attribute-append-to-root-and-save-as-a-zip-54698/create-a-polyline-set-its-fill-attribute-append-to-root-and-save-as-a-zip-54698.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Create a polyline, set its points attribute, append to root, and save to a file.](create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file/create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a polyline, set its stroke color, append to root, and save to a file.](create-a-polyline-set-its-stroke-color-append-to-root-and-save-to-a-file/create-a-polyline-set-its-stroke-color-append-to-root-and-save-to-a-file.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Create a polyline, set points and fill attributes, append to root, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-polyline-set-points-and-fill-attributes-append-to-root-and-save-t-54730/create-a-polyline-set-points-and-fill-attributes-append-to-root-and-save-t-54730.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Create a polyline with points, stroke and stroke-width attributes, append it to an SVG document, and save a local SVG file.](create-a-polyline-with-points-stroke-and-stroke-width-attributes-append-it-54737/create-a-polyline-with-points-stroke-and-stroke-width-attributes-append-it-54737.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Create a polyline with specific points, append to root, and save the SVG to a file.](create-a-polyline-with-specific-points-append-to-root-and-save-the-svg-to-a-file/create-a-polyline-with-specific-points-append-to-root-and-save-the-svg-to-a-file.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create an empty SVG document using the default constructor and save as empty.svg.](create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Create an SVG document from a markup string and save as markup_created.svg.](create-an-svg-document-from-a-markup-string-and-save-as-markup-created-svg/create-an-svg-document-from-a-markup-string-and-save-as-markup-created-svg.cs) | `document.Save(…)` |
| [Edit an SVG by changing an attribute value of an element, then save the file.](edit-an-svg-by-changing-an-attribute-value-of-an-element-then-save-the-file/edit-an-svg-by-changing-an-attribute-value-of-an-element-then-save-the-file.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Insert a comment node into an SVG file and save the SVG with the new comment.](insert-a-comment-node-into-an-svg-file-and-save-the-svg-with-the-new-comment/insert-a-comment-node-into-an-svg-file-and-save-the-svg-with-the-new-comment.cs) | `document.Save(…)` |
| [Insert a new element that references an existing element, and save the modified SVG.](insert-a-new-element-that-references-an-existing-element-and-save-the-modi-54611/insert-a-new-element-that-references-an-existing-element-and-save-the-modi-54611.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Insert an &lt;image&gt; referencing a BMP file, set its height attribute, and save to a file.](insert-an-image-referencing-a-bmp-file-set-its-height-attribute-and-save-t-54729/insert-an-image-referencing-a-bmp-file-set-its-height-attribute-and-save-t-54729.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Insert an &lt;image&gt; referencing a local PNG, set width and height, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](insert-an-image-referencing-a-local-png-set-width-and-height-and-save-to-a-54705/insert-an-image-referencing-a-local-png-set-width-and-height-and-save-to-a-54705.cs) | `document.Save(…)` |
| [Insert an &lt;image&gt; referencing an local SVG file, set xlink:href, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](insert-an-image-referencing-an-local-svg-file-set-xlink-href-and-save-to-a-54719/insert-an-image-referencing-an-local-svg-file-set-xlink-href-and-save-to-a-54719.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Insert an &lt;image&gt; with a base64 PNG, set preserveAspectRatio, and save to a file.](insert-an-image-with-a-base64-png-set-preserveaspectratio-and-save-to-a-file/insert-an-image-with-a-base64-png-set-preserveaspectratio-and-save-to-a-file.cs) | `new SVGDocument()`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, access its root element, add a descriptive title, and save the updated SVG.](load-a-local-svg-access-its-root-element-add-a-descriptive-title-and-save-54696/load-a-local-svg-access-its-root-element-add-a-descriptive-title-and-save-54696.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG file, add a custom namespace attribute to the root element, and save.](load-a-local-svg-file-add-a-custom-namespace-attribute-to-the-root-element-54668/load-a-local-svg-file-add-a-custom-namespace-attribute-to-the-root-element-54668.cs) | `document.Save(…)` |
| [Load a local SVG file, add a new &lt;g&gt; group element and move existing shapes into it, and save.](load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650/load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG file, add a new &lt;rect&gt; element programmatically, and save.](load-a-local-svg-file-add-a-new-rect-element-programmatically-and-save/load-a-local-svg-file-add-a-new-rect-element-programmatically-and-save.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG file, add a new &lt;title&gt; element with descriptive text, and save.](load-a-local-svg-file-add-a-new-title-element-with-descriptive-text-and-save/load-a-local-svg-file-add-a-new-title-element-with-descriptive-text-and-save.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG file, add or update a metadata element with author information, and save.](load-a-local-svg-file-add-or-update-a-metadata-element-with-author-informa-54663/load-a-local-svg-file-add-or-update-a-metadata-element-with-author-informa-54663.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG file, clone an existing element, insert the clone, and save.](load-a-local-svg-file-clone-an-existing-element-insert-the-clone-and-save/load-a-local-svg-file-clone-an-existing-element-insert-the-clone-and-save.cs) | `document.Save(…)` |
| [Load a local SVG file, remove an existing &lt;circle&gt; element, and save.](load-a-local-svg-file-remove-an-existing-circle-element-and-save/load-a-local-svg-file-remove-an-existing-circle-element-and-save.cs) | `document.Save(…)` |
| [Load a local SVG file, remove an existing &lt;desc&gt; element, and save.](load-a-local-svg-file-remove-an-existing-desc-element-and-save/load-a-local-svg-file-remove-an-existing-desc-element-and-save.cs) | `document.Save(…)` |
| [Load a local SVG file, reorder child elements within the DOM, and save.](load-a-local-svg-file-reorder-child-elements-within-the-dom-and-save/load-a-local-svg-file-reorder-child-elements-within-the-dom-and-save.cs) | `document.Save(…)` |
| [Load a local SVG that references local images, wait for resource loading, embed those image resources through the documented resource handler, and save a self-contained SVG.](load-a-local-svg-that-references-local-images-wait-for-resource-loading-em-54674/load-a-local-svg-that-references-local-images-wait-for-resource-loading-em-54674.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Load an existing SVG file, add a new element to its DOM, and save the modified SVG.](load-an-existing-svg-file-add-a-new-element-to-its-dom-and-save-the-modified-svg/load-an-existing-svg-file-add-a-new-element-to-its-dom-and-save-the-modified-svg.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an existing SVG file into SVGDocument, modify a node attribute, and save the edited SVG.](load-an-existing-svg-file-into-svgdocument-modify-a-node-attribute-and-sav-54448/load-an-existing-svg-file-into-svgdocument-modify-a-node-attribute-and-sav-54448.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an existing SVG file, modify an attribute in the SVGDocument, and save the edited SVG.](load-an-existing-svg-file-modify-an-attribute-in-the-svgdocument-and-save-54480/load-an-existing-svg-file-modify-an-attribute-in-the-svgdocument-and-save-54480.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG document from a file, modify a visual attribute, and save the updated SVG.](load-an-svg-document-from-a-file-modify-a-visual-attribute-and-save-the-up-54486/load-an-svg-document-from-a-file-modify-a-visual-attribute-and-save-the-up-54486.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG document from a file, modify its title element, and save the edited SVG to disk.](load-an-svg-document-from-a-file-modify-its-title-element-and-save-the-edi-54472/load-an-svg-document-from-a-file-modify-its-title-element-and-save-the-edi-54472.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG document from a file, save it to a memory stream, then write the stream to output_from_stream.svg.](load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693/load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Load an SVG document from a memory stream and save it as streamed_input.svg.](load-an-svg-document-from-a-memory-stream-and-save-it-as-streamed-input-svg/load-an-svg-document-from-a-memory-stream-and-save-it-as-streamed-input-svg.cs) | `document.Save(…)` |
| [Load an SVG document, remove a child node, and save the cleaned SVG to a new file.](load-an-svg-document-remove-a-child-node-and-save-the-cleaned-svg-to-a-new-file/load-an-svg-document-remove-a-child-node-and-save-the-cleaned-svg-to-a-new-file.cs) | `document.Save(…)` |
| [Load an SVG file, change its size attributes, and save the modified SVG to disk.](load-an-svg-file-change-its-size-attributes-and-save-the-modified-svg-to-disk/load-an-svg-file-change-its-size-attributes-and-save-the-modified-svg-to-disk.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG file from a stream, modify its title element, and save as streamed_modified.svg.](load-an-svg-file-from-a-stream-modify-its-title-element-and-save-as-stream-54639/load-an-svg-file-from-a-stream-modify-its-title-element-and-save-as-stream-54639.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG file, save it to a memory stream, then write the stream contents to memory_saved.svg.](load-an-svg-file-save-it-to-a-memory-stream-then-write-the-stream-contents-54691/load-an-svg-file-save-it-to-a-memory-stream-then-write-the-stream-contents-54691.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Load an SVG from a stream, edit root attributes, and save the modified document into archive.zip.](load-an-svg-from-a-stream-edit-root-attributes-and-save-the-modified-docum-54694/load-an-svg-from-a-stream-edit-root-attributes-and-save-the-modified-docum-54694.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, modify a rectangle's geometry, and save the result to a file.](load-an-svg-modify-a-rectangle-s-geometry-and-save-the-result-to-a-file/load-an-svg-modify-a-rectangle-s-geometry-and-save-the-result-to-a-file.cs) | `document.Save(…)` |
| [Load an SVG, remove an existing element from its DOM, and store the edited SVG.](load-an-svg-remove-an-existing-element-from-its-dom-and-store-the-edited-svg/load-an-svg-remove-an-existing-element-from-its-dom-and-store-the-edited-svg.cs) | `document.Save(…)` |
| [Load an SVG, retrieve a group's style attribute, and write it to a local text file.](load-an-svg-retrieve-a-group-s-style-attribute-and-write-it-to-a-local-text-file/load-an-svg-retrieve-a-group-s-style-attribute-and-write-it-to-a-local-text-file.cs) |  |
| [Load an SVG, retrieve the class attribute of a specified element, and write it to a local text file.](load-an-svg-retrieve-the-class-attribute-of-a-specified-element-and-write-54740/load-an-svg-retrieve-the-class-attribute-of-a-specified-element-and-write-54740.cs) |  |
| [Load an SVG, retrieve the ID of a specified element, and write the ID to a local text file.](load-an-svg-retrieve-the-id-of-a-specified-element-and-write-the-id-to-a-l-54717/load-an-svg-retrieve-the-id-of-a-specified-element-and-write-the-id-to-a-l-54717.cs) |  |
| [Load an SVG, retrieve the root viewBox, copy its value to a local text report, and save the report.](load-an-svg-retrieve-the-root-viewbox-copy-its-value-to-a-local-text-repor-54706/load-an-svg-retrieve-the-root-viewbox-copy-its-value-to-a-local-text-repor-54706.cs) |  |
| [Open an SVGZ document, insert a new group of elements, and re‑save as SVGZ.](open-an-svgz-document-insert-a-new-group-of-elements-and-re-save-as-svgz/open-an-svgz-document-insert-a-new-group-of-elements-and-re-save-as-svgz.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Programmatically generate an SVG containing multiple elements and store the resulting SVG file.](programmatically-generate-an-svg-containing-multiple-elements-and-store-th-54619/programmatically-generate-an-svg-containing-multiple-elements-and-store-th-54619.cs) | `new SVGDocument()`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Rename an element identifier within an SVG DOM, then save the updated SVG document.](rename-an-element-identifier-within-an-svg-dom-then-save-the-updated-svg-d-54608/rename-an-element-identifier-within-an-svg-dom-then-save-the-updated-svg-d-54608.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Save an SVG document to a memory stream, then add the stream as an entry in archive.zip.](save-an-svg-document-to-a-memory-stream-then-add-the-stream-as-an-entry-in-54690/save-an-svg-document-to-a-memory-stream-then-add-the-stream-as-an-entry-in-54690.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Use a custom ResourceHandler to embed font files when saving the SVG to a memory stream; write the resulting stream bytes to a local SVG file.](use-a-custom-resourcehandler-to-embed-font-files-when-saving-the-svg-to-a-54722/use-a-custom-resourcehandler-to-embed-font-files-when-saving-the-svg-to-a-54722.cs) | `document.Save(…)` |
| [Use a custom ResourceHandler to embed local CSS files when saving the SVG to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](use-a-custom-resourcehandler-to-embed-local-css-files-when-saving-the-svg-54707/use-a-custom-resourcehandler-to-embed-local-css-files-when-saving-the-svg-54707.cs) | `document.Save(…)` |
| [Use a custom ResourceHandler to embed local JavaScript files when saving the SVG to a file.](use-a-custom-resourcehandler-to-embed-local-javascript-files-when-saving-t-54736/use-a-custom-resourcehandler-to-embed-local-javascript-files-when-saving-t-54736.cs) | `document.Save(…)` |
| [Use ZipResourceHandler to rename embedded image resources while saving the SVG to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](use-zipresourcehandler-to-rename-embedded-image-resources-while-saving-the-54727/use-zipresourcehandler-to-rename-embedded-image-resources-while-saving-the-54727.cs) | `document.Save(…)` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Loading SVG from files, streams, strings and URLs
- Saving self-contained SVG with embedded resources
- Packaging an SVG and its resources into an archive

---

Updated 2026-12-07 · 68 examples · [↑ Root agents.md](../agents.md)
