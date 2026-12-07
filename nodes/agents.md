---
category: nodes
display_name: Nodes
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 84
generated: 2026-12-07
parent: ../agents.md
---

# Nodes

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Nodes**: navigating and editing the SVG DOM: elements, attributes, CSS selectors and XPath.

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Nodes** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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
| `Aspose.Svg` | 84 | SVGDocument and the SVG element types |
| `System` | 84 | Console, Math, exceptions |
| `Aspose.Svg.Dom` | 75 | DOM nodes, elements and attributes |
| `System.IO` | 40 | files, streams and paths |
| `Aspose.Svg.Collections` | 18 | DOM collections |
| `Aspose.Svg.Dom.Traversal` | 14 | node iterators and tree walkers |
| `Aspose.Svg.Dom.Traversal.Filters` | 14 | node filters |
| `System.Collections.Generic` | 11 | List, Dictionary |
| `Aspose.Svg.Dom.XPath` | 11 | XPath queries |
| `System.Text.Json` | 6 | JSON |
| `System.Linq` | 3 | LINQ queries |
| `System.Text` | 3 | StringBuilder, encodings |
| `Aspose.Svg.Builder` | 2 | fluent SVG Builder API |

## Common Mistakes

Verified corrections learned while generating this category:

### When modifying inline styles, cast the selected node to SVGElement (or a derived type) because the base Element class does not expose a Style property.

❌ Wrong:
```csharp
titleElement.Style.FontSize = "20px";
```

✅ Right:
```csharp
if (titleElement is SVGElement svgElement) { svgElement.Style.FontSize = "20px"; }
```

### When deleting a node from an SVG DOM, call the Remove method on an Element (or a concrete node type), not on an INode interface instance.

❌ Wrong:
```csharp
node.Remove();
```

✅ Right:
```csharp
if (node is Element element) { element.Remove(); }
```

### When calling Document.Evaluate always supply the full set of required arguments, including the XPathResultType and the optional result object, matching the method signature.

❌ Wrong:
```csharp
IXPathResult result = document.Evaluate(xpath, document, resolver);
```

