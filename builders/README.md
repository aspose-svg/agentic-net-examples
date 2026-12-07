# Builders — Aspose.SVG for .NET C# Examples

> 75 C# examples for **builders** with [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0: building SVG documents in code with the fluent SVG Builder API (SVGSVGElementBuilder and the element builders). Each example was built, run and its output files checked on `net10.0`.

## Statistics

| Metric | Value |
|--------|-------|
| Examples | 75 |
| Aspose.SVG Version | 26.9.0 |
| Target Framework | net10.0 |
| Last Updated | 2026-12-07 |

## Real-World Use Cases

- Generating charts, badges and icons as SVG from application data
- Producing diagrams and report graphics on a server without a drawing tool
- Building reusable SVG templates (symbols, gradients, filters) in code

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
| [Add a mask definition with a circle using AddDefs and apply it to another circle; attach the constructed elements and save a local SVG document.](add-a-mask-definition-with-a-circle-using-adddefs-and-apply-it-to-another-54844/add-a-mask-definition-with-a-circle-using-adddefs-and-apply-it-to-another-54844.cs) | [1 file(s)](add-a-mask-definition-with-a-circle-using-adddefs-and-apply-it-to-another-54844/outputs/) |
| [Add a text element using AddText, then apply a lambda to set its styles before saving the file; attach the constructed elements and save a local SVG document.](add-a-text-element-using-addtext-then-apply-a-lambda-to-set-its-styles-bef-54878/add-a-text-element-using-addtext-then-apply-a-lambda-to-set-its-styles-bef-54878.cs) | [1 file(s)](add-a-text-element-using-addtext-then-apply-a-lambda-to-set-its-styles-bef-54878/outputs/) |
| [Append a child element to the root &lt;svg&gt; using AppendChild method and then Save the document.](append-a-child-element-to-the-root-svg-using-appendchild-method-and-then-s-54889/append-a-child-element-to-the-root-svg-using-appendchild-method-and-then-s-54889.cs) | [1 file(s)](append-a-child-element-to-the-root-svg-using-appendchild-method-and-then-s-54889/outputs/) |
| [Append a newly built &lt;g&gt; element to the root &lt;svg&gt; using AppendChild and save.](append-a-newly-built-g-element-to-the-root-svg-using-appendchild-and-save/append-a-newly-built-g-element-to-the-root-svg-using-appendchild-and-save.cs) | [1 file(s)](append-a-newly-built-g-element-to-the-root-svg-using-appendchild-and-save/outputs/) |
| [Append the newly created &lt;circle&gt; element to the root &lt;svg&gt; element and then build the document; attach the constructed elements and save a local SVG document.](append-the-newly-created-circle-element-to-the-root-svg-element-and-then-b-54874/append-the-newly-created-circle-element-to-the-root-svg-element-and-then-b-54874.cs) | [1 file(s)](append-the-newly-created-circle-element-to-the-root-svg-element-and-then-b-54874/outputs/) |
| [Apply a lambda to assign multiple style properties to a &lt;polyline&gt; element, then append and save.](apply-a-lambda-to-assign-multiple-style-properties-to-a-polyline-element-t-54884/apply-a-lambda-to-assign-multiple-style-properties-to-a-polyline-element-t-54884.cs) | [1 file(s)](apply-a-lambda-to-assign-multiple-style-properties-to-a-polyline-element-t-54884/outputs/) |
| [Apply a lambda to set custom attributes on a &lt;circle&gt; before appending to root and saving; attach the constructed elements and save a local SVG document.](apply-a-lambda-to-set-custom-attributes-on-a-circle-before-appending-to-ro-54897/apply-a-lambda-to-set-custom-attributes-on-a-circle-before-appending-to-ro-54897.cs) | [1 file(s)](apply-a-lambda-to-set-custom-attributes-on-a-circle-before-appending-to-ro-54897/outputs/) |
| [Build a filter definition containing Gaussian blur, append the returned filter to defs, reference it from a circle, and save SVG.](build-a-filter-definition-containing-gaussian-blur-append-the-returned-fil-54860/build-a-filter-definition-containing-gaussian-blur-append-the-returned-fil-54860.cs) | [1 file(s)](build-a-filter-definition-containing-gaussian-blur-append-the-returned-fil-54860/outputs/) |
| [Build a group with SVGGElementBuilder.Build(document), append the returned group to an existing SVG root, and save SVG.](build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853/build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853.cs) | [1 file(s)](build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853/outputs/) |
| [Build a mask definition inside defs, reference it from a group of visible shapes, and save SVG.](build-a-mask-definition-inside-defs-reference-it-from-a-group-of-visible-s-54869/build-a-mask-definition-inside-defs-reference-it-from-a-group-of-visible-s-54869.cs) | [1 file(s)](build-a-mask-definition-inside-defs-reference-it-from-a-group-of-visible-s-54869/outputs/) |
| [Build a polyline with points using its element builder, append the returned element to an SVG root, and save the SVG document.](build-a-polyline-with-points-using-its-element-builder-append-the-returned-54885/build-a-polyline-with-points-using-its-element-builder-append-the-returned-54885.cs) | [1 file(s)](build-a-polyline-with-points-using-its-element-builder-append-the-returned-54885/outputs/) |
| [Build a root &lt;svg&gt; element, add a defs section with a filter, and save; use element-builder Build(document), attach returned children to the SVG root, and save the document.](build-a-root-svg-element-add-a-defs-section-with-a-filter-and-save-use-ele-54846/build-a-root-svg-element-add-a-defs-section-with-a-filter-and-save-use-ele-54846.cs) | [1 file(s)](build-a-root-svg-element-add-a-defs-section-with-a-filter-and-save-use-ele-54846/outputs/) |
| [Build and Save the SVG document after configuring attributes for all added elements using lambdas; use element-builder Build(document), attach returned children to the SVG root, and save the document.](build-and-save-the-svg-document-after-configuring-attributes-for-all-added-54900/build-and-save-the-svg-document-after-configuring-attributes-for-all-added-54900.cs) | [1 file(s)](build-and-save-the-svg-document-after-configuring-attributes-for-all-added-54900/outputs/) |
| [Build the document after modifying multiple existing elements with their respective builders and save; use element-builder Build(document), attach returned children to the SVG root, and save the document.](build-the-document-after-modifying-multiple-existing-elements-with-their-r-54891/build-the-document-after-modifying-multiple-existing-elements-with-their-r-54891.cs) | [1 file(s)](build-the-document-after-modifying-multiple-existing-elements-with-their-r-54891/outputs/) |
| [Build the SVG document after chaining multiple element builders and save the final output; use element-builder Build(document), attach returned children to the SVG root, and save the document.](build-the-svg-document-after-chaining-multiple-element-builders-and-save-t-54882/build-the-svg-document-after-chaining-multiple-element-builders-and-save-t-54882.cs) | [1 file(s)](build-the-svg-document-after-chaining-multiple-element-builders-and-save-t-54882/outputs/) |
| [Chain builder calls to create nested groups of elements, then Build and Save the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](chain-builder-calls-to-create-nested-groups-of-elements-then-build-and-sav-54895/chain-builder-calls-to-create-nested-groups-of-elements-then-build-and-sav-54895.cs) | [1 file(s)](chain-builder-calls-to-create-nested-groups-of-elements-then-build-and-sav-54895/outputs/) |
| [Chain multiple builder calls to create a &lt;circle&gt;, &lt;polyline&gt;, and text element within a single fluent statement; attach the constructed elements and save a local SVG document.](chain-multiple-builder-calls-to-create-a-circle-polyline-and-text-element-54881/chain-multiple-builder-calls-to-create-a-circle-polyline-and-text-element-54881.cs) | [1 file(s)](chain-multiple-builder-calls-to-create-a-circle-polyline-and-text-element-54881/outputs/) |
| [Configure a &lt;polyline&gt; builder's attributes with a lambda expression, append to root, and save the SVG.](configure-a-polyline-builder-s-attributes-with-a-lambda-expression-append-54876/configure-a-polyline-builder-s-attributes-with-a-lambda-expression-append-54876.cs) | [1 file(s)](configure-a-polyline-builder-s-attributes-with-a-lambda-expression-append-54876/outputs/) |
| [Create a &lt;circle&gt; element, set custom attributes via lambda, and append it to the root; attach the constructed elements and save a local SVG document.](create-a-circle-element-set-custom-attributes-via-lambda-and-append-it-to-54892/create-a-circle-element-set-custom-attributes-via-lambda-and-append-it-to-54892.cs) | [1 file(s)](create-a-circle-element-set-custom-attributes-via-lambda-and-append-it-to-54892/outputs/) |
| [Create a &lt;circle&gt; element, set custom attributes via lambda, append to root, and save.](create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save/create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save.cs) | [1 file(s)](create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save/outputs/) |
| [Create a &lt;circle&gt; element with a builder, configure its attributes, and append it to the root &lt;svg&gt;; attach the constructed elements and save a local SVG document.](create-a-circle-element-with-a-builder-configure-its-attributes-and-append-54872/create-a-circle-element-with-a-builder-configure-its-attributes-and-append-54872.cs) | [1 file(s)](create-a-circle-element-with-a-builder-configure-its-attributes-and-append-54872/outputs/) |
| [Create a circle element with a single fluent call and save the SVG document.](create-a-circle-element-with-a-single-fluent-call-and-save-the-svg-document/create-a-circle-element-with-a-single-fluent-call-and-save-the-svg-document.cs) | [1 file(s)](create-a-circle-element-with-a-single-fluent-call-and-save-the-svg-document/outputs/) |
| [Create a circle mask inside the root defs section using the SVG Builder API, reference it from a visible shape, and save SVG.](create-a-circle-mask-inside-the-root-defs-section-using-the-svg-builder-ap-54851/create-a-circle-mask-inside-the-root-defs-section-using-the-svg-builder-ap-54851.cs) | [1 file(s)](create-a-circle-mask-inside-the-root-defs-section-using-the-svg-builder-ap-54851/outputs/) |
| [Create a &lt;circle&gt; via builder, configure attributes and styles with a lambda, then build and save.](create-a-circle-via-builder-configure-attributes-and-styles-with-a-lambda-54890/create-a-circle-via-builder-configure-attributes-and-styles-with-a-lambda-54890.cs) | [1 file(s)](create-a-circle-via-builder-configure-attributes-and-styles-with-a-lambda-54890/outputs/) |
| [Create a clipPath containing a circle via AddDefs and use it to clip a group; attach the constructed elements and save a local SVG document.](create-a-clippath-containing-a-circle-via-adddefs-and-use-it-to-clip-a-gro-54845/create-a-clippath-containing-a-circle-via-adddefs-and-use-it-to-clip-a-gro-54845.cs) | [1 file(s)](create-a-clippath-containing-a-circle-via-adddefs-and-use-it-to-clip-a-gro-54845/outputs/) |
| [Create a complex SVG graphic by chaining builders for shapes, lines, and text, then save it.](create-a-complex-svg-graphic-by-chaining-builders-for-shapes-lines-and-tex-54886/create-a-complex-svg-graphic-by-chaining-builders-for-shapes-lines-and-tex-54886.cs) | [1 file(s)](create-a-complex-svg-graphic-by-chaining-builders-for-shapes-lines-and-tex-54886/outputs/) |
| [Create a group element using AddG, apply a rotation transformation, and append it to the root; attach the constructed elements and save a local SVG document.](create-a-group-element-using-addg-apply-a-rotation-transformation-and-appe-54836/create-a-group-element-using-addg-apply-a-rotation-transformation-and-appe-54836.cs) | [1 file(s)](create-a-group-element-using-addg-apply-a-rotation-transformation-and-appe-54836/outputs/) |
| [Create a group using AddG, apply scaling, then add a filter reference to a child circle; attach the constructed elements and save a local SVG document.](create-a-group-using-addg-apply-scaling-then-add-a-filter-reference-to-a-c-54866/create-a-group-using-addg-apply-scaling-then-add-a-filter-reference-to-a-c-54866.cs) | [1 file(s)](create-a-group-using-addg-apply-scaling-then-add-a-filter-reference-to-a-c-54866/outputs/) |
| [Create a group with AddG, apply a skewX transform through the builder's transform configuration, add a circle, and save SVG.](create-a-group-with-addg-apply-a-skewx-transform-through-the-builder-s-tra-54858/create-a-group-with-addg-apply-a-skewx-transform-through-the-builder-s-tra-54858.cs) | [1 file(s)](create-a-group-with-addg-apply-a-skewx-transform-through-the-builder-s-tra-54858/outputs/) |
| [Create a group with AddG, apply scaling transformation, then insert a circle inside; attach the constructed elements and save a local SVG document.](create-a-group-with-addg-apply-scaling-transformation-then-insert-a-circle-54849/create-a-group-with-addg-apply-scaling-transformation-then-insert-a-circle-54849.cs) | [1 file(s)](create-a-group-with-addg-apply-scaling-transformation-then-insert-a-circle-54849/outputs/) |
| [Create a group with AddG, apply translation, then modify an existing circle's radius via its builder; attach the constructed elements and save a local SVG document.](create-a-group-with-addg-apply-translation-then-modify-an-existing-circle-54862/create-a-group-with-addg-apply-translation-then-modify-an-existing-circle-54862.cs) | [1 file(s)](create-a-group-with-addg-apply-translation-then-modify-an-existing-circle-54862/outputs/) |
| [Create a nested group using two AddG calls, each applying different transformations, then save.](create-a-nested-group-using-two-addg-calls-each-applying-different-transfo-54843/create-a-nested-group-using-two-addg-calls-each-applying-different-transfo-54843.cs) | [1 file(s)](create-a-nested-group-using-two-addg-calls-each-applying-different-transfo-54843/outputs/) |
| [Create a &lt;polyline&gt; element, set custom attributes via lambda, and append it to the root; attach the constructed elements and save a local SVG document.](create-a-polyline-element-set-custom-attributes-via-lambda-and-append-it-t-54899/create-a-polyline-element-set-custom-attributes-via-lambda-and-append-it-t-54899.cs) | [1 file(s)](create-a-polyline-element-set-custom-attributes-via-lambda-and-append-it-t-54899/outputs/) |
| [Create a &lt;polyline&gt; element with a builder, define its attributes, and append it to the root &lt;svg&gt;; attach the constructed elements and save a local SVG document.](create-a-polyline-element-with-a-builder-define-its-attributes-and-append-54875/create-a-polyline-element-with-a-builder-define-its-attributes-and-append-54875.cs) | [1 file(s)](create-a-polyline-element-with-a-builder-define-its-attributes-and-append-54875/outputs/) |
| [Create a root &lt;svg&gt; element using SVGSVGElementBuilder and save the SVG file; use element-builder Build(document), attach returned children to the SVG root, and save the document.](create-a-root-svg-element-using-svgsvgelementbuilder-and-save-the-svg-file-54832/create-a-root-svg-element-using-svgsvgelementbuilder-and-save-the-svg-file-54832.cs) | [1 file(s)](create-a-root-svg-element-using-svgsvgelementbuilder-and-save-the-svg-file-54832/outputs/) |
| [Create an SVGDocument, call SVGSVGElementBuilder.Build(document) to construct a root containing a circle, attach the returned element when needed, and save SVG.](create-an-svgdocument-call-svgsvgelementbuilder-build-document-to-construc-54839/create-an-svgdocument-call-svgsvgelementbuilder-build-document-to-construc-54839.cs) | [1 file(s)](create-an-svgdocument-call-svgsvgelementbuilder-build-document-to-construc-54839/outputs/) |
| [Define a blur filter with id f11 in defs, apply it to a visible circle rather than a clipPath definition, and save SVG.](define-a-blur-filter-with-id-f11-in-defs-apply-it-to-a-visible-circle-rath-54870/define-a-blur-filter-with-id-f11-in-defs-apply-it-to-a-visible-circle-rath-54870.cs) | [1 file(s)](define-a-blur-filter-with-id-f11-in-defs-apply-it-to-a-visible-circle-rath-54870/outputs/) |
| [Define a clipPath with ID "clip1" using AddDefs and apply it to a group element; attach the constructed elements and save a local SVG document.](define-a-clippath-with-id-clip1-using-adddefs-and-apply-it-to-a-group-elem-54854/define-a-clippath-with-id-clip1-using-adddefs-and-apply-it-to-a-group-elem-54854.cs) | [1 file(s)](define-a-clippath-with-id-clip1-using-adddefs-and-apply-it-to-a-group-elem-54854/outputs/) |
| [Define a clipPath with ID "starClip" using AddDefs and apply it to a circle; attach the constructed elements and save a local SVG document.](define-a-clippath-with-id-starclip-using-adddefs-and-apply-it-to-a-circle-54835/define-a-clippath-with-id-starclip-using-adddefs-and-apply-it-to-a-circle-54835.cs) | [1 file(s)](define-a-clippath-with-id-starclip-using-adddefs-and-apply-it-to-a-circle-54835/outputs/) |
| [Define a filter with ID "blurFilter" using AddDefs and add it to the document; attach the constructed elements and save a local SVG document.](define-a-filter-with-id-blurfilter-using-adddefs-and-add-it-to-the-documen-54833/define-a-filter-with-id-blurfilter-using-adddefs-and-add-it-to-the-documen-54833.cs) | [1 file(s)](define-a-filter-with-id-blurfilter-using-adddefs-and-add-it-to-the-documen-54833/outputs/) |
| [Define a filter with ID "glow" using AddDefs and apply it to a group element; attach the constructed elements and save a local SVG document.](define-a-filter-with-id-glow-using-adddefs-and-apply-it-to-a-group-element-54857/define-a-filter-with-id-glow-using-adddefs-and-apply-it-to-a-group-element-54857.cs) | [1 file(s)](define-a-filter-with-id-glow-using-adddefs-and-apply-it-to-a-group-element-54857/outputs/) |
| [Define a filter with ID "shadow" using AddDefs and apply it to a circle; attach the constructed elements and save a local SVG document.](define-a-filter-with-id-shadow-using-adddefs-and-apply-it-to-a-circle-atta-54848/define-a-filter-with-id-shadow-using-adddefs-and-apply-it-to-a-circle-atta-54848.cs) | [1 file(s)](define-a-filter-with-id-shadow-using-adddefs-and-apply-it-to-a-circle-atta-54848/outputs/) |
| [Define a mask with ID "circleMask" using AddDefs and reference it from a circle; attach the constructed elements and save a local SVG document.](define-a-mask-with-id-circlemask-using-adddefs-and-reference-it-from-a-cir-54834/define-a-mask-with-id-circlemask-using-adddefs-and-reference-it-from-a-cir-54834.cs) | [1 file(s)](define-a-mask-with-id-circlemask-using-adddefs-and-reference-it-from-a-cir-54834/outputs/) |
| [Define a mask with ID "maskD" using AddDefs and apply it to a group element; attach the constructed elements and save a local SVG document.](define-a-mask-with-id-maskd-using-adddefs-and-apply-it-to-a-group-element-54867/define-a-mask-with-id-maskd-using-adddefs-and-apply-it-to-a-group-element-54867.cs) | [1 file(s)](define-a-mask-with-id-maskd-using-adddefs-and-apply-it-to-a-group-element-54867/outputs/) |
| [Define multiple clipPaths with unique IDs using AddDefs and apply each to separate circles; attach the constructed elements and save a local SVG document.](define-multiple-clippaths-with-unique-ids-using-adddefs-and-apply-each-to-54863/define-multiple-clippaths-with-unique-ids-using-adddefs-and-apply-each-to-54863.cs) | [1 file(s)](define-multiple-clippaths-with-unique-ids-using-adddefs-and-apply-each-to-54863/outputs/) |
| [Define multiple filters with distinct IDs using AddDefs and reference each from separate groups; attach the constructed elements and save a local SVG document.](define-multiple-filters-with-distinct-ids-using-adddefs-and-reference-each-54842/define-multiple-filters-with-distinct-ids-using-adddefs-and-reference-each-54842.cs) | [1 file(s)](define-multiple-filters-with-distinct-ids-using-adddefs-and-reference-each-54842/outputs/) |
| [Instantiate a new SVG document using the builder API and save it to a file.](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) | [1 file(s)](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/outputs/) |
| [Instantiate SVGGElementBuilder, add a circle with specific ID, and save the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svggelementbuilder-add-a-circle-with-specific-id-and-save-the-54850/instantiate-svggelementbuilder-add-a-circle-with-specific-id-and-save-the-54850.cs) | [1 file(s)](instantiate-svggelementbuilder-add-a-circle-with-specific-id-and-save-the-54850/outputs/) |
| [Instantiate SVGGElementBuilder, add four circles with IDs "c15" to "c18", and export SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svggelementbuilder-add-four-circles-with-ids-c15-to-c18-and-ex-54868/instantiate-svggelementbuilder-add-four-circles-with-ids-c15-to-c18-and-ex-54868.cs) | [1 file(s)](instantiate-svggelementbuilder-add-four-circles-with-ids-c15-to-c18-and-ex-54868/outputs/) |
| [Instantiate SVGGElementBuilder, add three circles with distinct IDs, and export the SVG file; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svggelementbuilder-add-three-circles-with-distinct-ids-and-exp-54859/instantiate-svggelementbuilder-add-three-circles-with-distinct-ids-and-exp-54859.cs) | [1 file(s)](instantiate-svggelementbuilder-add-three-circles-with-distinct-ids-and-exp-54859/outputs/) |
| [Instantiate SVGGElementBuilder to build a &lt;g&gt; element, add a circle child, and save; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svggelementbuilder-to-build-a-g-element-add-a-circle-child-and-54837/instantiate-svggelementbuilder-to-build-a-g-element-add-a-circle-child-and-54837.cs) | [1 file(s)](instantiate-svggelementbuilder-to-build-a-g-element-add-a-circle-child-and-54837/outputs/) |
| [Instantiate SVGSVGElementBuilder, add a defs block containing a mask, and save the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svgsvgelementbuilder-add-a-defs-block-containing-a-mask-and-sa-54855/instantiate-svgsvgelementbuilder-add-a-defs-block-containing-a-mask-and-sa-54855.cs) | [1 file(s)](instantiate-svgsvgelementbuilder-add-a-defs-block-containing-a-mask-and-sa-54855/outputs/) |
| [Instantiate SVGSVGElementBuilder, add a defs block with two filters, and save the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svgsvgelementbuilder-add-a-defs-block-with-two-filters-and-sav-54865/instantiate-svgsvgelementbuilder-add-a-defs-block-with-two-filters-and-sav-54865.cs) | [1 file(s)](instantiate-svgsvgelementbuilder-add-a-defs-block-with-two-filters-and-sav-54865/outputs/) |
| [Modify an existing circle element's radius via its builder and save the updated SVG.](modify-an-existing-circle-element-s-radius-via-its-builder-and-save-the-up-54840/modify-an-existing-circle-element-s-radius-via-its-builder-and-save-the-up-54840.cs) | [1 file(s)](modify-an-existing-circle-element-s-radius-via-its-builder-and-save-the-up-54840/outputs/) |
| [Modify an existing &lt;polyline&gt; element's attributes using its builder and rebuild the SVG document; attach the constructed elements and save a local SVG document.](modify-an-existing-polyline-element-s-attributes-using-its-builder-and-reb-54894/modify-an-existing-polyline-element-s-attributes-using-its-builder-and-reb-54894.cs) | [1 file(s)](modify-an-existing-polyline-element-s-attributes-using-its-builder-and-reb-54894/outputs/) |
| [Modify an existing SVGCircleElement using its builder, adjust its attributes, and rebuild the document; attach the constructed elements and save a local SVG document.](modify-an-existing-svgcircleelement-using-its-builder-adjust-its-attribute-54879/modify-an-existing-svgcircleelement-using-its-builder-adjust-its-attribute-54879.cs) | [1 file(s)](modify-an-existing-svgcircleelement-using-its-builder-adjust-its-attribute-54879/outputs/) |
| [Modify the position of an existing text element using its builder and rebuild the SVG; attach the constructed elements and save a local SVG document.](modify-the-position-of-an-existing-text-element-using-its-builder-and-rebu-54887/modify-the-position-of-an-existing-text-element-using-its-builder-and-rebu-54887.cs) | [1 file(s)](modify-the-position-of-an-existing-text-element-using-its-builder-and-rebu-54887/outputs/) |
| [Update attributes of an existing SVGCircleElement through its builder and save the changes.](update-attributes-of-an-existing-svgcircleelement-through-its-builder-and-54880/update-attributes-of-an-existing-svgcircleelement-through-its-builder-and-54880.cs) | [1 file(s)](update-attributes-of-an-existing-svgcircleelement-through-its-builder-and-54880/outputs/) |
| [Update the text content of an existing text element using its builder and then Save the file.](update-the-text-content-of-an-existing-text-element-using-its-builder-and-54898/update-the-text-content-of-an-existing-text-element-using-its-builder-and-54898.cs) | [1 file(s)](update-the-text-content-of-an-existing-text-element-using-its-builder-and-54898/outputs/) |
| [Use AddDefs to create a filter with ID "blur" and apply it to a group element; attach the constructed elements and save a local SVG document.](use-adddefs-to-create-a-filter-with-id-blur-and-apply-it-to-a-group-elemen-54864/use-adddefs-to-create-a-filter-with-id-blur-and-apply-it-to-a-group-elemen-54864.cs) | [1 file(s)](use-adddefs-to-create-a-filter-with-id-blur-and-apply-it-to-a-group-elemen-54864/outputs/) |
| [Use AddDefs to define a mask with ID "maskA" containing a circle and reference it; attach the constructed elements and save a local SVG document.](use-adddefs-to-define-a-mask-with-id-maska-containing-a-circle-and-referen-54861/use-adddefs-to-define-a-mask-with-id-maska-containing-a-circle-and-referen-54861.cs) | [1 file(s)](use-adddefs-to-define-a-mask-with-id-maska-containing-a-circle-and-referen-54861/outputs/) |
| [Use AddG to create a group, apply translation, then add a mask reference to a circle; attach the constructed elements and save a local SVG document.](use-addg-to-create-a-group-apply-translation-then-add-a-mask-reference-to-54852/use-addg-to-create-a-group-apply-translation-then-add-a-mask-reference-to-54852.cs) | [1 file(s)](use-addg-to-create-a-group-apply-translation-then-add-a-mask-reference-to-54852/outputs/) |
| [Use AddText method to add a text element with content and position to the SVG; attach the constructed elements and save a local SVG document.](use-addtext-method-to-add-a-text-element-with-content-and-position-to-the-54877/use-addtext-method-to-add-a-text-element-with-content-and-position-to-the-54877.cs) | [1 file(s)](use-addtext-method-to-add-a-text-element-with-content-and-position-to-the-54877/outputs/) |
| [Use AddText to place a label at specific coordinates, then configure its style with a lambda; attach the constructed elements and save a local SVG document.](use-addtext-to-place-a-label-at-specific-coordinates-then-configure-its-st-54893/use-addtext-to-place-a-label-at-specific-coordinates-then-configure-its-st-54893.cs) | [1 file(s)](use-addtext-to-place-a-label-at-specific-coordinates-then-configure-its-st-54893/outputs/) |
| [Use SVGElementBuilder base class to set common attributes for a new &lt;circle&gt;, append it, and save; use element-builder Build(document), attach returned children to the SVG root, and save the document.](use-svgelementbuilder-base-class-to-set-common-attributes-for-a-new-circle-54883/use-svgelementbuilder-base-class-to-set-common-attributes-for-a-new-circle-54883.cs) | [1 file(s)](use-svgelementbuilder-base-class-to-set-common-attributes-for-a-new-circle-54883/outputs/) |
| [Use SVGGElementBuilder to construct a group, add two circles, and export the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](use-svggelementbuilder-to-construct-a-group-add-two-circles-and-export-the-54847/use-svggelementbuilder-to-construct-a-group-add-two-circles-and-export-the-54847.cs) | [1 file(s)](use-svggelementbuilder-to-construct-a-group-add-two-circles-and-export-the-54847/outputs/) |
| [Use SVGSVGElementBuilder to set a custom attribute via lambda before adding child elements; use element-builder Build(document), attach returned children to the SVG root, and save the document.](use-svgsvgelementbuilder-to-set-a-custom-attribute-via-lambda-before-addin-54888/use-svgsvgelementbuilder-to-set-a-custom-attribute-via-lambda-before-addin-54888.cs) | [1 file(s)](use-svgsvgelementbuilder-to-set-a-custom-attribute-via-lambda-before-addin-54888/outputs/) |
| [Use the builder API to create multiple circles and polylines, then save the SVG to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](use-the-builder-api-to-create-multiple-circles-and-polylines-then-save-the-54701/use-the-builder-api-to-create-multiple-circles-and-polylines-then-save-the-54701.cs) | [1 file(s)](use-the-builder-api-to-create-multiple-circles-and-polylines-then-save-the-54701/outputs/) |
| [Use the builder API to generate a group of circles and save the SVG to a memory stream; write the resulting stream bytes to a local SVG file.](use-the-builder-api-to-generate-a-group-of-circles-and-save-the-svg-to-a-m-54711/use-the-builder-api-to-generate-a-group-of-circles-and-save-the-svg-to-a-m-54711.cs) | [1 file(s)](use-the-builder-api-to-generate-a-group-of-circles-and-save-the-svg-to-a-m-54711/outputs/) |
| [Use the fluent Builder API to instantiate a new SVG document, add elements, and Save it; use element-builder Build(document), attach returned children to the SVG root, and save the document.](use-the-fluent-builder-api-to-instantiate-a-new-svg-document-add-elements-54896/use-the-fluent-builder-api-to-instantiate-a-new-svg-document-add-elements-54896.cs) | [1 file(s)](use-the-fluent-builder-api-to-instantiate-a-new-svg-document-add-elements-54896/outputs/) |
| [Use the simplified fluent call to create a circle element with ID "c1" and save.](use-the-simplified-fluent-call-to-create-a-circle-element-with-id-c1-and-save/use-the-simplified-fluent-call-to-create-a-circle-element-with-id-c1-and-save.cs) | [1 file(s)](use-the-simplified-fluent-call-to-create-a-circle-element-with-id-c1-and-save/outputs/) |
| [Use the SVG Builder API to build a group containing multiple shapes and save as builder_group.svg.](use-the-svg-builder-api-to-build-a-group-containing-multiple-shapes-and-sa-54679/use-the-svg-builder-api-to-build-a-group-containing-multiple-shapes-and-sa-54679.cs) | [1 file(s)](use-the-svg-builder-api-to-build-a-group-containing-multiple-shapes-and-sa-54679/outputs/) |
| [Use the SVG Builder API to construct a rectangle with a solid fill and save as builder_rect.svg.](use-the-svg-builder-api-to-construct-a-rectangle-with-a-solid-fill-and-sav-54676/use-the-svg-builder-api-to-construct-a-rectangle-with-a-solid-fill-and-sav-54676.cs) | [1 file(s)](use-the-svg-builder-api-to-construct-a-rectangle-with-a-solid-fill-and-sav-54676/outputs/) |
| [Use the SVG Builder API to define symbols in a defs section and reference them, then save.](use-the-svg-builder-api-to-define-symbols-in-a-defs-section-and-reference-54685/use-the-svg-builder-api-to-define-symbols-in-a-defs-section-and-reference-54685.cs) | [1 file(s)](use-the-svg-builder-api-to-define-symbols-in-a-defs-section-and-reference-54685/outputs/) |
| [Use the SVG Builder API to embed a raster image into an SVG document and save.](use-the-svg-builder-api-to-embed-a-raster-image-into-an-svg-document-and-save/use-the-svg-builder-api-to-embed-a-raster-image-into-an-svg-document-and-save.cs) | [1 file(s)](use-the-svg-builder-api-to-embed-a-raster-image-into-an-svg-document-and-save/outputs/) |

## Quick Reference

| API | Shown in |
|-----|----------|
| `new SVGDocument("input.svg")` | [Build a group with SVGGElementBuilder.Build(document), append the returned group to an existing SVG root, and save SVG.](build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853/build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853.cs) |
| `new SVGDocument()` | [Instantiate a new SVG document using the builder API and save it to a file.](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `document.Save(…)` | [Instantiate a new SVG document using the builder API and save it to a file.](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `new SVGSVGElementBuilder()` | [Instantiate a new SVG document using the builder API and save it to a file.](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `element.SetAttribute(…)` | [Create a &lt;circle&gt; element, set custom attributes via lambda, append to root, and save.](create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save/create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save.cs) |

## Common Mistakes

**When setting animated attribute values on SVG filter elements, assign directly to the BaseVal property; do not access a non‑existent Value member.**

```csharp
// Wrong
dropShadow.Dx.BaseVal.Value = 2;
// Right
dropShadow.Dx.BaseVal = 2;
```

**Mask() takes Action&lt;MaskBuilder&gt;, not a string. To reference an existing &lt;mask&gt;, pass its id: .Mask(m =&gt; m.MaskSourceId("myMask"))**

```csharp
// Wrong
.Mask("url(#myMask)")
// Right
.Mask(m => m.MaskSourceId("myMask"))
```

**Use the SVG builder classes (e.g., SVGSVGElementBuilder) to set size attributes; the Width/Height extension methods are defined only for builder interfaces, not for SVG element instances.**

```csharp
// Wrong
document.RootElement.Width(400);
document.RootElement.Height(300);
// Right
new SVGSVGElementBuilder()
    .Width(400)
    .Height(300)
    .Build(document.RootElement);
```

**When setting a fill value, use the Paint type (e.g., Paint.None) instead of the Color enum, because Fill expects a Paint instance.**

```csharp
// Wrong
.Fill(Color.None)
// Right
.Fill(Paint.None)
```

## Related Categories

- [Nodes](../nodes/) — navigating and editing the SVG DOM: elements, attributes, CSS selectors and XPath
- [Paths](../paths/) — creating and editing SVG paths and basic shapes
- [Styles](../styles/) — styling SVG with CSS: style sheets, classes, inline styles and fonts
- [Paints](../paints/) — fills, strokes and patterns of SVG elements

## Resources

- [Aspose.SVG for .NET documentation](https://docs.aspose.com/svg/net/)
- [Aspose.SVG for .NET API reference](https://reference.aspose.com/svg/net/)
- [Aspose.SVG on NuGet](https://www.nuget.org/packages/Aspose.SVG)
- [Category agents.md](agents.md) — instructions for AI agents
- [Repository README](../README.md) — all categories

---

*75 examples · [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) 26.9.0 · Updated 2026-12-07*
