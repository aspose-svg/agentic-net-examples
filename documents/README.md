# Documents — Aspose.SVG for .NET C# Examples

> 68 C# examples for **documents** with [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0: loading, saving and managing SVG documents and their external resources. Each example was built, run and its output files checked on `net10.0`.

## Statistics

| Metric | Value |
|--------|-------|
| Examples | 68 |
| Aspose.SVG Version | 26.9.0 |
| Target Framework | net10.0 |
| Last Updated | 2026-12-07 |

## Real-World Use Cases

- Loading SVG from files, streams, strings and URLs
- Saving self-contained SVG with embedded resources
- Packaging an SVG and its resources into an archive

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
| [Access the root element, set the version attribute, and save the SVG to a memory stream; write the resulting stream bytes to a local SVG file.](access-the-root-element-set-the-version-attribute-and-save-the-svg-to-a-me-54724/access-the-root-element-set-the-version-attribute-and-save-the-svg-to-a-me-54724.cs) | [1 file(s)](access-the-root-element-set-the-version-attribute-and-save-the-svg-to-a-me-54724/outputs/) |
| [Access the root element, set the xmlns attribute, and save the SVG to a file.](access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file/access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file.cs) | [1 file(s)](access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file/outputs/) |
| [Add a metadata comment to an SVG DOM, then save the SVG with the new comment.](add-a-metadata-comment-to-an-svg-dom-then-save-the-svg-with-the-new-comment/add-a-metadata-comment-to-an-svg-dom-then-save-the-svg-with-the-new-comment.cs) | [1 file(s)](add-a-metadata-comment-to-an-svg-dom-then-save-the-svg-with-the-new-comment/outputs/) |
| [Add a new definition to an SVG, apply it to an element, and save the SVG.](add-a-new-definition-to-an-svg-apply-it-to-an-element-and-save-the-svg/add-a-new-definition-to-an-svg-apply-it-to-an-element-and-save-the-svg.cs) | [1 file(s)](add-a-new-definition-to-an-svg-apply-it-to-an-element-and-save-the-svg/outputs/) |
| [Apply ZipResourceHandler to compress embedded bitmap resources while saving the SVG to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](apply-zipresourcehandler-to-compress-embedded-bitmap-resources-while-savin-54708/apply-zipresourcehandler-to-compress-embedded-bitmap-resources-while-savin-54708.cs) | [1 file(s)](apply-zipresourcehandler-to-compress-embedded-bitmap-resources-while-savin-54708/outputs/) |
| [Build an SVG document and package it into a local ZIP archive using the documented custom ResourceHandler implementation and System.IO.Compression; save the resulting artifact to a local file.](build-an-svg-document-and-package-it-into-a-local-zip-archive-using-the-do-54687/build-an-svg-document-and-package-it-into-a-local-zip-archive-using-the-do-54687.cs) | [1 file(s)](build-an-svg-document-and-package-it-into-a-local-zip-archive-using-the-do-54687/outputs/) |
| [Create a circle element, append it to the root, and save the SVG to a file.](create-a-circle-element-append-it-to-the-root-and-save-the-svg-to-a-file/create-a-circle-element-append-it-to-the-root-and-save-the-svg-to-a-file.cs) | [1 file(s)](create-a-circle-element-append-it-to-the-root-and-save-the-svg-to-a-file/outputs/) |
| [Create a circle, set cx and cy attributes, append to root, and save to a memory stream; write the resulting stream bytes to a local SVG file.](create-a-circle-set-cx-and-cy-attributes-append-to-root-and-save-to-a-memo-54728/create-a-circle-set-cx-and-cy-attributes-append-to-root-and-save-to-a-memo-54728.cs) | [1 file(s)](create-a-circle-set-cx-and-cy-attributes-append-to-root-and-save-to-a-memo-54728/outputs/) |
| [Create a circle, set fill and opacity attributes, append to root, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-circle-set-fill-and-opacity-attributes-append-to-root-and-save-to-54735/create-a-circle-set-fill-and-opacity-attributes-append-to-root-and-save-to-54735.cs) | [1 file(s)](create-a-circle-set-fill-and-opacity-attributes-append-to-root-and-save-to-54735/outputs/) |
| [Create a circle, set its radius attribute, append to root, and save to a memory stream; write the resulting stream bytes to a local SVG file.](create-a-circle-set-its-radius-attribute-append-to-root-and-save-to-a-memo-54718/create-a-circle-set-its-radius-attribute-append-to-root-and-save-to-a-memo-54718.cs) | [1 file(s)](create-a-circle-set-its-radius-attribute-append-to-root-and-save-to-a-memo-54718/outputs/) |
| [Create a circle, set stroke and fill attributes, append to root, and save to a file.](create-a-circle-set-stroke-and-fill-attributes-append-to-root-and-save-to-a-file/create-a-circle-set-stroke-and-fill-attributes-append-to-root-and-save-to-a-file.cs) | [1 file(s)](create-a-circle-set-stroke-and-fill-attributes-append-to-root-and-save-to-a-file/outputs/) |
| [Create a group containing a circle and a polyline, set opacity, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-group-containing-a-circle-and-a-polyline-set-opacity-and-save-to-54713/create-a-group-containing-a-circle-and-a-polyline-set-opacity-and-save-to-54713.cs) | [1 file(s)](create-a-group-containing-a-circle-and-a-polyline-set-opacity-and-save-to-54713/outputs/) |
| [Create a group with a circle and an &lt;image&gt;, set group opacity, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-group-with-a-circle-and-an-image-set-group-opacity-and-save-to-a-54725/create-a-group-with-a-circle-and-an-image-set-group-opacity-and-save-to-a-54725.cs) | [1 file(s)](create-a-group-with-a-circle-and-an-image-set-group-opacity-and-save-to-a-54725/outputs/) |
| [Create a new SVG document programmatically and save it as an SVG file.](create-a-new-svg-document-programmatically-and-save-it-as-an-svg-file/create-a-new-svg-document-programmatically-and-save-it-as-an-svg-file.cs) | [1 file(s)](create-a-new-svg-document-programmatically-and-save-it-as-an-svg-file/outputs/) |
| [Create a new SVG programmatically with several elements, then save it as an SVG file.](create-a-new-svg-programmatically-with-several-elements-then-save-it-as-an-54623/create-a-new-svg-programmatically-with-several-elements-then-save-it-as-an-54623.cs) | [1 file(s)](create-a-new-svg-programmatically-with-several-elements-then-save-it-as-an-54623/outputs/) |
| [Create a polyline, define its points attribute, append to root, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-polyline-define-its-points-attribute-append-to-root-and-save-to-a-54716/create-a-polyline-define-its-points-attribute-append-to-root-and-save-to-a-54716.cs) | [1 file(s)](create-a-polyline-define-its-points-attribute-append-to-root-and-save-to-a-54716/outputs/) |
| [Create a polyline, set its fill attribute, append to root, and save as a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-polyline-set-its-fill-attribute-append-to-root-and-save-as-a-zip-54698/create-a-polyline-set-its-fill-attribute-append-to-root-and-save-as-a-zip-54698.cs) | [1 file(s)](create-a-polyline-set-its-fill-attribute-append-to-root-and-save-as-a-zip-54698/outputs/) |
| [Create a polyline, set its points attribute, append to root, and save to a file.](create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file/create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file.cs) | [1 file(s)](create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file/outputs/) |
| [Create a polyline, set its stroke color, append to root, and save to a file.](create-a-polyline-set-its-stroke-color-append-to-root-and-save-to-a-file/create-a-polyline-set-its-stroke-color-append-to-root-and-save-to-a-file.cs) | [1 file(s)](create-a-polyline-set-its-stroke-color-append-to-root-and-save-to-a-file/outputs/) |
| [Create a polyline, set points and fill attributes, append to root, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](create-a-polyline-set-points-and-fill-attributes-append-to-root-and-save-t-54730/create-a-polyline-set-points-and-fill-attributes-append-to-root-and-save-t-54730.cs) | [1 file(s)](create-a-polyline-set-points-and-fill-attributes-append-to-root-and-save-t-54730/outputs/) |
| [Create a polyline with points, stroke and stroke-width attributes, append it to an SVG document, and save a local SVG file.](create-a-polyline-with-points-stroke-and-stroke-width-attributes-append-it-54737/create-a-polyline-with-points-stroke-and-stroke-width-attributes-append-it-54737.cs) | [1 file(s)](create-a-polyline-with-points-stroke-and-stroke-width-attributes-append-it-54737/outputs/) |
| [Create a polyline with specific points, append to root, and save the SVG to a file.](create-a-polyline-with-specific-points-append-to-root-and-save-the-svg-to-a-file/create-a-polyline-with-specific-points-append-to-root-and-save-the-svg-to-a-file.cs) | [1 file(s)](create-a-polyline-with-specific-points-append-to-root-and-save-the-svg-to-a-file/outputs/) |
| [Create an empty SVG document using the default constructor and save as empty.svg.](create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg.cs) | [1 file(s)](create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/outputs/) |
| [Create an SVG document from a markup string and save as markup_created.svg.](create-an-svg-document-from-a-markup-string-and-save-as-markup-created-svg/create-an-svg-document-from-a-markup-string-and-save-as-markup-created-svg.cs) | [1 file(s)](create-an-svg-document-from-a-markup-string-and-save-as-markup-created-svg/outputs/) |
| [Edit an SVG by changing an attribute value of an element, then save the file.](edit-an-svg-by-changing-an-attribute-value-of-an-element-then-save-the-file/edit-an-svg-by-changing-an-attribute-value-of-an-element-then-save-the-file.cs) | [1 file(s)](edit-an-svg-by-changing-an-attribute-value-of-an-element-then-save-the-file/outputs/) |
| [Insert a comment node into an SVG file and save the SVG with the new comment.](insert-a-comment-node-into-an-svg-file-and-save-the-svg-with-the-new-comment/insert-a-comment-node-into-an-svg-file-and-save-the-svg-with-the-new-comment.cs) | [1 file(s)](insert-a-comment-node-into-an-svg-file-and-save-the-svg-with-the-new-comment/outputs/) |
| [Insert a new element that references an existing element, and save the modified SVG.](insert-a-new-element-that-references-an-existing-element-and-save-the-modi-54611/insert-a-new-element-that-references-an-existing-element-and-save-the-modi-54611.cs) | [1 file(s)](insert-a-new-element-that-references-an-existing-element-and-save-the-modi-54611/outputs/) |
| [Insert an &lt;image&gt; referencing a BMP file, set its height attribute, and save to a file.](insert-an-image-referencing-a-bmp-file-set-its-height-attribute-and-save-t-54729/insert-an-image-referencing-a-bmp-file-set-its-height-attribute-and-save-t-54729.cs) | [1 file(s)](insert-an-image-referencing-a-bmp-file-set-its-height-attribute-and-save-t-54729/outputs/) |
| [Insert an &lt;image&gt; referencing a local PNG, set width and height, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](insert-an-image-referencing-a-local-png-set-width-and-height-and-save-to-a-54705/insert-an-image-referencing-a-local-png-set-width-and-height-and-save-to-a-54705.cs) | [1 file(s)](insert-an-image-referencing-a-local-png-set-width-and-height-and-save-to-a-54705/outputs/) |
| [Insert an &lt;image&gt; referencing an local SVG file, set xlink:href, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](insert-an-image-referencing-an-local-svg-file-set-xlink-href-and-save-to-a-54719/insert-an-image-referencing-an-local-svg-file-set-xlink-href-and-save-to-a-54719.cs) | [1 file(s)](insert-an-image-referencing-an-local-svg-file-set-xlink-href-and-save-to-a-54719/outputs/) |
| [Insert an &lt;image&gt; with a base64 PNG, set preserveAspectRatio, and save to a file.](insert-an-image-with-a-base64-png-set-preserveaspectratio-and-save-to-a-file/insert-an-image-with-a-base64-png-set-preserveaspectratio-and-save-to-a-file.cs) | [1 file(s)](insert-an-image-with-a-base64-png-set-preserveaspectratio-and-save-to-a-file/outputs/) |
| [Load a local SVG, access its root element, add a descriptive title, and save the updated SVG.](load-a-local-svg-access-its-root-element-add-a-descriptive-title-and-save-54696/load-a-local-svg-access-its-root-element-add-a-descriptive-title-and-save-54696.cs) | [1 file(s)](load-a-local-svg-access-its-root-element-add-a-descriptive-title-and-save-54696/outputs/) |
| [Load a local SVG file, add a custom namespace attribute to the root element, and save.](load-a-local-svg-file-add-a-custom-namespace-attribute-to-the-root-element-54668/load-a-local-svg-file-add-a-custom-namespace-attribute-to-the-root-element-54668.cs) | [1 file(s)](load-a-local-svg-file-add-a-custom-namespace-attribute-to-the-root-element-54668/outputs/) |
| [Load a local SVG file, add a new &lt;g&gt; group element and move existing shapes into it, and save.](load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650/load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650.cs) | [1 file(s)](load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650/outputs/) |
| [Load a local SVG file, add a new &lt;rect&gt; element programmatically, and save.](load-a-local-svg-file-add-a-new-rect-element-programmatically-and-save/load-a-local-svg-file-add-a-new-rect-element-programmatically-and-save.cs) | [1 file(s)](load-a-local-svg-file-add-a-new-rect-element-programmatically-and-save/outputs/) |
| [Load a local SVG file, add a new &lt;title&gt; element with descriptive text, and save.](load-a-local-svg-file-add-a-new-title-element-with-descriptive-text-and-save/load-a-local-svg-file-add-a-new-title-element-with-descriptive-text-and-save.cs) | [1 file(s)](load-a-local-svg-file-add-a-new-title-element-with-descriptive-text-and-save/outputs/) |
| [Load a local SVG file, add or update a metadata element with author information, and save.](load-a-local-svg-file-add-or-update-a-metadata-element-with-author-informa-54663/load-a-local-svg-file-add-or-update-a-metadata-element-with-author-informa-54663.cs) | [1 file(s)](load-a-local-svg-file-add-or-update-a-metadata-element-with-author-informa-54663/outputs/) |
| [Load a local SVG file, clone an existing element, insert the clone, and save.](load-a-local-svg-file-clone-an-existing-element-insert-the-clone-and-save/load-a-local-svg-file-clone-an-existing-element-insert-the-clone-and-save.cs) | [1 file(s)](load-a-local-svg-file-clone-an-existing-element-insert-the-clone-and-save/outputs/) |
| [Load a local SVG file, remove an existing &lt;circle&gt; element, and save.](load-a-local-svg-file-remove-an-existing-circle-element-and-save/load-a-local-svg-file-remove-an-existing-circle-element-and-save.cs) | [1 file(s)](load-a-local-svg-file-remove-an-existing-circle-element-and-save/outputs/) |
| [Load a local SVG file, remove an existing &lt;desc&gt; element, and save.](load-a-local-svg-file-remove-an-existing-desc-element-and-save/load-a-local-svg-file-remove-an-existing-desc-element-and-save.cs) | [1 file(s)](load-a-local-svg-file-remove-an-existing-desc-element-and-save/outputs/) |
| [Load a local SVG file, reorder child elements within the DOM, and save.](load-a-local-svg-file-reorder-child-elements-within-the-dom-and-save/load-a-local-svg-file-reorder-child-elements-within-the-dom-and-save.cs) | [1 file(s)](load-a-local-svg-file-reorder-child-elements-within-the-dom-and-save/outputs/) |
| [Load a local SVG that references local images, wait for resource loading, embed those image resources through the documented resource handler, and save a self-contained SVG.](load-a-local-svg-that-references-local-images-wait-for-resource-loading-em-54674/load-a-local-svg-that-references-local-images-wait-for-resource-loading-em-54674.cs) | [2 file(s)](load-a-local-svg-that-references-local-images-wait-for-resource-loading-em-54674/outputs/) |
| [Load an existing SVG file, add a new element to its DOM, and save the modified SVG.](load-an-existing-svg-file-add-a-new-element-to-its-dom-and-save-the-modified-svg/load-an-existing-svg-file-add-a-new-element-to-its-dom-and-save-the-modified-svg.cs) | [1 file(s)](load-an-existing-svg-file-add-a-new-element-to-its-dom-and-save-the-modified-svg/outputs/) |
| [Load an existing SVG file into SVGDocument, modify a node attribute, and save the edited SVG.](load-an-existing-svg-file-into-svgdocument-modify-a-node-attribute-and-sav-54448/load-an-existing-svg-file-into-svgdocument-modify-a-node-attribute-and-sav-54448.cs) | [1 file(s)](load-an-existing-svg-file-into-svgdocument-modify-a-node-attribute-and-sav-54448/outputs/) |
| [Load an existing SVG file, modify an attribute in the SVGDocument, and save the edited SVG.](load-an-existing-svg-file-modify-an-attribute-in-the-svgdocument-and-save-54480/load-an-existing-svg-file-modify-an-attribute-in-the-svgdocument-and-save-54480.cs) | [1 file(s)](load-an-existing-svg-file-modify-an-attribute-in-the-svgdocument-and-save-54480/outputs/) |
| [Load an SVG document from a file, modify a visual attribute, and save the updated SVG.](load-an-svg-document-from-a-file-modify-a-visual-attribute-and-save-the-up-54486/load-an-svg-document-from-a-file-modify-a-visual-attribute-and-save-the-up-54486.cs) | [1 file(s)](load-an-svg-document-from-a-file-modify-a-visual-attribute-and-save-the-up-54486/outputs/) |
| [Load an SVG document from a file, modify its title element, and save the edited SVG to disk.](load-an-svg-document-from-a-file-modify-its-title-element-and-save-the-edi-54472/load-an-svg-document-from-a-file-modify-its-title-element-and-save-the-edi-54472.cs) | [1 file(s)](load-an-svg-document-from-a-file-modify-its-title-element-and-save-the-edi-54472/outputs/) |
| [Load an SVG document from a file, save it to a memory stream, then write the stream to output_from_stream.svg.](load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693/load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693.cs) | [1 file(s)](load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693/outputs/) |
| [Load an SVG document from a memory stream and save it as streamed_input.svg.](load-an-svg-document-from-a-memory-stream-and-save-it-as-streamed-input-svg/load-an-svg-document-from-a-memory-stream-and-save-it-as-streamed-input-svg.cs) | [1 file(s)](load-an-svg-document-from-a-memory-stream-and-save-it-as-streamed-input-svg/outputs/) |
| [Load an SVG document, remove a child node, and save the cleaned SVG to a new file.](load-an-svg-document-remove-a-child-node-and-save-the-cleaned-svg-to-a-new-file/load-an-svg-document-remove-a-child-node-and-save-the-cleaned-svg-to-a-new-file.cs) | [1 file(s)](load-an-svg-document-remove-a-child-node-and-save-the-cleaned-svg-to-a-new-file/outputs/) |
| [Load an SVG file, change its size attributes, and save the modified SVG to disk.](load-an-svg-file-change-its-size-attributes-and-save-the-modified-svg-to-disk/load-an-svg-file-change-its-size-attributes-and-save-the-modified-svg-to-disk.cs) | [1 file(s)](load-an-svg-file-change-its-size-attributes-and-save-the-modified-svg-to-disk/outputs/) |
| [Load an SVG file from a stream, modify its title element, and save as streamed_modified.svg.](load-an-svg-file-from-a-stream-modify-its-title-element-and-save-as-stream-54639/load-an-svg-file-from-a-stream-modify-its-title-element-and-save-as-stream-54639.cs) | [1 file(s)](load-an-svg-file-from-a-stream-modify-its-title-element-and-save-as-stream-54639/outputs/) |
| [Load an SVG file, save it to a memory stream, then write the stream contents to memory_saved.svg.](load-an-svg-file-save-it-to-a-memory-stream-then-write-the-stream-contents-54691/load-an-svg-file-save-it-to-a-memory-stream-then-write-the-stream-contents-54691.cs) | [1 file(s)](load-an-svg-file-save-it-to-a-memory-stream-then-write-the-stream-contents-54691/outputs/) |
| [Load an SVG from a stream, edit root attributes, and save the modified document into archive.zip.](load-an-svg-from-a-stream-edit-root-attributes-and-save-the-modified-docum-54694/load-an-svg-from-a-stream-edit-root-attributes-and-save-the-modified-docum-54694.cs) | [1 file(s)](load-an-svg-from-a-stream-edit-root-attributes-and-save-the-modified-docum-54694/outputs/) |
| [Load an SVG, modify a rectangle's geometry, and save the result to a file.](load-an-svg-modify-a-rectangle-s-geometry-and-save-the-result-to-a-file/load-an-svg-modify-a-rectangle-s-geometry-and-save-the-result-to-a-file.cs) | [1 file(s)](load-an-svg-modify-a-rectangle-s-geometry-and-save-the-result-to-a-file/outputs/) |
| [Load an SVG, remove an existing element from its DOM, and store the edited SVG.](load-an-svg-remove-an-existing-element-from-its-dom-and-store-the-edited-svg/load-an-svg-remove-an-existing-element-from-its-dom-and-store-the-edited-svg.cs) | [1 file(s)](load-an-svg-remove-an-existing-element-from-its-dom-and-store-the-edited-svg/outputs/) |
| [Load an SVG, retrieve a group's style attribute, and write it to a local text file.](load-an-svg-retrieve-a-group-s-style-attribute-and-write-it-to-a-local-text-file/load-an-svg-retrieve-a-group-s-style-attribute-and-write-it-to-a-local-text-file.cs) | [1 file(s)](load-an-svg-retrieve-a-group-s-style-attribute-and-write-it-to-a-local-text-file/outputs/) |
| [Load an SVG, retrieve the class attribute of a specified element, and write it to a local text file.](load-an-svg-retrieve-the-class-attribute-of-a-specified-element-and-write-54740/load-an-svg-retrieve-the-class-attribute-of-a-specified-element-and-write-54740.cs) | [1 file(s)](load-an-svg-retrieve-the-class-attribute-of-a-specified-element-and-write-54740/outputs/) |
| [Load an SVG, retrieve the ID of a specified element, and write the ID to a local text file.](load-an-svg-retrieve-the-id-of-a-specified-element-and-write-the-id-to-a-l-54717/load-an-svg-retrieve-the-id-of-a-specified-element-and-write-the-id-to-a-l-54717.cs) | [1 file(s)](load-an-svg-retrieve-the-id-of-a-specified-element-and-write-the-id-to-a-l-54717/outputs/) |
| [Load an SVG, retrieve the root viewBox, copy its value to a local text report, and save the report.](load-an-svg-retrieve-the-root-viewbox-copy-its-value-to-a-local-text-repor-54706/load-an-svg-retrieve-the-root-viewbox-copy-its-value-to-a-local-text-repor-54706.cs) | [1 file(s)](load-an-svg-retrieve-the-root-viewbox-copy-its-value-to-a-local-text-repor-54706/outputs/) |
| [Open an SVGZ document, insert a new group of elements, and re‑save as SVGZ.](open-an-svgz-document-insert-a-new-group-of-elements-and-re-save-as-svgz/open-an-svgz-document-insert-a-new-group-of-elements-and-re-save-as-svgz.cs) | [1 file(s)](open-an-svgz-document-insert-a-new-group-of-elements-and-re-save-as-svgz/outputs/) |
| [Programmatically generate an SVG containing multiple elements and store the resulting SVG file.](programmatically-generate-an-svg-containing-multiple-elements-and-store-th-54619/programmatically-generate-an-svg-containing-multiple-elements-and-store-th-54619.cs) | [1 file(s)](programmatically-generate-an-svg-containing-multiple-elements-and-store-th-54619/outputs/) |
| [Rename an element identifier within an SVG DOM, then save the updated SVG document.](rename-an-element-identifier-within-an-svg-dom-then-save-the-updated-svg-d-54608/rename-an-element-identifier-within-an-svg-dom-then-save-the-updated-svg-d-54608.cs) | [1 file(s)](rename-an-element-identifier-within-an-svg-dom-then-save-the-updated-svg-d-54608/outputs/) |
| [Save an SVG document to a memory stream, then add the stream as an entry in archive.zip.](save-an-svg-document-to-a-memory-stream-then-add-the-stream-as-an-entry-in-54690/save-an-svg-document-to-a-memory-stream-then-add-the-stream-as-an-entry-in-54690.cs) | [1 file(s)](save-an-svg-document-to-a-memory-stream-then-add-the-stream-as-an-entry-in-54690/outputs/) |
| [Use a custom ResourceHandler to embed font files when saving the SVG to a memory stream; write the resulting stream bytes to a local SVG file.](use-a-custom-resourcehandler-to-embed-font-files-when-saving-the-svg-to-a-54722/use-a-custom-resourcehandler-to-embed-font-files-when-saving-the-svg-to-a-54722.cs) | [2 not included](use-a-custom-resourcehandler-to-embed-font-files-when-saving-the-svg-to-a-54722/outputs/README.md) |
| [Use a custom ResourceHandler to embed local CSS files when saving the SVG to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](use-a-custom-resourcehandler-to-embed-local-css-files-when-saving-the-svg-54707/use-a-custom-resourcehandler-to-embed-local-css-files-when-saving-the-svg-54707.cs) | [1 file(s)](use-a-custom-resourcehandler-to-embed-local-css-files-when-saving-the-svg-54707/outputs/) |
| [Use a custom ResourceHandler to embed local JavaScript files when saving the SVG to a file.](use-a-custom-resourcehandler-to-embed-local-javascript-files-when-saving-t-54736/use-a-custom-resourcehandler-to-embed-local-javascript-files-when-saving-t-54736.cs) | [3 file(s)](use-a-custom-resourcehandler-to-embed-local-javascript-files-when-saving-t-54736/outputs/) |
| [Use ZipResourceHandler to rename embedded image resources while saving the SVG to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](use-zipresourcehandler-to-rename-embedded-image-resources-while-saving-the-54727/use-zipresourcehandler-to-rename-embedded-image-resources-while-saving-the-54727.cs) | [2 file(s)](use-zipresourcehandler-to-rename-embedded-image-resources-while-saving-the-54727/outputs/) |

> **Not included:** 2 output file(s) of 1 example(s) are not in this repository: font files, and SVGs that embed a font as base64 data, because fonts copied from Windows may not be redistributed. The code is complete; running the example creates the missing files with the fonts on your computer. Follow the *not included* link for the file names.

## Quick Reference

| API | Shown in |
|-----|----------|
| `new SVGDocument("input.svg")` | [Load an SVG document from a file, save it to a memory stream, then write the stream to output_from_stream.svg.](load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693/load-an-svg-document-from-a-file-save-it-to-a-memory-stream-then-write-the-54693.cs) |
| `new SVGDocument()` | [Create an empty SVG document using the default constructor and save as empty.svg.](create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg.cs) |
| `document.Save(…)` | [Create an empty SVG document using the default constructor and save as empty.svg.](create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg/create-an-empty-svg-document-using-the-default-constructor-and-save-as-empty-svg.cs) |
| `document.QuerySelectorAll(…)` | [Load a local SVG file, add a new &lt;g&gt; group element and move existing shapes into it, and save.](load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650/load-a-local-svg-file-add-a-new-g-group-element-and-move-existing-shapes-i-54650.cs) |
| `document.CreateElementNS(…)` | [Create a polyline, set its points attribute, append to root, and save to a file.](create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file/create-a-polyline-set-its-points-attribute-append-to-root-and-save-to-a-file.cs) |
| `element.SetAttribute(…)` | [Access the root element, set the xmlns attribute, and save the SVG to a file.](access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file/access-the-root-element-set-the-xmlns-attribute-and-save-the-svg-to-a-file.cs) |

## Common Mistakes

**When finalizing an SVG element with Build, supply the owning SVGDocument as the argument.**

```csharp
// Wrong
.Build()
// Right
.Build(document)
```

**Avoid the usage that caused CS0266: Cannot implicitly convert type 'Aspose.Svg.SVGElement' to 'Aspose.Svg.SVGGElement'. An explicit conversion exists (are you missing a cast?)**

```csharp
// Wrong
SVGGElement group = new SVGGElementBuilder()
SVGCircleElement circle = new SVGCircleElementBuilder()
SVGPolylineElement polyline = new SVGPolylineElementBuilder()
Console.WriteLine($"Saved output.zip");
// Right
SVGGElement group = (SVGGElement)new SVGGElementBuilder()
SVGCircleElement circle = (SVGCircleElement)new SVGCircleElementBuilder()
SVGPolylineElement polyline = (SVGPolylineElement)new SVGPolylineElementBuilder()
Console.WriteLine($"Saved {zipPath}");
```

**Import the Aspose.Svg.Builder namespace to access element builder types.**

```csharp
// Wrong
using Aspose.Svg; // missing Builder namespace
// Right
using Aspose.Svg.Builder;
```

**Do not call AddImage on an SVG element; the AddImage extension method requires a builder type that implements ISVGElementBuilder or ICompositeElementBuilder.**

```csharp
// Wrong
svgRoot.AddImage(img => { img.Href("image.bmp"); img.Height(120); });
// Right
SVGImageElement imageElement = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
imageElement.SetAttribute("href", "image.bmp");
imageElement.SetAttribute("height", "120");
svgRoot.AppendChild(imageElement);
```

## Related Categories

- [Nodes](../nodes/) — navigating and editing the SVG DOM: elements, attributes, CSS selectors and XPath
- [Conversion](../conversion/) — converting and rendering SVG to raster images, PDF and XPS, and vectorizing raster images to SVG
- [Configuration](../configuration/) — configuring the environment SVG documents load and render in (Configuration, services, sandboxing and user-agent settings)

## Resources

- [Aspose.SVG for .NET documentation](https://docs.aspose.com/svg/net/)
- [Aspose.SVG for .NET API reference](https://reference.aspose.com/svg/net/)
- [Aspose.SVG on NuGet](https://www.nuget.org/packages/Aspose.SVG)
- [Category agents.md](agents.md) — instructions for AI agents
- [Repository README](../README.md) — all categories

---

*68 examples · [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0 · Updated 2026-12-07*
