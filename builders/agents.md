---
category: builders
display_name: Builders
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 75
generated: 2026-12-07
parent: ../agents.md
---

# Builders

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Builders**: building SVG documents in code with the fluent SVG Builder API (SVGSVGElementBuilder and the element builders).

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Builders** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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
| `Aspose.Svg` | 75 | SVGDocument and the SVG element types |
| `Aspose.Svg.Builder` | 75 | fluent SVG Builder API |
| `System` | 69 | Console, Math, exceptions |
| `System.Drawing` | 59 | Color for the builder API |
| `System.Linq` | 9 | LINQ queries |
| `System.IO` | 3 | files, streams and paths |
| `Aspose.Svg.Saving` | 2 | save options (SVG, image, PDF, XPS) |
| `Aspose.Svg.Saving.ResourceHandlers` | 2 | resource handlers for saving |
| `System.IO.Compression` | 1 | zip archives |

## Common Mistakes

Verified corrections learned while generating this category:

### When setting animated attribute values on SVG filter elements, assign directly to the BaseVal property; do not access a non‑existent Value member.

❌ Wrong:
```csharp
dropShadow.Dx.BaseVal.Value = 2;
```

✅ Right:
```csharp
dropShadow.Dx.BaseVal = 2;
```

### Mask() takes Action&lt;MaskBuilder&gt;, not a string. To reference an existing &lt;mask&gt;, pass its id: .Mask(m =&gt; m.MaskSourceId("myMask"))

❌ Wrong:
```csharp
.Mask("url(#myMask)")
```

✅ Right:
```csharp
.Mask(m => m.MaskSourceId("myMask"))
```

### Use the SVG builder classes (e.g., SVGSVGElementBuilder) to set size attributes; the Width/Height extension methods are defined only for builder interfaces, not for SVG element instances.

❌ Wrong:
```csharp
document.RootElement.Width(400);
document.RootElement.Height(300);
```

✅ Right:
```csharp
new SVGSVGElementBuilder()
    .Width(400)
    .Height(300)
    .Build(document.RootElement);
```

### When setting a fill value, use the Paint type (e.g., Paint.None) instead of the Color enum, because Fill expects a Paint instance.

❌ Wrong:
```csharp
.Fill(Color.None)
```

✅ Right:
```csharp
.Fill(Paint.None)
```

### Use the combined StdDeviation overload on SVGFEGaussianBlurElementBuilder instead of non‑existent StdDeviationX/Y methods.

❌ Wrong:
```csharp
.StdDeviationX(5).StdDeviationY(5)
```

✅ Right:
```csharp
.StdDeviation(5, 5)
```

### Calling .Build(document) creates the element but does not automatically insert it into the DOM; you must append it to the desired parent (e.g., the root) yourself.

❌ Wrong:
```csharp
new SVGCircleElementBuilder()... .Build(document); // assumes automatic attachment
```

✅ Right:
```csharp
var circle = new SVGCircleElementBuilder()... .Build(document);
svgRoot.AppendChild(circle);
```

### To construct the SVG document hierarchy, start with SVGSVGElementBuilder for the root &lt;svg&gt; element; do not call Build on SVGGElementBuilder with the document root element.

❌ Wrong:
```csharp
new SVGGElementBuilder()... .Build(document.RootElement);
```

✅ Right:
```csharp
new SVGSVGElementBuilder()... .AddG(g => { ... }).Build(document.RootElement);
```

### When adding a &lt;g&gt; element with Aspose.SVG Builder, use the Transform builder to apply geometric transforms; the generic Rotate extension is only for builders implementing ITextContentPositioningAttributeSetter and cannot be called directly on SVGGElementBuilder.

❌ Wrong:
```csharp
.Rotate(45)
```