✅ Right:
```csharp
IXPathResult result = document.Evaluate(xpath, document, resolver, XPathResultType.Any, null);
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load an SVG, select ellipses with QuerySelectorAll, increase their rx attributes by 10%, and save.](load-an-svg-select-ellipses-with-queryselectorall-increase-their-rx-attrib-54826/load-an-svg-select-ellipses-with-queryselectorall-increase-their-rx-attrib-54826.cs) |
| `new SVGDocument()` | [Load an SVG document, inspect markup to list embedded image URIs, and write them to a text file.](load-an-svg-document-inspect-markup-to-list-embedded-image-uris-and-write-54746/load-an-svg-document-inspect-markup-to-list-embedded-image-uris-and-write-54746.cs) |
| `document.Save(…)` | [Load a local SVG, set the root viewBox to 0 0 400 300, and save the updated SVG.](load-a-local-svg-set-the-root-viewbox-to-0-0-400-300-and-save-the-updated-svg/load-a-local-svg-set-the-root-viewbox-to-0-0-400-300-and-save-the-updated-svg.cs) |
| `new SVGSVGElementBuilder()` | [Load an SVG, extract the OuterHTML of all &lt;path&gt; elements, write them to a separate SVG file; wrap extracted content in a namespaced SVG root and copy required definitions so the output is a complete SVG document.](load-an-svg-extract-the-outerhtml-of-all-path-elements-write-them-to-a-sep-54804/load-an-svg-extract-the-outerhtml-of-all-path-elements-write-them-to-a-sep-54804.cs) |
| `document.QuerySelectorAll(…)` | [Load an SVG, select ellipses with QuerySelectorAll, increase their rx attributes by 10%, and save.](load-an-svg-select-ellipses-with-queryselectorall-increase-their-rx-attrib-54826/load-an-svg-select-ellipses-with-queryselectorall-increase-their-rx-attrib-54826.cs) |
| `document.Evaluate(…) (XPath)` | [Load an SVG, use namespace-resolved XPath to select text elements, set text-anchor to middle, and save.](load-an-svg-use-namespace-resolved-xpath-to-select-text-elements-set-text-54830/load-an-svg-use-namespace-resolved-xpath-to-select-text-elements-set-text-54830.cs) |
| `document.CreateElementNS(…)` | [Load a local SVG, set the title text to "Updated diagram", and save the updated SVG.](load-a-local-svg-set-the-title-text-to-updated-diagram-and-save-the-updated-svg/load-a-local-svg-set-the-title-text-to-updated-diagram-and-save-the-updated-svg.cs) |
| `element.SetAttribute(…)` | [Load a local SVG, set the root viewBox to 0 0 400 300, and save the updated SVG.](load-a-local-svg-set-the-root-viewbox-to-0-0-400-300-and-save-the-updated-svg/load-a-local-svg-set-the-root-viewbox-to-0-0-400-300-and-save-the-updated-svg.cs) |
| `element.Style.SetProperty(…)` | [Load an SVG, select paths with QuerySelectorAll, set stroke-width to 3, and save.](load-an-svg-select-paths-with-queryselectorall-set-stroke-width-to-3-and-save/load-an-svg-select-paths-with-queryselectorall-set-stroke-width-to-3-and-save.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Load a local SVG file, extract all element IDs and write them to ids.json.](load-a-local-svg-file-extract-all-element-ids-and-write-them-to-ids-json/load-a-local-svg-file-extract-all-element-ids-and-write-them-to-ids-json.cs) | `document.QuerySelectorAll(…)` |
| [Load a local SVG file, extract metadata element content and write to metadata.xml.](load-a-local-svg-file-extract-metadata-element-content-and-write-to-metadata-xml/load-a-local-svg-file-extract-metadata-element-content-and-write-to-metadata-xml.cs) | `document.Save(…)` |
| [Load a local SVG file, locate a node using XPath, set its stroke-width attribute, and save.](load-a-local-svg-file-locate-a-node-using-xpath-set-its-stroke-width-attri-54642/load-a-local-svg-file-locate-a-node-using-xpath-set-its-stroke-width-attri-54642.cs) | `document.Save(…)`, `document.Evaluate(…) (XPath)`, `element.SetAttribute(…)` |
| [Load a local SVG file, navigate to a group node, insert a new child element, and save.](load-a-local-svg-file-navigate-to-a-group-node-insert-a-new-child-element-54646/load-a-local-svg-file-navigate-to-a-group-node-insert-a-new-child-element-54646.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG file, select all elements with class "icon", combine them into a new SVG, and save as icons.svg.](load-a-local-svg-file-select-all-elements-with-class-icon-combine-them-int-54667/load-a-local-svg-file-select-all-elements-with-class-icon-combine-them-int-54667.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load a local SVG file, select an element with QuerySelector, change its fill attribute, and save.](load-a-local-svg-file-select-an-element-with-queryselector-change-its-fill-54640/load-a-local-svg-file-select-an-element-with-queryselector-change-its-fill-54640.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load a local SVG file, select multiple elements with QuerySelectorAll, update their opacity, and save.](load-a-local-svg-file-select-multiple-elements-with-queryselectorall-updat-54641/load-a-local-svg-file-select-multiple-elements-with-queryselectorall-updat-54641.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load a local SVG file, use XPath to remove all comment nodes, and save.](load-a-local-svg-file-use-xpath-to-remove-all-comment-nodes-and-save/load-a-local-svg-file-use-xpath-to-remove-all-comment-nodes-and-save.cs) | `document.Save(…)`, `document.Evaluate(…) (XPath)` |
| [Load a local SVG, find path1 by ID and set its d to M 10 10 L 90 90, and save the updated SVG.](load-a-local-svg-find-path1-by-id-and-set-its-d-to-m-10-10-l-90-90-and-sav-54778/load-a-local-svg-find-path1-by-id-and-set-its-d-to-m-10-10-l-90-90-and-sav-54778.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, iterate rectangles with a custom NodeFilter and double their width and height, and save the updated SVG.](load-a-local-svg-iterate-rectangles-with-a-custom-nodefilter-and-double-th-54812/load-a-local-svg-iterate-rectangles-with-a-custom-nodefilter-and-double-th-54812.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Load a local SVG, replace a group's InnerHTML with a namespaced circle of cx 50, cy 50, r 20 and blue fill, and save the updated SVG.](load-a-local-svg-replace-a-group-s-innerhtml-with-a-namespaced-circle-of-c-54825/load-a-local-svg-replace-a-group-s-innerhtml-with-a-namespaced-circle-of-c-54825.cs) | `document.Save(…)` |
| [Load a local SVG, replace a group's InnerHTML with a namespaced rectangle of width 80, height 40 and red fill, and save the updated SVG.](load-a-local-svg-replace-a-group-s-innerhtml-with-a-namespaced-rectangle-o-54823/load-a-local-svg-replace-a-group-s-innerhtml-with-a-namespaced-rectangle-o-54823.cs) | `document.Save(…)` |
| [Load a local SVG, replace defs InnerHTML with a linearGradient retaining id grad1 and red/blue stops at 0 and 1; retain other referenced definitions, and save the updated SVG.](load-a-local-svg-replace-defs-innerhtml-with-a-lineargradient-retaining-id-54824/load-a-local-svg-replace-defs-innerhtml-with-a-lineargradient-retaining-id-54824.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Load a local SVG, replace path1 with a new path retaining its ID and using d M 10 10 L 90 90, and save the updated SVG.](load-a-local-svg-replace-path1-with-a-new-path-retaining-its-id-and-using-54781/load-a-local-svg-replace-path1-with-a-new-path-retaining-its-id-and-using-54781.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, replace the first desc text with "Updated illustration" using INodeIterator, and save the updated SVG.](load-a-local-svg-replace-the-first-desc-text-with-updated-illustration-usi-54777/load-a-local-svg-replace-the-first-desc-text-with-updated-illustration-usi-54777.cs) | `document.Save(…)` |
| [Load a local SVG, select .old elements and replace only the old class token with new, and save the updated SVG.](load-a-local-svg-select-old-elements-and-replace-only-the-old-class-token-54791/load-a-local-svg-select-old-elements-and-replace-only-the-old-class-token-54791.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, select path.curve elements and set their d to M 10 50 Q 50 10 90 50, and save the updated SVG.](load-a-local-svg-select-path-curve-elements-and-set-their-d-to-m-10-50-q-5-54780/load-a-local-svg-select-path-curve-elements-and-set-their-d-to-m-10-50-q-5-54780.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, select #wave and set its d to M 10 50 Q 50 10 90 50, and save the updated SVG.](load-a-local-svg-select-wave-and-set-its-d-to-m-10-50-q-50-10-90-50-and-sa-54779/load-a-local-svg-select-wave-and-set-its-d-to-m-10-50-q-50-10-90-50-and-sa-54779.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, set root width to 400 and height to 300, and save the updated SVG.](load-a-local-svg-set-root-width-to-400-and-height-to-300-and-save-the-upda-54774/load-a-local-svg-set-root-width-to-400-and-height-to-300-and-save-the-upda-54774.cs) | `document.Save(…)` |
| [Load a local SVG, set the root viewBox to 0 0 400 300, and save the updated SVG.](load-a-local-svg-set-the-root-viewbox-to-0-0-400-300-and-save-the-updated-svg/load-a-local-svg-set-the-root-viewbox-to-0-0-400-300-and-save-the-updated-svg.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, set the title text to "Updated diagram", and save the updated SVG.](load-a-local-svg-set-the-title-text-to-updated-diagram-and-save-the-updated-svg/load-a-local-svg-set-the-title-text-to-updated-diagram-and-save-the-updated-svg.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG document, extract all font-family attributes, and write them to a JSON file.](load-an-svg-document-extract-all-font-family-attributes-and-write-them-to-54751/load-an-svg-document-extract-all-font-family-attributes-and-write-them-to-54751.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG document, inspect markup to count path elements, and write the count into a JSON file.](load-an-svg-document-inspect-markup-to-count-path-elements-and-write-the-c-54748/load-an-svg-document-inspect-markup-to-count-path-elements-and-write-the-c-54748.cs) |  |
| [Load an SVG document, inspect markup to extract metadata attributes, and export them to a CSV file.](load-an-svg-document-inspect-markup-to-extract-metadata-attributes-and-exp-54749/load-an-svg-document-inspect-markup-to-extract-metadata-attributes-and-exp-54749.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG document, inspect markup to list embedded image URIs, and write them to a text file.](load-an-svg-document-inspect-markup-to-list-embedded-image-uris-and-write-54746/load-an-svg-document-inspect-markup-to-list-embedded-image-uris-and-write-54746.cs) | `new SVGDocument()`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG document, select elements using the CSS selector ".highlight", set stroke-width to 2, then save.](load-an-svg-document-select-elements-using-the-css-selector-highlight-set-54764/load-an-svg-document-select-elements-using-the-css-selector-highlight-set-54764.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG, edit attributes of all &lt;rect&gt; elements using the CSS selector "rect", and save the document.](load-an-svg-edit-attributes-of-all-rect-elements-using-the-css-selector-re-54769/load-an-svg-edit-attributes-of-all-rect-elements-using-the-css-selector-re-54769.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG, edit the transform attribute of a &lt;g&gt; element selected via CSS selector "#group1", and save.](load-an-svg-edit-the-transform-attribute-of-a-g-element-selected-via-css-s-54773/load-an-svg-edit-the-transform-attribute-of-a-g-element-selected-via-css-s-54773.cs) | `new SVGDocument("input.svg")`, `new SVGDocument()`, `document.Save(…)` |
| [Load an SVG, evaluate XPath "//svg:svg/svg:defs/svg:style", delete that node, and save the result; resolve the SVG namespace explicitly for XPath selection.](load-an-svg-evaluate-xpath-svg-svg-svg-defs-svg-style-delete-that-node-and-54818/load-an-svg-evaluate-xpath-svg-svg-svg-defs-svg-style-delete-that-node-and-54818.cs) | `document.Save(…)`, `document.Evaluate(…) (XPath)` |
| [Load an SVG, extract a list of element tag names using NodeFilter, and write them to a JSON file.](load-an-svg-extract-a-list-of-element-tag-names-using-nodefilter-and-write-54809/load-an-svg-extract-a-list-of-element-tag-names-using-nodefilter-and-write-54809.cs) | `new SVGDocument("input.svg")` |
| [Load an SVG, extract IDs of all &lt;path&gt; elements using XPath, write them to a CSV file; resolve the SVG namespace explicitly for XPath selection.](load-an-svg-extract-ids-of-all-path-elements-using-xpath-write-them-to-a-c-54806/load-an-svg-extract-ids-of-all-path-elements-using-xpath-write-them-to-a-c-54806.cs) | `document.Evaluate(…) (XPath)` |
| [Load an SVG, extract the IDs of all elements selected by XPath "//@id", and write them to a CSV file; resolve the SVG namespace explicitly for XPath selection.](load-an-svg-extract-the-ids-of-all-elements-selected-by-xpath-id-and-write-54805/load-an-svg-extract-the-ids-of-all-elements-selected-by-xpath-id-and-write-54805.cs) | `document.Evaluate(…) (XPath)` |
| [Load an SVG, extract the InnerHTML of each &lt;symbol&gt; element, concatenate them into a sprite sheet file; wrap extracted content in a namespaced SVG root and copy required definitions so the output is a complete SVG document.](load-an-svg-extract-the-innerhtml-of-each-symbol-element-concatenate-them-54802/load-an-svg-extract-the-innerhtml-of-each-symbol-element-concatenate-them-54802.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, extract the OuterHTML of all &lt;path&gt; elements, write them to a separate SVG file; wrap extracted content in a namespaced SVG root and copy required definitions so the output is a complete SVG document.](load-an-svg-extract-the-outerhtml-of-all-path-elements-write-them-to-a-sep-54804/load-an-svg-extract-the-outerhtml-of-all-path-elements-write-them-to-a-sep-54804.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Load an SVG, extract the OuterHTML of each &lt;symbol&gt; element, concatenate them, and write to a file; wrap extracted content in a namespaced SVG root and copy required definitions so the output is a complete SVG document.](load-an-svg-extract-the-outerhtml-of-each-symbol-element-concatenate-them-54803/load-an-svg-extract-the-outerhtml-of-each-symbol-element-concatenate-them-54803.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG file, evaluate the XPath "//rect[@id='target']", set fill to #00AAFF, and save the result; resolve the SVG namespace explicitly for XPath selection.](load-an-svg-file-evaluate-the-xpath-rect-id-target-set-fill-to-00aaff-and-54765/load-an-svg-file-evaluate-the-xpath-rect-id-target-set-fill-to-00aaff-and-54765.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.Evaluate(…) (XPath)` |
| [Load an SVG file, find all &lt;circle&gt; elements by tag name, set fill to #336699, and save.](load-an-svg-file-find-all-circle-elements-by-tag-name-set-fill-to-336699-a-54763/load-an-svg-file-find-all-circle-elements-by-tag-name-set-fill-to-336699-a-54763.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG file, inspect markup to extract style definitions, and save the CSS as a separate file.](load-an-svg-file-inspect-markup-to-extract-style-definitions-and-save-the-54747/load-an-svg-file-inspect-markup-to-extract-style-definitions-and-save-the-54747.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG file, inspect markup to list gradient definitions, and write the list to a JSON file.](load-an-svg-file-inspect-markup-to-list-gradient-definitions-and-write-the-54750/load-an-svg-file-inspect-markup-to-list-gradient-definitions-and-write-the-54750.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG, find all &lt;text&gt; elements by tag name, set fill to #336699, and save the modified document.](load-an-svg-find-all-text-elements-by-tag-name-set-fill-to-336699-and-save-54767/load-an-svg-find-all-text-elements-by-tag-name-set-fill-to-336699-and-save-54767.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.Style.SetProperty(…)` |
| [Load an SVG, find group1 by ID, set its opacity to 0.6, and save the SVG.](load-an-svg-find-group1-by-id-set-its-opacity-to-0-6-and-save-the-svg/load-an-svg-find-group1-by-id-set-its-opacity-to-0-6-and-save-the-svg.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, iterate all group elements by tag name, add class layer, and save the SVG.](load-an-svg-iterate-all-group-elements-by-tag-name-add-class-layer-and-sav-54788/load-an-svg-iterate-all-group-elements-by-tag-name-add-class-layer-and-sav-54788.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG, iterate circle elements with a custom NodeFilter, multiply each r attribute by 1.5, and save.](load-an-svg-iterate-circle-elements-with-a-custom-nodefilter-multiply-each-54813/load-an-svg-iterate-circle-elements-with-a-custom-nodefilter-multiply-each-54813.cs) | `document.Save(…)` |
| [Load an SVG, iterate line elements with a custom NodeFilter, extend x2 and y2 to double each line's length about x1 and y1, and save.](load-an-svg-iterate-line-elements-with-a-custom-nodefilter-extend-x2-and-y-54814/load-an-svg-iterate-line-elements-with-a-custom-nodefilter-extend-x2-and-y-54814.cs) | `document.Save(…)` |
| [Load an SVG, iterate over all &lt;text&gt; nodes using a custom NodeFilter, convert their content to uppercase, and save.](load-an-svg-iterate-over-all-text-nodes-using-a-custom-nodefilter-convert-54815/load-an-svg-iterate-over-all-text-nodes-using-a-custom-nodefilter-convert-54815.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, move the content of each text element into a tspan child while retaining the parent text element, and save.](load-an-svg-move-the-content-of-each-text-element-into-a-tspan-child-while-54831/load-an-svg-move-the-content-of-each-text-element-into-a-tspan-child-while-54831.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, read the InnerHTML of a &lt;defs&gt; element, and export it to a separate SVG fragment file; wrap extracted content in a namespaced SVG root and copy required definitions so the output is a complete SVG document.](load-an-svg-read-the-innerhtml-of-a-defs-element-and-export-it-to-a-separa-54799/load-an-svg-read-the-innerhtml-of-a-defs-element-and-export-it-to-a-separa-54799.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, read the InnerHTML of a &lt;foreignObject&gt; element, and export it to an HTML file.](load-an-svg-read-the-innerhtml-of-a-foreignobject-element-and-export-it-to-54801/load-an-svg-read-the-innerhtml-of-a-foreignobject-element-and-export-it-to-54801.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Load an SVG, read the InnerHTML of a &lt;symbol&gt; element, and export it to a separate SVG file; wrap extracted content in a namespaced SVG root and copy required definitions so the output is a complete SVG document.](load-an-svg-read-the-innerhtml-of-a-symbol-element-and-export-it-to-a-sepa-54798/load-an-svg-read-the-innerhtml-of-a-symbol-element-and-export-it-to-a-sepa-54798.cs) | `document.Save(…)` |
| [Load an SVG, read the InnerHTML of the &lt;defs&gt; section, and store it in a JSON configuration file.](load-an-svg-read-the-innerhtml-of-the-defs-section-and-store-it-in-a-json-54800/load-an-svg-read-the-innerhtml-of-the-defs-section-and-store-it-in-a-json-54800.cs) |  |
| [Load an SVG, read the InnerHTML of the first &lt;svg&gt; element, and store it in a SVG snippet file; wrap extracted content in a namespaced SVG root and copy required definitions so the output is a complete SVG document.](load-an-svg-read-the-innerhtml-of-the-first-svg-element-and-store-it-in-a-54797/load-an-svg-read-the-innerhtml-of-the-first-svg-element-and-store-it-in-a-54797.cs) | `document.Save(…)` |
| [Load an SVG, read the OuterHTML of a &lt;path&gt; element, and store it in a JSON file.](load-an-svg-read-the-outerhtml-of-a-path-element-and-store-it-in-a-json-file/load-an-svg-read-the-outerhtml-of-a-path-element-and-store-it-in-a-json-file.cs) |  |
| [Load an SVG, read the OuterHTML of the document root element, and write it to a text file.](load-an-svg-read-the-outerhtml-of-the-document-root-element-and-write-it-t-54794/load-an-svg-read-the-outerhtml-of-the-document-root-element-and-write-it-t-54794.cs) |  |
| [Load an SVG, read the OuterHTML of the first &lt;g&gt; element, and store it in an HTML file.](load-an-svg-read-the-outerhtml-of-the-first-g-element-and-store-it-in-an-h-54795/load-an-svg-read-the-outerhtml-of-the-first-g-element-and-store-it-in-an-h-54795.cs) |  |
| [Load an SVG, read the OuterHTML of the root &lt;svg&gt; element, embed it into an HTML template, and save.](load-an-svg-read-the-outerhtml-of-the-root-svg-element-embed-it-into-an-ht-54793/load-an-svg-read-the-outerhtml-of-the-root-svg-element-embed-it-into-an-ht-54793.cs) |  |
| [Load an SVG, remove all comment nodes using INodeIterator with a filter, and save the cleaned SVG.](load-an-svg-remove-all-comment-nodes-using-inodeiterator-with-a-filter-and-54819/load-an-svg-remove-all-comment-nodes-using-inodeiterator-with-a-filter-and-54819.cs) | `document.Save(…)` |
| [Load an SVG, remove all empty &lt;g&gt; groups using INodeIterator with a filter, and save.](load-an-svg-remove-all-empty-g-groups-using-inodeiterator-with-a-filter-and-save/load-an-svg-remove-all-empty-g-groups-using-inodeiterator-with-a-filter-and-save.cs) | `document.Save(…)` |
| [Load an SVG, replace a specific &lt;circle&gt; node with a &lt;rect&gt; node using node replacement, and save the file.](load-an-svg-replace-a-specific-circle-node-with-a-rect-node-using-node-rep-54782/load-an-svg-replace-a-specific-circle-node-with-a-rect-node-using-node-rep-54782.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, replace all &lt;circle&gt; elements with &lt;ellipse&gt; elements using CSS selector "circle", and save the output.](load-an-svg-replace-all-circle-elements-with-ellipse-elements-using-css-se-54783/load-an-svg-replace-all-circle-elements-with-ellipse-elements-using-css-se-54783.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, replace each &lt;circle&gt; with a &lt;rect&gt; of equivalent bounding box using NodeFilter, and save.](load-an-svg-replace-each-circle-with-a-rect-of-equivalent-bounding-box-usi-54784/load-an-svg-replace-each-circle-with-a-rect-of-equivalent-bounding-box-usi-54784.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, replace each &lt;rect&gt; with a &lt;circle&gt; of equivalent area using NodeFilter, and save.](load-an-svg-replace-each-rect-with-a-circle-of-equivalent-area-using-nodef-54785/load-an-svg-replace-each-rect-with-a-circle-of-equivalent-area-using-nodef-54785.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, select a text element with QuerySelector, set font-size to 18, and save the SVG.](load-an-svg-select-a-text-element-with-queryselector-set-font-size-to-18-a-54775/load-an-svg-select-a-text-element-with-queryselector-set-font-size-to-18-a-54775.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, select all elements with CSS selector *, remove their data-status attribute, and save.](load-an-svg-select-all-elements-with-css-selector-remove-their-data-status-54821/load-an-svg-select-all-elements-with-css-selector-remove-their-data-status-54821.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, select elements using QuerySelector(".title"), set font-size to 20, and save the result.](load-an-svg-select-elements-using-queryselector-title-set-font-size-to-20-54768/load-an-svg-select-elements-using-queryselector-title-set-font-size-to-20-54768.cs) | `document.Save(…)` |
| [Load an SVG, select elements with class old-style, remove their style attribute, and save.](load-an-svg-select-elements-with-class-old-style-remove-their-style-attrib-54822/load-an-svg-select-elements-with-class-old-style-remove-their-style-attrib-54822.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, select elements with class transparent, set fill-opacity to 0.4, and save the SVG.](load-an-svg-select-elements-with-class-transparent-set-fill-opacity-to-0-4-54792/load-an-svg-select-elements-with-class-transparent-set-fill-opacity-to-0-4-54792.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG, select ellipses with QuerySelectorAll, increase their rx attributes by 10%, and save.](load-an-svg-select-ellipses-with-queryselectorall-increase-their-rx-attrib-54826/load-an-svg-select-ellipses-with-queryselectorall-increase-their-rx-attrib-54826.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, select line elements with QuerySelectorAll, remove their stroke-dasharray attributes, and save the SVG.](load-an-svg-select-line-elements-with-queryselectorall-remove-their-stroke-54770/load-an-svg-select-line-elements-with-queryselectorall-remove-their-stroke-54770.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, select line elements with QuerySelectorAll, set stroke-width to 2, and save the SVG.](load-an-svg-select-line-elements-with-queryselectorall-set-stroke-width-to-54771/load-an-svg-select-line-elements-with-queryselectorall-set-stroke-width-to-54771.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG, select path.dashed with QuerySelectorAll, set stroke-dasharray to 5 3, and save.](load-an-svg-select-path-dashed-with-queryselectorall-set-stroke-dasharray-54829/load-an-svg-select-path-dashed-with-queryselectorall-set-stroke-dasharray-54829.cs) | `new SVGDocument("input.svg")`, `new SVGDocument()`, `document.Save(…)` |
| [Load an SVG, select paths with QuerySelectorAll, set stroke-width to 3, and save.](load-an-svg-select-paths-with-queryselectorall-set-stroke-width-to-3-and-save/load-an-svg-select-paths-with-queryselectorall-set-stroke-width-to-3-and-save.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, select polylines with QuerySelectorAll, set stroke-linejoin to round, and save.](load-an-svg-select-polylines-with-queryselectorall-set-stroke-linejoin-to-54827/load-an-svg-select-polylines-with-queryselectorall-set-stroke-linejoin-to-54827.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG, select rectangles with QuerySelectorAll, set fill to orange, and save the SVG.](load-an-svg-select-rectangles-with-queryselectorall-set-fill-to-orange-and-54789/load-an-svg-select-rectangles-with-queryselectorall-set-fill-to-orange-and-54789.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, select the element with id logo, clone it into a new SVG document while preserving required definitions and namespaces, and save logo.svg.](load-an-svg-select-the-element-with-id-logo-clone-it-into-a-new-svg-docume-54695/load-an-svg-select-the-element-with-id-logo-clone-it-into-a-new-svg-docume-54695.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Load an SVG, use a custom NodeFilter to iterate &lt;path&gt; nodes, collect IDs, and write them to a text file.](load-an-svg-use-a-custom-nodefilter-to-iterate-path-nodes-collect-ids-and-54807/load-an-svg-use-a-custom-nodefilter-to-iterate-path-nodes-collect-ids-and-54807.cs) | `new SVGDocument("input.svg")` |
| [Load an SVG, use a custom NodeFilter to locate highlighted elements, toggle opacity between 0.5 and 1, and save.](load-an-svg-use-a-custom-nodefilter-to-locate-highlighted-elements-toggle-54810/load-an-svg-use-a-custom-nodefilter-to-locate-highlighted-elements-toggle-54810.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, use a custom NodeFilter to select elements carrying data-status, toggle its value between active and inactive, and save.](load-an-svg-use-a-custom-nodefilter-to-select-elements-carrying-data-statu-54811/load-an-svg-use-a-custom-nodefilter-to-select-elements-carrying-data-statu-54811.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, use a namespace-resolved XPath to select rectangles with class highlight, increase each width by 10%, and save.](load-an-svg-use-a-namespace-resolved-xpath-to-select-rectangles-with-class-54816/load-an-svg-use-a-namespace-resolved-xpath-to-select-rectangles-with-class-54816.cs) | `document.Save(…)`, `document.Evaluate(…) (XPath)` |
| [Load an SVG, use a namespace-resolved XPath to select unfilled rectangles within groups, set stroke to #333333, and save.](load-an-svg-use-a-namespace-resolved-xpath-to-select-unfilled-rectangles-w-54817/load-an-svg-use-a-namespace-resolved-xpath-to-select-unfilled-rectangles-w-54817.cs) | `document.Save(…)`, `document.Evaluate(…) (XPath)`, `element.SetAttribute(…)` |
| [Load an SVG, use an SVG namespace resolver with XPath to locate item, add the class highlight, and save.](load-an-svg-use-an-svg-namespace-resolver-with-xpath-to-locate-item-add-th-54787/load-an-svg-use-an-svg-namespace-resolver-with-xpath-to-locate-item-add-th-54787.cs) | `document.Save(…)`, `document.Evaluate(…) (XPath)`, `element.SetAttribute(…)` |
| [Load an SVG, use an SVG namespace resolver with XPath to select elements whose stroke is black, change their stroke to blue, and save.](load-an-svg-use-an-svg-namespace-resolver-with-xpath-to-select-elements-wh-54776/load-an-svg-use-an-svg-namespace-resolver-with-xpath-to-select-elements-wh-54776.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.Evaluate(…) (XPath)` |
| [Load an SVG, use INodeIterator with a NodeFilter to traverse child nodes, count them, and write count to a file.](load-an-svg-use-inodeiterator-with-a-nodefilter-to-traverse-child-nodes-co-54808/load-an-svg-use-inodeiterator-with-a-nodefilter-to-traverse-child-nodes-co-54808.cs) |  |
| [Load an SVG, use namespace-resolved XPath to select text elements, set text-anchor to middle, and save.](load-an-svg-use-namespace-resolved-xpath-to-select-text-elements-set-text-54830/load-an-svg-use-namespace-resolved-xpath-to-select-text-elements-set-text-54830.cs) | `document.Save(…)`, `document.Evaluate(…) (XPath)`, `element.SetAttribute(…)` |
| [Load an SVG, use QuerySelectorAll("g &gt; line") to retrieve line elements, set fill to #336699, and save the document.](load-an-svg-use-queryselectorall-g-line-to-retrieve-line-elements-set-fill-54766/load-an-svg-use-queryselectorall-g-line-to-retrieve-line-elements-set-fill-54766.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Finding elements by id, class or selector and changing their attributes
- Adding, moving and removing elements in existing SVG files
- Extracting data (ids, texts, sizes) from SVG for reports

---

Updated 2026-12-07 · 84 examples · [↑ Root agents.md](../agents.md)