✅ Right:
```csharp
.Transform(t => t.Rotate(45))
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Build a group with SVGGElementBuilder.Build(document), append the returned group to an existing SVG root, and save SVG.](build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853/build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853.cs) |
| `new SVGDocument()` | [Instantiate a new SVG document using the builder API and save it to a file.](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `document.Save(…)` | [Instantiate a new SVG document using the builder API and save it to a file.](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `new SVGSVGElementBuilder()` | [Instantiate a new SVG document using the builder API and save it to a file.](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) |
| `element.SetAttribute(…)` | [Create a &lt;circle&gt; element, set custom attributes via lambda, append to root, and save.](create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save/create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Add a mask definition with a circle using AddDefs and apply it to another circle; attach the constructed elements and save a local SVG document.](add-a-mask-definition-with-a-circle-using-adddefs-and-apply-it-to-another-54844/add-a-mask-definition-with-a-circle-using-adddefs-and-apply-it-to-another-54844.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Add a text element using AddText, then apply a lambda to set its styles before saving the file; attach the constructed elements and save a local SVG document.](add-a-text-element-using-addtext-then-apply-a-lambda-to-set-its-styles-bef-54878/add-a-text-element-using-addtext-then-apply-a-lambda-to-set-its-styles-bef-54878.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Append a child element to the root &lt;svg&gt; using AppendChild method and then Save the document.](append-a-child-element-to-the-root-svg-using-appendchild-method-and-then-s-54889/append-a-child-element-to-the-root-svg-using-appendchild-method-and-then-s-54889.cs) | `document.Save(…)` |
| [Append a newly built &lt;g&gt; element to the root &lt;svg&gt; using AppendChild and save.](append-a-newly-built-g-element-to-the-root-svg-using-appendchild-and-save/append-a-newly-built-g-element-to-the-root-svg-using-appendchild-and-save.cs) | `document.Save(…)` |
| [Append the newly created &lt;circle&gt; element to the root &lt;svg&gt; element and then build the document; attach the constructed elements and save a local SVG document.](append-the-newly-created-circle-element-to-the-root-svg-element-and-then-b-54874/append-the-newly-created-circle-element-to-the-root-svg-element-and-then-b-54874.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Apply a lambda to assign multiple style properties to a &lt;polyline&gt; element, then append and save.](apply-a-lambda-to-assign-multiple-style-properties-to-a-polyline-element-t-54884/apply-a-lambda-to-assign-multiple-style-properties-to-a-polyline-element-t-54884.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Apply a lambda to set custom attributes on a &lt;circle&gt; before appending to root and saving; attach the constructed elements and save a local SVG document.](apply-a-lambda-to-set-custom-attributes-on-a-circle-before-appending-to-ro-54897/apply-a-lambda-to-set-custom-attributes-on-a-circle-before-appending-to-ro-54897.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build a filter definition containing Gaussian blur, append the returned filter to defs, reference it from a circle, and save SVG.](build-a-filter-definition-containing-gaussian-blur-append-the-returned-fil-54860/build-a-filter-definition-containing-gaussian-blur-append-the-returned-fil-54860.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build a group with SVGGElementBuilder.Build(document), append the returned group to an existing SVG root, and save SVG.](build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853/build-a-group-with-svggelementbuilder-build-document-append-the-returned-g-54853.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Build a mask definition inside defs, reference it from a group of visible shapes, and save SVG.](build-a-mask-definition-inside-defs-reference-it-from-a-group-of-visible-s-54869/build-a-mask-definition-inside-defs-reference-it-from-a-group-of-visible-s-54869.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build a polyline with points using its element builder, append the returned element to an SVG root, and save the SVG document.](build-a-polyline-with-points-using-its-element-builder-append-the-returned-54885/build-a-polyline-with-points-using-its-element-builder-append-the-returned-54885.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Build a root &lt;svg&gt; element, add a defs section with a filter, and save; use element-builder Build(document), attach returned children to the SVG root, and save the document.](build-a-root-svg-element-add-a-defs-section-with-a-filter-and-save-use-ele-54846/build-a-root-svg-element-add-a-defs-section-with-a-filter-and-save-use-ele-54846.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build and Save the SVG document after configuring attributes for all added elements using lambdas; use element-builder Build(document), attach returned children to the SVG root, and save the document.](build-and-save-the-svg-document-after-configuring-attributes-for-all-added-54900/build-and-save-the-svg-document-after-configuring-attributes-for-all-added-54900.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Build the document after modifying multiple existing elements with their respective builders and save; use element-builder Build(document), attach returned children to the SVG root, and save the document.](build-the-document-after-modifying-multiple-existing-elements-with-their-r-54891/build-the-document-after-modifying-multiple-existing-elements-with-their-r-54891.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Build the SVG document after chaining multiple element builders and save the final output; use element-builder Build(document), attach returned children to the SVG root, and save the document.](build-the-svg-document-after-chaining-multiple-element-builders-and-save-t-54882/build-the-svg-document-after-chaining-multiple-element-builders-and-save-t-54882.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Chain builder calls to create nested groups of elements, then Build and Save the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](chain-builder-calls-to-create-nested-groups-of-elements-then-build-and-sav-54895/chain-builder-calls-to-create-nested-groups-of-elements-then-build-and-sav-54895.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Chain multiple builder calls to create a &lt;circle&gt;, &lt;polyline&gt;, and text element within a single fluent statement; attach the constructed elements and save a local SVG document.](chain-multiple-builder-calls-to-create-a-circle-polyline-and-text-element-54881/chain-multiple-builder-calls-to-create-a-circle-polyline-and-text-element-54881.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Configure a &lt;polyline&gt; builder's attributes with a lambda expression, append to root, and save the SVG.](configure-a-polyline-builder-s-attributes-with-a-lambda-expression-append-54876/configure-a-polyline-builder-s-attributes-with-a-lambda-expression-append-54876.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a &lt;circle&gt; element, set custom attributes via lambda, and append it to the root; attach the constructed elements and save a local SVG document.](create-a-circle-element-set-custom-attributes-via-lambda-and-append-it-to-54892/create-a-circle-element-set-custom-attributes-via-lambda-and-append-it-to-54892.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a &lt;circle&gt; element, set custom attributes via lambda, append to root, and save.](create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save/create-a-circle-element-set-custom-attributes-via-lambda-append-to-root-and-save.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a &lt;circle&gt; element with a builder, configure its attributes, and append it to the root &lt;svg&gt;; attach the constructed elements and save a local SVG document.](create-a-circle-element-with-a-builder-configure-its-attributes-and-append-54872/create-a-circle-element-with-a-builder-configure-its-attributes-and-append-54872.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Create a circle element with a single fluent call and save the SVG document.](create-a-circle-element-with-a-single-fluent-call-and-save-the-svg-document/create-a-circle-element-with-a-single-fluent-call-and-save-the-svg-document.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a circle mask inside the root defs section using the SVG Builder API, reference it from a visible shape, and save SVG.](create-a-circle-mask-inside-the-root-defs-section-using-the-svg-builder-ap-54851/create-a-circle-mask-inside-the-root-defs-section-using-the-svg-builder-ap-54851.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a &lt;circle&gt; via builder, configure attributes and styles with a lambda, then build and save.](create-a-circle-via-builder-configure-attributes-and-styles-with-a-lambda-54890/create-a-circle-via-builder-configure-attributes-and-styles-with-a-lambda-54890.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a clipPath containing a circle via AddDefs and use it to clip a group; attach the constructed elements and save a local SVG document.](create-a-clippath-containing-a-circle-via-adddefs-and-use-it-to-clip-a-gro-54845/create-a-clippath-containing-a-circle-via-adddefs-and-use-it-to-clip-a-gro-54845.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a complex SVG graphic by chaining builders for shapes, lines, and text, then save it.](create-a-complex-svg-graphic-by-chaining-builders-for-shapes-lines-and-tex-54886/create-a-complex-svg-graphic-by-chaining-builders-for-shapes-lines-and-tex-54886.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a group element using AddG, apply a rotation transformation, and append it to the root; attach the constructed elements and save a local SVG document.](create-a-group-element-using-addg-apply-a-rotation-transformation-and-appe-54836/create-a-group-element-using-addg-apply-a-rotation-transformation-and-appe-54836.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a group using AddG, apply scaling, then add a filter reference to a child circle; attach the constructed elements and save a local SVG document.](create-a-group-using-addg-apply-scaling-then-add-a-filter-reference-to-a-c-54866/create-a-group-using-addg-apply-scaling-then-add-a-filter-reference-to-a-c-54866.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a group with AddG, apply a skewX transform through the builder's transform configuration, add a circle, and save SVG.](create-a-group-with-addg-apply-a-skewx-transform-through-the-builder-s-tra-54858/create-a-group-with-addg-apply-a-skewx-transform-through-the-builder-s-tra-54858.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a group with AddG, apply scaling transformation, then insert a circle inside; attach the constructed elements and save a local SVG document.](create-a-group-with-addg-apply-scaling-transformation-then-insert-a-circle-54849/create-a-group-with-addg-apply-scaling-transformation-then-insert-a-circle-54849.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a group with AddG, apply translation, then modify an existing circle's radius via its builder; attach the constructed elements and save a local SVG document.](create-a-group-with-addg-apply-translation-then-modify-an-existing-circle-54862/create-a-group-with-addg-apply-translation-then-modify-an-existing-circle-54862.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a nested group using two AddG calls, each applying different transformations, then save.](create-a-nested-group-using-two-addg-calls-each-applying-different-transfo-54843/create-a-nested-group-using-two-addg-calls-each-applying-different-transfo-54843.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a &lt;polyline&gt; element, set custom attributes via lambda, and append it to the root; attach the constructed elements and save a local SVG document.](create-a-polyline-element-set-custom-attributes-via-lambda-and-append-it-t-54899/create-a-polyline-element-set-custom-attributes-via-lambda-and-append-it-t-54899.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a &lt;polyline&gt; element with a builder, define its attributes, and append it to the root &lt;svg&gt;; attach the constructed elements and save a local SVG document.](create-a-polyline-element-with-a-builder-define-its-attributes-and-append-54875/create-a-polyline-element-with-a-builder-define-its-attributes-and-append-54875.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a root &lt;svg&gt; element using SVGSVGElementBuilder and save the SVG file; use element-builder Build(document), attach returned children to the SVG root, and save the document.](create-a-root-svg-element-using-svgsvgelementbuilder-and-save-the-svg-file-54832/create-a-root-svg-element-using-svgsvgelementbuilder-and-save-the-svg-file-54832.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create an SVGDocument, call SVGSVGElementBuilder.Build(document) to construct a root containing a circle, attach the returned element when needed, and save SVG.](create-an-svgdocument-call-svgsvgelementbuilder-build-document-to-construc-54839/create-an-svgdocument-call-svgsvgelementbuilder-build-document-to-construc-54839.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a blur filter with id f11 in defs, apply it to a visible circle rather than a clipPath definition, and save SVG.](define-a-blur-filter-with-id-f11-in-defs-apply-it-to-a-visible-circle-rath-54870/define-a-blur-filter-with-id-f11-in-defs-apply-it-to-a-visible-circle-rath-54870.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a clipPath with ID "clip1" using AddDefs and apply it to a group element; attach the constructed elements and save a local SVG document.](define-a-clippath-with-id-clip1-using-adddefs-and-apply-it-to-a-group-elem-54854/define-a-clippath-with-id-clip1-using-adddefs-and-apply-it-to-a-group-elem-54854.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a clipPath with ID "starClip" using AddDefs and apply it to a circle; attach the constructed elements and save a local SVG document.](define-a-clippath-with-id-starclip-using-adddefs-and-apply-it-to-a-circle-54835/define-a-clippath-with-id-starclip-using-adddefs-and-apply-it-to-a-circle-54835.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a filter with ID "blurFilter" using AddDefs and add it to the document; attach the constructed elements and save a local SVG document.](define-a-filter-with-id-blurfilter-using-adddefs-and-add-it-to-the-documen-54833/define-a-filter-with-id-blurfilter-using-adddefs-and-add-it-to-the-documen-54833.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a filter with ID "glow" using AddDefs and apply it to a group element; attach the constructed elements and save a local SVG document.](define-a-filter-with-id-glow-using-adddefs-and-apply-it-to-a-group-element-54857/define-a-filter-with-id-glow-using-adddefs-and-apply-it-to-a-group-element-54857.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a filter with ID "shadow" using AddDefs and apply it to a circle; attach the constructed elements and save a local SVG document.](define-a-filter-with-id-shadow-using-adddefs-and-apply-it-to-a-circle-atta-54848/define-a-filter-with-id-shadow-using-adddefs-and-apply-it-to-a-circle-atta-54848.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a mask with ID "circleMask" using AddDefs and reference it from a circle; attach the constructed elements and save a local SVG document.](define-a-mask-with-id-circlemask-using-adddefs-and-reference-it-from-a-cir-54834/define-a-mask-with-id-circlemask-using-adddefs-and-reference-it-from-a-cir-54834.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a mask with ID "maskD" using AddDefs and apply it to a group element; attach the constructed elements and save a local SVG document.](define-a-mask-with-id-maskd-using-adddefs-and-apply-it-to-a-group-element-54867/define-a-mask-with-id-maskd-using-adddefs-and-apply-it-to-a-group-element-54867.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define multiple clipPaths with unique IDs using AddDefs and apply each to separate circles; attach the constructed elements and save a local SVG document.](define-multiple-clippaths-with-unique-ids-using-adddefs-and-apply-each-to-54863/define-multiple-clippaths-with-unique-ids-using-adddefs-and-apply-each-to-54863.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define multiple filters with distinct IDs using AddDefs and reference each from separate groups; attach the constructed elements and save a local SVG document.](define-multiple-filters-with-distinct-ids-using-adddefs-and-reference-each-54842/define-multiple-filters-with-distinct-ids-using-adddefs-and-reference-each-54842.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Instantiate a new SVG document using the builder API and save it to a file.](instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file/instantiate-a-new-svg-document-using-the-builder-api-and-save-it-to-a-file.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Instantiate SVGGElementBuilder, add a circle with specific ID, and save the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svggelementbuilder-add-a-circle-with-specific-id-and-save-the-54850/instantiate-svggelementbuilder-add-a-circle-with-specific-id-and-save-the-54850.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Instantiate SVGGElementBuilder, add four circles with IDs "c15" to "c18", and export SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svggelementbuilder-add-four-circles-with-ids-c15-to-c18-and-ex-54868/instantiate-svggelementbuilder-add-four-circles-with-ids-c15-to-c18-and-ex-54868.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Instantiate SVGGElementBuilder, add three circles with distinct IDs, and export the SVG file; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svggelementbuilder-add-three-circles-with-distinct-ids-and-exp-54859/instantiate-svggelementbuilder-add-three-circles-with-distinct-ids-and-exp-54859.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Instantiate SVGGElementBuilder to build a &lt;g&gt; element, add a circle child, and save; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svggelementbuilder-to-build-a-g-element-add-a-circle-child-and-54837/instantiate-svggelementbuilder-to-build-a-g-element-add-a-circle-child-and-54837.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Instantiate SVGSVGElementBuilder, add a defs block containing a mask, and save the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svgsvgelementbuilder-add-a-defs-block-containing-a-mask-and-sa-54855/instantiate-svgsvgelementbuilder-add-a-defs-block-containing-a-mask-and-sa-54855.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Instantiate SVGSVGElementBuilder, add a defs block with two filters, and save the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](instantiate-svgsvgelementbuilder-add-a-defs-block-with-two-filters-and-sav-54865/instantiate-svgsvgelementbuilder-add-a-defs-block-with-two-filters-and-sav-54865.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Modify an existing circle element's radius via its builder and save the updated SVG.](modify-an-existing-circle-element-s-radius-via-its-builder-and-save-the-up-54840/modify-an-existing-circle-element-s-radius-via-its-builder-and-save-the-up-54840.cs) | `document.Save(…)` |
| [Modify an existing &lt;polyline&gt; element's attributes using its builder and rebuild the SVG document; attach the constructed elements and save a local SVG document.](modify-an-existing-polyline-element-s-attributes-using-its-builder-and-reb-54894/modify-an-existing-polyline-element-s-attributes-using-its-builder-and-reb-54894.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Modify an existing SVGCircleElement using its builder, adjust its attributes, and rebuild the document; attach the constructed elements and save a local SVG document.](modify-an-existing-svgcircleelement-using-its-builder-adjust-its-attribute-54879/modify-an-existing-svgcircleelement-using-its-builder-adjust-its-attribute-54879.cs) | `document.Save(…)` |
| [Modify the position of an existing text element using its builder and rebuild the SVG; attach the constructed elements and save a local SVG document.](modify-the-position-of-an-existing-text-element-using-its-builder-and-rebu-54887/modify-the-position-of-an-existing-text-element-using-its-builder-and-rebu-54887.cs) | `document.Save(…)` |
| [Update attributes of an existing SVGCircleElement through its builder and save the changes.](update-attributes-of-an-existing-svgcircleelement-through-its-builder-and-54880/update-attributes-of-an-existing-svgcircleelement-through-its-builder-and-54880.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Update the text content of an existing text element using its builder and then Save the file.](update-the-text-content-of-an-existing-text-element-using-its-builder-and-54898/update-the-text-content-of-an-existing-text-element-using-its-builder-and-54898.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Use AddDefs to create a filter with ID "blur" and apply it to a group element; attach the constructed elements and save a local SVG document.](use-adddefs-to-create-a-filter-with-id-blur-and-apply-it-to-a-group-elemen-54864/use-adddefs-to-create-a-filter-with-id-blur-and-apply-it-to-a-group-elemen-54864.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use AddDefs to define a mask with ID "maskA" containing a circle and reference it; attach the constructed elements and save a local SVG document.](use-adddefs-to-define-a-mask-with-id-maska-containing-a-circle-and-referen-54861/use-adddefs-to-define-a-mask-with-id-maska-containing-a-circle-and-referen-54861.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use AddG to create a group, apply translation, then add a mask reference to a circle; attach the constructed elements and save a local SVG document.](use-addg-to-create-a-group-apply-translation-then-add-a-mask-reference-to-54852/use-addg-to-create-a-group-apply-translation-then-add-a-mask-reference-to-54852.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use AddText method to add a text element with content and position to the SVG; attach the constructed elements and save a local SVG document.](use-addtext-method-to-add-a-text-element-with-content-and-position-to-the-54877/use-addtext-method-to-add-a-text-element-with-content-and-position-to-the-54877.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use AddText to place a label at specific coordinates, then configure its style with a lambda; attach the constructed elements and save a local SVG document.](use-addtext-to-place-a-label-at-specific-coordinates-then-configure-its-st-54893/use-addtext-to-place-a-label-at-specific-coordinates-then-configure-its-st-54893.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use SVGElementBuilder base class to set common attributes for a new &lt;circle&gt;, append it, and save; use element-builder Build(document), attach returned children to the SVG root, and save the document.](use-svgelementbuilder-base-class-to-set-common-attributes-for-a-new-circle-54883/use-svgelementbuilder-base-class-to-set-common-attributes-for-a-new-circle-54883.cs) | `new SVGDocument()`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Use SVGGElementBuilder to construct a group, add two circles, and export the SVG; use element-builder Build(document), attach returned children to the SVG root, and save the document.](use-svggelementbuilder-to-construct-a-group-add-two-circles-and-export-the-54847/use-svggelementbuilder-to-construct-a-group-add-two-circles-and-export-the-54847.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use SVGSVGElementBuilder to set a custom attribute via lambda before adding child elements; use element-builder Build(document), attach returned children to the SVG root, and save the document.](use-svgsvgelementbuilder-to-set-a-custom-attribute-via-lambda-before-addin-54888/use-svgsvgelementbuilder-to-set-a-custom-attribute-via-lambda-before-addin-54888.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the builder API to create multiple circles and polylines, then save the SVG to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](use-the-builder-api-to-create-multiple-circles-and-polylines-then-save-the-54701/use-the-builder-api-to-create-multiple-circles-and-polylines-then-save-the-54701.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the builder API to generate a group of circles and save the SVG to a memory stream; write the resulting stream bytes to a local SVG file.](use-the-builder-api-to-generate-a-group-of-circles-and-save-the-svg-to-a-m-54711/use-the-builder-api-to-generate-a-group-of-circles-and-save-the-svg-to-a-m-54711.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the fluent Builder API to instantiate a new SVG document, add elements, and Save it; use element-builder Build(document), attach returned children to the SVG root, and save the document.](use-the-fluent-builder-api-to-instantiate-a-new-svg-document-add-elements-54896/use-the-fluent-builder-api-to-instantiate-a-new-svg-document-add-elements-54896.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the simplified fluent call to create a circle element with ID "c1" and save.](use-the-simplified-fluent-call-to-create-a-circle-element-with-id-c1-and-save/use-the-simplified-fluent-call-to-create-a-circle-element-with-id-c1-and-save.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Use the SVG Builder API to build a group containing multiple shapes and save as builder_group.svg.](use-the-svg-builder-api-to-build-a-group-containing-multiple-shapes-and-sa-54679/use-the-svg-builder-api-to-build-a-group-containing-multiple-shapes-and-sa-54679.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the SVG Builder API to construct a rectangle with a solid fill and save as builder_rect.svg.](use-the-svg-builder-api-to-construct-a-rectangle-with-a-solid-fill-and-sav-54676/use-the-svg-builder-api-to-construct-a-rectangle-with-a-solid-fill-and-sav-54676.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the SVG Builder API to define symbols in a defs section and reference them, then save.](use-the-svg-builder-api-to-define-symbols-in-a-defs-section-and-reference-54685/use-the-svg-builder-api-to-define-symbols-in-a-defs-section-and-reference-54685.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the SVG Builder API to embed a raster image into an SVG document and save.](use-the-svg-builder-api-to-embed-a-raster-image-into-an-svg-document-and-save/use-the-svg-builder-api-to-embed-a-raster-image-into-an-svg-document-and-save.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Generating charts, badges and icons as SVG from application data
- Producing diagrams and report graphics on a server without a drawing tool
- Building reusable SVG templates (symbols, gradients, filters) in code

---

Updated 2026-12-07 · 75 examples · [↑ Root agents.md](../agents.md)
