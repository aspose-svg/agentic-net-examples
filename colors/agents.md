---
category: colors
display_name: Colors
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 126
generated: 2026-12-07
parent: ../agents.md
---

# Colors

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Colors**: reading, converting and changing colors of SVG elements.

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Colors** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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
| `System` | 125 | Console, Math, exceptions |
| `Aspose.Svg` | 97 | SVGDocument and the SVG element types |
| `Aspose.Svg.Dom` | 53 | DOM nodes, elements and attributes |
| `Aspose.Svg.Drawing` | 39 | Aspose.SVG drawing types |
| `System.IO` | 37 | files, streams and paths |
| `System.Collections.Generic` | 13 | List, Dictionary |
| `Aspose.Svg.Collections` | 11 | DOM collections |
| `Aspose.Svg.Saving` | 3 | save options (SVG, image, PDF, XPS) |
| `Aspose.Svg.Saving.ResourceHandlers` | 3 | resource handlers for saving |
| `System.Text.Json` | 3 | JSON |
| `Aspose.Svg.Builder` | 2 | fluent SVG Builder API |
| `System.Drawing` | 2 | Color for the builder API |
| `System.IO.Compression` | 2 | zip archives |
| `System.Text.RegularExpressions` | 2 | supporting types |
| `Aspose.Svg.Dom.XPath` | 1 | XPath queries |

## Common Mistakes

Verified corrections learned while generating this category:

### Access the CSS style of an SVG node through the SVGElement type, not the generic Element type; cast or filter to SVGElement before using the Style property.

❌ Wrong:
```csharp
element.Style.SetProperty("stroke", "rgba(0,128,255,0.5)", string.Empty);
```

✅ Right:
```csharp
if (element is SVGElement svgElement) { svgElement.Style.SetProperty("stroke", "rgba(0,128,255,0.5)", string.Empty); }
```

### Do not assign the result of GetElementsByTagName to a NodeList; it returns an HTMLCollection. Use a method that returns NodeList such as QuerySelectorAll.

❌ Wrong:
```csharp
NodeList rectNodes = svgRoot.GetElementsByTagName("rect");
```

✅ Right:
```csharp
NodeList rectNodes = svgRoot.QuerySelectorAll("rect");
```

### When appending CSS to an existing &lt;style&gt; element, modify TextContent, not InnerText.

❌ Wrong:
```csharp
styleElement.InnerText += cssRule;
```

✅ Right:
```csharp
styleElement.TextContent += cssRule;
```

### Do not assign the result of SvgDocument.QuerySelectorAll (which returns Aspose.Svg.Collections.NodeList) to a generic IEnumerable&lt;T&gt;; instead iterate over the returned NodeList directly (using var or NodeList type).

❌ Wrong:
```csharp
IEnumerable<Element> lineElements = svgRoot.QuerySelectorAll("line");
```

✅ Right:
```csharp
var lineElements = svgRoot.QuerySelectorAll("line");
```

### Use a builder object (e.g., SVGSVGElementBuilder) when calling SVGBuilderExtensions such as AddRect; do not call these extensions on an SVG element like SVGSVGElement.

❌ Wrong:
```csharp
paletteDoc.RootElement.AddRect(x, y, squareSize, squareSize)
```

✅ Right:
```csharp
new SVGSVGElementBuilder().AddRect(x, y, squareSize, squareSize)
```

### Use the correct enum member for HSL conversion; the Aspose.Svg.ColorModel enum defines 'Hsl', not 'Hsla'.

❌ Wrong:
```csharp
rgbaColor.Convert(ColorModel.Hsla);
```

✅ Right:
```csharp
rgbaColor.Convert(ColorModel.Hsl);
```

### IColorComponents does not expose Hue, Saturation, or Lightness properties; retrieve them from the Components array (indices 0‑2) and use the Alpha property for opacity.

❌ Wrong:
```csharp
hslaComponents.Hue, hslaComponents.Saturation, hslaComponents.Lightness
```

✅ Right:
```csharp
float hue = hslaComponents.Components.Length > 0 ? hslaComponents.Components[0] : 0f;
float saturation = hslaComponents.Components.Length > 1 ? hslaComponents.Components[1] : 0f;
float lightness = hslaComponents.Components.Length > 2 ? hslaComponents.Components[2] : 0f;
float alpha = hslaComponents.Alpha;
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load an SVG, set global stroke-opacity to 0.3 for all elements and save the updated file.](load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133/load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133.cs) |
| `new SVGDocument()` | [Generate an SVG with a programmatically defined fill and save the SVG for later use.](generate-an-svg-with-a-programmatically-defined-fill-and-save-the-svg-for-54621/generate-an-svg-with-a-programmatically-defined-fill-and-save-the-svg-for-54621.cs) |
| `document.Save(…)` | [Load an SVG, set global stroke-opacity to 0.3 for all elements and save the updated file.](load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133/load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133.cs) |
| `new SVGSVGElementBuilder()` | [Generate an SVG with a programmatically defined fill and save the SVG for later use.](generate-an-svg-with-a-programmatically-defined-fill-and-save-the-svg-for-54621/generate-an-svg-with-a-programmatically-defined-fill-and-save-the-svg-for-54621.cs) |
| `document.QuerySelectorAll(…)` | [Load an SVG, select gradient stop children inside defs, update their stop-color attributes, and save.](load-an-svg-select-gradient-stop-children-inside-defs-update-their-stop-co-55196/load-an-svg-select-gradient-stop-children-inside-defs-update-their-stop-co-55196.cs) |
| `document.Evaluate(…) (XPath)` | [Load a local SVG file, use XPath "//rect[@id='background']" to change fill to "#FFFFFF", and save.](load-a-local-svg-file-use-xpath-rect-id-background-to-change-fill-to-fffff-54666/load-a-local-svg-file-use-xpath-rect-id-background-to-change-fill-to-fffff-54666.cs) |
| `document.CreateElementNS(…)` | [Load an SVG, create &lt;rect&gt; element with width 100, height 50, and stroke color #123456, then save.](load-an-svg-create-rect-element-with-width-100-height-50-and-stroke-color-55125/load-an-svg-create-rect-element-with-width-100-height-50-and-stroke-color-55125.cs) |
| `element.SetAttribute(…)` | [Load an SVG, set global stroke-opacity to 0.3 for all elements and save the updated file.](load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133/load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133.cs) |
| `element.Style.SetProperty(…)` | [Load an SVG, change stroke color of all &lt;polyline&gt; elements to the named color blue, then save.](load-an-svg-change-stroke-color-of-all-polyline-elements-to-the-named-colo-55106/load-an-svg-change-stroke-color-of-all-polyline-elements-to-the-named-colo-55106.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Change the fill attribute of an element in an SVG, then save the modified SVG file.](change-the-fill-attribute-of-an-element-in-an-svg-then-save-the-modified-s-54614/change-the-fill-attribute-of-an-element-in-an-svg-then-save-the-modified-s-54614.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Change the stroke attribute of elements in an SVG to a new value and save the document.](change-the-stroke-attribute-of-elements-in-an-svg-to-a-new-value-and-save-54613/change-the-stroke-attribute-of-elements-in-an-svg-to-a-new-value-and-save-54613.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Generate an SVG with a programmatically defined fill and save the SVG for later use.](generate-an-svg-with-a-programmatically-defined-fill-and-save-the-svg-for-54621/generate-an-svg-with-a-programmatically-defined-fill-and-save-the-svg-for-54621.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ff0000 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55134/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55134.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #00ff00 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55135/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55135.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #0000ff using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55136/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55136.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ffff00 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55137/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55137.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ff00ff using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55138/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55138.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #00ffff using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55139/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55139.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #c0c0c0 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55140/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55140.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #808080 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55141/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55141.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ffa500 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55142/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55142.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #800080 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55143/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55143.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ff4500 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55144/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55144.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #1e90ff using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55145/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55145.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #32cd32 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55146/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55146.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ff1493 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55147/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55147.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #8b0000 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55148/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55148.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ffd700 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55149/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55149.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #00bfff using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55150/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55150.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ff69b4 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55151/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55151.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #7fff00 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55152/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55152.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ff8c00 using an inline style, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55153/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55153.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ff6347 using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55154/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55154.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #4682b4 using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55155/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55155.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #6a5acd using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55156/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55156.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #20b2aa using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55157/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55157.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #d2691e using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55158/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55158.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #b22222 using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55159/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55159.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #ff4500 using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55160/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55160.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #2e8b57 using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55161/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55161.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set its fill to #add8e6 using an internal CSS rule, and save the updated SVG.](load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55162/load-a-local-svg-create-a-rectangle-covering-its-viewbox-prepend-it-before-55162.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load a local SVG file, apply a CSS selector to change fill color of all &lt;path&gt; elements, and save.](load-a-local-svg-file-apply-a-css-selector-to-change-fill-color-of-all-pat-54647/load-a-local-svg-file-apply-a-css-selector-to-change-fill-color-of-all-pat-54647.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load a local SVG file, select all &lt;circle&gt; elements with QuerySelectorAll, change fill to "#00FF00", and save.](load-a-local-svg-file-select-all-circle-elements-with-queryselectorall-cha-54665/load-a-local-svg-file-select-all-circle-elements-with-queryselectorall-cha-54665.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load a local SVG file, use XPath "//rect[@id='background']" to change fill to "#FFFFFF", and save.](load-a-local-svg-file-use-xpath-rect-id-background-to-change-fill-to-fffff-54666/load-a-local-svg-file-use-xpath-rect-id-background-to-change-fill-to-fffff-54666.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.Evaluate(…) (XPath)` |
| [Load an SVG, add a background rectangle covering the canvas with fill color RGBA 255,255,255,0.5, then save.](load-an-svg-add-a-background-rectangle-covering-the-canvas-with-fill-color-55129/load-an-svg-add-a-background-rectangle-covering-the-canvas-with-fill-color-55129.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, add a visible line from 0,0 to 200,200 with stroke #00FF00 and stroke-width 2, and save.](load-an-svg-add-a-visible-line-from-0-0-to-200-200-with-stroke-00ff00-and-55126/load-an-svg-add-a-visible-line-from-0-0-to-200-200-with-stroke-00ff00-and-55126.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, add the comment "Generated locally", and save the updated SVG.](load-an-svg-add-the-comment-generated-locally-and-save-the-updated-svg/load-an-svg-add-the-comment-generated-locally-and-save-the-updated-svg.cs) | `document.Save(…)` |
| [Load an SVG, apply HSLA 240,100%,50%,0.5 to stroke of all &lt;line&gt; elements, then save.](load-an-svg-apply-hsla-240-100-50-0-5-to-stroke-of-all-line-elements-then-save/load-an-svg-apply-hsla-240-100-50-0-5-to-stroke-of-all-line-elements-then-save.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, apply RGBA 128,0,128,0.3 to fill of all &lt;polygon&gt; elements, and save.](load-an-svg-apply-rgba-128-0-128-0-3-to-fill-of-all-polygon-elements-and-save/load-an-svg-apply-rgba-128-0-128-0-3-to-fill-of-all-polygon-elements-and-save.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, change fill attributes of all circles, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](load-an-svg-change-fill-attributes-of-all-circles-and-save-to-a-zip-archiv-54721/load-an-svg-change-fill-attributes-of-all-circles-and-save-to-a-zip-archiv-54721.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, change fill color of all &lt;circle&gt; elements to named red, and save the SVG.](load-an-svg-change-fill-color-of-all-circle-elements-to-named-red-and-save-55102/load-an-svg-change-fill-color-of-all-circle-elements-to-named-red-and-save-55102.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, change fill color of all &lt;path&gt; elements to RGB 255,0,255, and save the modified SVG.](load-an-svg-change-fill-color-of-all-path-elements-to-rgb-255-0-255-and-sa-55104/load-an-svg-change-fill-color-of-all-path-elements-to-rgb-255-0-255-and-sa-55104.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, change fill color of all &lt;rect&gt; elements to hexadecimal #00FF00, then save the updated file.](load-an-svg-change-fill-color-of-all-rect-elements-to-hexadecimal-00ff00-t-55103/load-an-svg-change-fill-color-of-all-rect-elements-to-hexadecimal-00ff00-t-55103.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, change stroke color of all &lt;line&gt; elements to hexadecimal #123ABC, and save the edited SVG.](load-an-svg-change-stroke-color-of-all-line-elements-to-hexadecimal-123abc-55105/load-an-svg-change-stroke-color-of-all-line-elements-to-hexadecimal-123abc-55105.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, change stroke color of all &lt;polygon&gt; elements using RGBA 0,128,255,0.5, and save.](load-an-svg-change-stroke-color-of-all-polygon-elements-using-rgba-0-128-2-55107/load-an-svg-change-stroke-color-of-all-polygon-elements-using-rgba-0-128-2-55107.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.Style.SetProperty(…)` |
| [Load an SVG, change stroke color of all &lt;polyline&gt; elements to the named color blue, then save.](load-an-svg-change-stroke-color-of-all-polyline-elements-to-the-named-colo-55106/load-an-svg-change-stroke-color-of-all-polyline-elements-to-the-named-colo-55106.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.Style.SetProperty(…)` |
| [Load an SVG, convert hexadecimal #1A2B3C to RGB and write the result to a text file.](load-an-svg-convert-hexadecimal-1a2b3c-to-rgb-and-write-the-result-to-a-te-55120/load-an-svg-convert-hexadecimal-1a2b3c-to-rgb-and-write-the-result-to-a-te-55120.cs) | `new SVGDocument("input.svg")` |
| [Load an SVG, convert hexadecimal #FF4500 to RGB equivalent and save the conversion output in a JSON file.](load-an-svg-convert-hexadecimal-ff4500-to-rgb-equivalent-and-save-the-conv-55121/load-an-svg-convert-hexadecimal-ff4500-to-rgb-equivalent-and-save-the-conv-55121.cs) | `new SVGDocument("input.svg")` |
| [Load an SVG, convert HSLA 60,100%,50%,1 to hexadecimal and store the value in a JSON file.](load-an-svg-convert-hsla-60-100-50-1-to-hexadecimal-and-store-the-value-in-55122/load-an-svg-convert-hsla-60-100-50-1-to-hexadecimal-and-store-the-value-in-55122.cs) | `new SVGDocument("input.svg")` |
| [Load an SVG, create a new &lt;circle&gt; with fill color #FF8800, add it to the document, then save.](load-an-svg-create-a-new-circle-with-fill-color-ff8800-add-it-to-the-docum-55124/load-an-svg-create-a-new-circle-with-fill-color-ff8800-add-it-to-the-docum-55124.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, create &lt;rect&gt; element with width 100, height 50, and stroke color #123456, then save.](load-an-svg-create-rect-element-with-width-100-height-50-and-stroke-color-55125/load-an-svg-create-rect-element-with-width-100-height-50-and-stroke-color-55125.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, edit the TextContent of its style element to replace CSS class fill declarations, and save SVG.](load-an-svg-edit-the-textcontent-of-its-style-element-to-replace-css-class-55197/load-an-svg-edit-the-textcontent-of-its-style-element-to-replace-css-class-55197.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Load an SVG, extract colors and create a CSV listing each color code with occurrence count, then save.](load-an-svg-extract-colors-and-create-a-csv-listing-each-color-code-with-o-55101/load-an-svg-extract-colors-and-create-a-csv-listing-each-color-code-with-o-55101.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG, extract unique colors and generate an SVG palette displaying each color a square, then save.](load-an-svg-extract-unique-colors-and-generate-an-svg-palette-displaying-e-55100/load-an-svg-extract-unique-colors-and-generate-an-svg-palette-displaying-e-55100.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, extract unique colors from attributes, styles, and gradients, and save as JSON report.](load-an-svg-extract-unique-colors-from-attributes-styles-and-gradients-and-55099/load-an-svg-extract-unique-colors-from-attributes-styles-and-gradients-and-55099.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG, prepend a canvas-sized background rectangle and use internal CSS to set its fill to #EFEFEF, then save.](load-an-svg-prepend-a-canvas-sized-background-rectangle-and-use-internal-c-55118/load-an-svg-prepend-a-canvas-sized-background-rectangle-and-use-internal-c-55118.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, prepend a canvas-sized background rectangle, apply its fill through a CSS rule, and save.](load-an-svg-prepend-a-canvas-sized-background-rectangle-apply-its-fill-thr-55180/load-an-svg-prepend-a-canvas-sized-background-rectangle-apply-its-fill-thr-55180.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, prepend a canvas-sized rectangle with inline fill lightgray behind existing content, and save.](load-an-svg-prepend-a-canvas-sized-rectangle-with-inline-fill-lightgray-be-55119/load-an-svg-prepend-a-canvas-sized-rectangle-with-inline-fill-lightgray-be-55119.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, remove fill attributes from all path elements, and save to a file.](load-an-svg-remove-fill-attributes-from-all-path-elements-and-save-to-a-file/load-an-svg-remove-fill-attributes-from-all-path-elements-and-save-to-a-file.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, remove stroke attributes from all polyline elements, and save to a zip archive; implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with local resources.](load-an-svg-remove-stroke-attributes-from-all-polyline-elements-and-save-t-54738/load-an-svg-remove-stroke-attributes-from-all-polyline-elements-and-save-t-54738.cs) | `document.Save(…)` |
| [Load an SVG, replace all fill colors named red with HSLA 0,100%,50%,0.4, and save the updated SVG.](load-an-svg-replace-all-fill-colors-named-red-with-hsla-0-100-50-0-4-and-s-55130/load-an-svg-replace-all-fill-colors-named-red-with-hsla-0-100-50-0-4-and-s-55130.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG, replace all instances of the named color green with RGBA 0,255,0,0.6, and save.](load-an-svg-replace-all-instances-of-the-named-color-green-with-rgba-0-255-55112/load-an-svg-replace-all-instances-of-the-named-color-green-with-rgba-0-255-55112.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, replace all stroke colors named black with RGBA 0,0,0,0.6, then save the document.](load-an-svg-replace-all-stroke-colors-named-black-with-rgba-0-0-0-0-6-then-55131/load-an-svg-replace-all-stroke-colors-named-black-with-rgba-0-0-0-0-6-then-55131.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, replace fill color #CCCCCC with fill color #333333 throughout the document, and save SVG.](load-an-svg-replace-fill-color-cccccc-with-fill-color-333333-throughout-th-55111/load-an-svg-replace-fill-color-cccccc-with-fill-color-333333-throughout-th-55111.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, select gradient stop children inside defs, update their stop-color attributes, and save.](load-an-svg-select-gradient-stop-children-inside-defs-update-their-stop-co-55196/load-an-svg-select-gradient-stop-children-inside-defs-update-their-stop-co-55196.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, set fill-opacity of all &lt;ellipse&gt; elements to 0.4, and write updated SVG to disk.](load-an-svg-set-fill-opacity-of-all-ellipse-elements-to-0-4-and-write-upda-55114/load-an-svg-set-fill-opacity-of-all-ellipse-elements-to-0-4-and-write-upda-55114.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, set global fill-opacity to 0.5 for the entire document and save the result.](load-an-svg-set-global-fill-opacity-to-0-5-for-the-entire-document-and-sav-55132/load-an-svg-set-global-fill-opacity-to-0-5-for-the-entire-document-and-sav-55132.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, set global stroke-opacity to 0.3 for all elements and save the updated file.](load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133/load-an-svg-set-global-stroke-opacity-to-0-3-for-all-elements-and-save-the-55133.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, set stroke-opacity of all &lt;path&gt; elements to 0.75, then save the resulting SVG file.](load-an-svg-set-stroke-opacity-of-all-path-elements-to-0-75-then-save-the-55115/load-an-svg-set-stroke-opacity-of-all-path-elements-to-0-75-then-save-the-55115.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, update color declarations in the TextContent of its style element, and save SVG.](load-an-svg-update-color-declarations-in-the-textcontent-of-its-style-elem-55195/load-an-svg-update-color-declarations-in-the-textcontent-of-its-style-elem-55195.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load SVG, add a background rectangle with a solid color, then save the SVG.](load-svg-add-a-background-rectangle-with-a-solid-color-then-save-the-svg/load-svg-add-a-background-rectangle-with-a-solid-color-then-save-the-svg.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load SVG, adjust the overall opacity attribute on the root element to 50%, then save.](load-svg-adjust-the-overall-opacity-attribute-on-the-root-element-to-50-th-55190/load-svg-adjust-the-overall-opacity-attribute-on-the-root-element-to-50-th-55190.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load SVG, apply an HSLA transparent stroke to a circle element, then save the updated SVG.](load-svg-apply-an-hsla-transparent-stroke-to-a-circle-element-then-save-th-55176/load-svg-apply-an-hsla-transparent-stroke-to-a-circle-element-then-save-th-55176.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.Style.SetProperty(…)` |
| [Load SVG, apply an RGBA transparent fill to a rectangle element, then save the modified SVG.](load-svg-apply-an-rgba-transparent-fill-to-a-rectangle-element-then-save-t-55175/load-svg-apply-an-rgba-transparent-fill-to-a-rectangle-element-then-save-t-55175.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load SVG, convert an RGBA color to HSLA using the Color class, apply the new color, then save.](load-svg-convert-an-rgba-color-to-hsla-using-the-color-class-apply-the-new-55169/load-svg-convert-an-rgba-color-to-hsla-using-the-color-class-apply-the-new-55169.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load SVG, parse a hex color with the Color class, replace it with a named color, then save.](load-svg-parse-a-hex-color-with-the-color-class-replace-it-with-a-named-co-55168/load-svg-parse-a-hex-color-with-the-color-class-replace-it-with-a-named-co-55168.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace a CSS inline style color with a new RGBA transparent value, then save.](load-svg-replace-a-css-inline-style-color-with-a-new-rgba-transparent-valu-55193/load-svg-replace-a-css-inline-style-color-with-a-new-rgba-transparent-valu-55193.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace a CSS inline style color with an HSLA transparent value, then save.](load-svg-replace-a-css-inline-style-color-with-an-hsla-transparent-value-t-55194/load-svg-replace-a-css-inline-style-color-with-an-hsla-transparent-value-t-55194.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.Style.SetProperty(…)` |
| [Load SVG, replace colors in both fill and stroke attributes using the Color class conversion, then save.](load-svg-replace-colors-in-both-fill-and-stroke-attributes-using-the-color-55189/load-svg-replace-colors-in-both-fill-and-stroke-attributes-using-the-color-55189.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load SVG, replace colors in inline style attributes using GetAttribute and SetAttribute, then save.](load-svg-replace-colors-in-inline-style-attributes-using-getattribute-and-55183/load-svg-replace-colors-in-inline-style-attributes-using-getattribute-and-55183.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace colors in presentation attributes using GetAttribute and SetAttribute, then save.](load-svg-replace-colors-in-presentation-attributes-using-getattribute-and-55182/load-svg-replace-colors-in-presentation-attributes-using-getattribute-and-55182.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load SVG, replace fill attributes matching a hex code with a new hex code via SetAttribute, then save.](load-svg-replace-fill-attributes-matching-a-hex-code-with-a-new-hex-code-v-55187/load-svg-replace-fill-attributes-matching-a-hex-code-with-a-new-hex-code-v-55187.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace fill attributes of a target color via GetAttribute and SetAttribute, then save.](load-svg-replace-fill-attributes-of-a-target-color-via-getattribute-and-se-55163/load-svg-replace-fill-attributes-of-a-target-color-via-getattribute-and-se-55163.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace inline style color definitions using GetAttribute and SetAttribute, then save the updated SVG.](load-svg-replace-inline-style-color-definitions-using-getattribute-and-set-55166/load-svg-replace-inline-style-color-definitions-using-getattribute-and-set-55166.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace stroke attributes matching a hex code with a new hex code via SetAttribute, then save.](load-svg-replace-stroke-attributes-matching-a-hex-code-with-a-new-hex-code-55188/load-svg-replace-stroke-attributes-matching-a-hex-code-with-a-new-hex-code-55188.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace stroke attributes of a specific color using GetAttribute and SetAttribute, then save.](load-svg-replace-stroke-attributes-of-a-specific-color-using-getattribute-55164/load-svg-replace-stroke-attributes-of-a-specific-color-using-getattribute-55164.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace the entire color palette by converting each color with the Color class, then save.](load-svg-replace-the-entire-color-palette-by-converting-each-color-with-th-55167/load-svg-replace-the-entire-color-palette-by-converting-each-color-with-th-55167.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load SVG, select all elements with a given stroke using QuerySelectorAll, change the stroke color, then save.](load-svg-select-all-elements-with-a-given-stroke-using-queryselectorall-ch-55171/load-svg-select-all-elements-with-a-given-stroke-using-queryselectorall-ch-55171.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, select elements with a specific fill using QuerySelector, replace the fill, then save.](load-svg-select-elements-with-a-specific-fill-using-queryselector-replace-55170/load-svg-select-elements-with-a-specific-fill-using-queryselector-replace-55170.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load SVG, set fill-opacity on a shape to make its fill partially transparent, then save.](load-svg-set-fill-opacity-on-a-shape-to-make-its-fill-partially-transparen-55173/load-svg-set-fill-opacity-on-a-shape-to-make-its-fill-partially-transparen-55173.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load SVG, set fill-opacity to 0.3 on a specific path element, then save.](load-svg-set-fill-opacity-to-0-3-on-a-specific-path-element-then-save/load-svg-set-fill-opacity-to-0-3-on-a-specific-path-element-then-save.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load SVG, set stroke-opacity on a path to create semi‑transparent outlines, then save.](load-svg-set-stroke-opacity-on-a-path-to-create-semi-transparent-outlines-55174/load-svg-set-stroke-opacity-on-a-path-to-create-semi-transparent-outlines-55174.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Load SVG, set stroke-opacity to 0.4 on a group of elements selected by QuerySelectorAll, then save.](load-svg-set-stroke-opacity-to-0-4-on-a-group-of-elements-selected-by-quer-55192/load-svg-set-stroke-opacity-to-0-4-on-a-group-of-elements-selected-by-quer-55192.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load SVG, update the opacity attribute on a group element to increase transparency, then save.](load-svg-update-the-opacity-attribute-on-a-group-element-to-increase-trans-55172/load-svg-update-the-opacity-attribute-on-a-group-element-to-increase-trans-55172.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load SVG, use the Builder API to insert a background element with a chosen color, then save.](load-svg-use-the-builder-api-to-insert-a-background-element-with-a-chosen-55181/load-svg-use-the-builder-api-to-insert-a-background-element-with-a-chosen-55181.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Parse HEX #ABCDEF with Color.FromString, convert its components to the HSL color model, include the color's alpha value, and write an HSLA string to a local text report.](parse-hex-abcdef-with-color-fromstring-convert-its-components-to-the-hsl-c-55123/parse-hex-abcdef-with-color-fromstring-convert-its-components-to-the-hsl-c-55123.cs) |  |
| [Parse "hwb(180 20% 30%)" using Color.FromString, convert to RGB with ToRgbString, and save the result to a local text file.](parse-hwb-180-20-30-using-color-fromstring-convert-to-rgb-with-torgbstring-55219/parse-hwb-180-20-30-using-color-fromstring-convert-to-rgb-with-torgbstring-55219.cs) |  |
| [Parse "hwb(210 10% 20%)" using Color.FromString, convert to RGB with ToRgbString, and save the result to a local text file.](parse-hwb-210-10-20-using-color-fromstring-convert-to-rgb-with-torgbstring-55203/parse-hwb-210-10-20-using-color-fromstring-convert-to-rgb-with-torgbstring-55203.cs) |  |
| [Parse the CMYK color "cmyk(0,0,0,0)" using Color.FromString and write its RGB string to cmyk_rgb.txt.](parse-the-cmyk-color-cmyk-0-0-0-0-using-color-fromstring-and-write-its-rgb-55208/parse-the-cmyk-color-cmyk-0-0-0-0-using-color-fromstring-and-write-its-rgb-55208.cs) |  |
| [Parse the CSS color "#FF5733" with Color.FromString, normalize to HEX, and write the result to normalized_color.txt.](parse-the-css-color-ff5733-with-color-fromstring-normalize-to-hex-and-writ-55217/parse-the-css-color-ff5733-with-color-fromstring-normalize-to-hex-and-writ-55217.cs) |  |
| [Parse the CSS color "hsl(0,100%,50%)" using Color.FromString, convert to RGBA HEX via ToRgbaHexString, and write to hsl_rgbahex.txt.](parse-the-css-color-hsl-0-100-50-using-color-fromstring-convert-to-rgba-he-55225/parse-the-css-color-hsl-0-100-50-using-color-fromstring-convert-to-rgba-he-55225.cs) |  |
| [Parse the HEX color "#1A2B3C" with Color.FromString and save its RGB string to output.txt.](parse-the-hex-color-1a2b3c-with-color-fromstring-and-save-its-rgb-string-t-55198/parse-the-hex-color-1a2b3c-with-color-fromstring-and-save-its-rgb-string-t-55198.cs) |  |
| [Parse the HSL color "hsl(210,40%,20%)" with Color.FromString and save its RGB string into hsl_to_rgb.txt.](parse-the-hsl-color-hsl-210-40-20-with-color-fromstring-and-save-its-rgb-s-55201/parse-the-hsl-color-hsl-210-40-20-with-color-fromstring-and-save-its-rgb-s-55201.cs) |  |
| [Parse the HSLA color "hsla(210,40%,20%,0.7)" using Color.FromString and write its HEX string to hsla_hex.txt.](parse-the-hsla-color-hsla-210-40-20-0-7-using-color-fromstring-and-write-i-55202/parse-the-hsla-color-hsla-210-40-20-0-7-using-color-fromstring-and-write-i-55202.cs) |  |
| [Parse the LAB color "lab(50 20 -30)" with Color.FromString and save its HEX string to lab_hex.txt.](parse-the-lab-color-lab-50-20-30-with-color-fromstring-and-save-its-hex-st-55204/parse-the-lab-color-lab-50-20-30-with-color-fromstring-and-save-its-hex-st-55204.cs) |  |
| [Parse the LAB color "lab(70 10 -10)" with Color.FromString, obtain its HEX via ToRgbHexString, and write to lab_hex.txt.](parse-the-lab-color-lab-70-10-10-with-color-fromstring-obtain-its-hex-via-55220/parse-the-lab-color-lab-70-10-10-with-color-fromstring-obtain-its-hex-via-55220.cs) |  |
| [Parse the LCH color "lch(60 30 120)" using Color.FromString and write its RGB string to lch_rgb.txt.](parse-the-lch-color-lch-60-30-120-using-color-fromstring-and-write-its-rgb-55205/parse-the-lch-color-lch-60-30-120-using-color-fromstring-and-write-its-rgb-55205.cs) |  |
| [Parse the LCH color "lch(80 40 200)" using Color.FromString, convert to RGBA HEX via ToRgbaHexString, and store result in lch_rgbahex.txt.](parse-the-lch-color-lch-80-40-200-using-color-fromstring-convert-to-rgba-h-55221/parse-the-lch-color-lch-80-40-200-using-color-fromstring-convert-to-rgba-h-55221.cs) |  |
| [Parse the named color "goldenrod" using Color.FromString and write its RGBA HEX to goldenrod_rgbahex.txt.](parse-the-named-color-goldenrod-using-color-fromstring-and-write-its-rgba-55210/parse-the-named-color-goldenrod-using-color-fromstring-and-write-its-rgba-55210.cs) |  |
| [Parse the named color "steelblue" with Color.FromString and save its RGB string to steelblue_rgb.txt.](parse-the-named-color-steelblue-with-color-fromstring-and-save-its-rgb-str-55209/parse-the-named-color-steelblue-with-color-fromstring-and-save-its-rgb-str-55209.cs) |  |
| [Parse the OKLAB color "oklab(0.4 0.05 0.1)" via Color.FromString, normalize to RGB string with ToRgbString, and save to oklab_rgb.txt.](parse-the-oklab-color-oklab-0-4-0-05-0-1-via-color-fromstring-normalize-to-55222/parse-the-oklab-color-oklab-0-4-0-05-0-1-via-color-fromstring-normalize-to-55222.cs) |  |
| [Parse the OKLAB color "oklab(0.5 0.1 0.2)" via Color.FromString and output its RGBA HEX to oklab_rgbahex.txt.](parse-the-oklab-color-oklab-0-5-0-1-0-2-via-color-fromstring-and-output-it-55206/parse-the-oklab-color-oklab-0-5-0-1-0-2-via-color-fromstring-and-output-it-55206.cs) |  |
| [Parse the OKLCH color "oklch(0.6 0.2 120)" with Color.FromString and save its HEX string to oklch_hex.txt.](parse-the-oklch-color-oklch-0-6-0-2-120-with-color-fromstring-and-save-its-55207/parse-the-oklch-color-oklch-0-6-0-2-120-with-color-fromstring-and-save-its-55207.cs) |  |
| [Parse the OKLCH color "oklch(0.7 0.3 250)" with Color.FromString, convert to HEX using ToRgbHexString, and write to oklch_hex.txt.](parse-the-oklch-color-oklch-0-7-0-3-250-with-color-fromstring-convert-to-h-55223/parse-the-oklch-color-oklch-0-7-0-3-250-with-color-fromstring-convert-to-h-55223.cs) |  |
| [Parse the RGB color "rgb(26,43,60)" using Color.FromString and write its HEX representation to result.txt.](parse-the-rgb-color-rgb-26-43-60-using-color-fromstring-and-write-its-hex-55199/parse-the-rgb-color-rgb-26-43-60-using-color-fromstring-and-write-its-hex-55199.cs) |  |
| [Parse the RGBA color "rgba(26,43,60,0.5)" via Color.FromString and output its RGBA HEX to colors.hex.](parse-the-rgba-color-rgba-26-43-60-0-5-via-color-fromstring-and-output-its-55200/parse-the-rgba-color-rgba-26-43-60-0-5-via-color-fromstring-and-output-its-55200.cs) |  |
| [Read cmyk_data.txt, parse each CMYK definition via Color.FromString, convert to HEX using ToRgbHexString, and output to cmyk_hex.txt.](read-cmyk-data-txt-parse-each-cmyk-definition-via-color-fromstring-convert-55216/read-cmyk-data-txt-parse-each-cmyk-definition-via-color-fromstring-convert-55216.cs) |  |
| [Read colors_input.txt, parse each CSS color with Color.FromString, and save normalized HEX strings to colors_normalized.txt.](read-colors-input-txt-parse-each-css-color-with-color-fromstring-and-save-55211/read-colors-input-txt-parse-each-css-color-with-color-fromstring-and-save-55211.cs) |  |
| [Read HEX strings from hex_list.txt, parse each with Color.FromString, convert using ToRgbString, and write rgb_output.txt.](read-hex-strings-from-hex-list-txt-parse-each-with-color-fromstring-conver-55212/read-hex-strings-from-hex-list-txt-parse-each-with-color-fromstring-conver-55212.cs) |  |
| [Read hsl_values.txt, parse each HSL entry via Color.FromString, convert to HEX with ToRgbHexString, and store in hsl_hex.txt.](read-hsl-values-txt-parse-each-hsl-entry-via-color-fromstring-convert-to-h-55214/read-hsl-values-txt-parse-each-hsl-entry-via-color-fromstring-convert-to-h-55214.cs) |  |
| [Read mixed_colors.txt, parse each color with Color.FromString, convert to RGB and HEX, and save to combined_output.txt.](read-mixed-colors-txt-parse-each-color-with-color-fromstring-convert-to-rg-55224/read-mixed-colors-txt-parse-each-color-with-color-fromstring-convert-to-rg-55224.cs) |  |
| [Read names.txt, parse each named color using Color.FromString, convert to RGB strings with ToRgbString, and save to named_rgb.txt.](read-names-txt-parse-each-named-color-using-color-fromstring-convert-to-rg-55215/read-names-txt-parse-each-named-color-using-color-fromstring-convert-to-rg-55215.cs) |  |
| [Read palette.txt, parse each color with Color.FromString, convert to RGBA HEX via ToRgbaHexString, and generate palette_rgbahex.txt.](read-palette-txt-parse-each-color-with-color-fromstring-convert-to-rgba-he-55218/read-palette-txt-parse-each-color-with-color-fromstring-convert-to-rgba-he-55218.cs) |  |
| [Read rgb_list.txt, parse each with Color.FromString, convert to RGBA HEX via ToRgbaHexString, and write to rgbahex_output.txt.](read-rgb-list-txt-parse-each-with-color-fromstring-convert-to-rgba-hex-via-55213/read-rgb-list-txt-parse-each-with-color-fromstring-convert-to-rgba-hex-via-55213.cs) |  |
| [Set the fill attribute of a group element and save the modified SVG to a memory stream; write the resulting stream bytes to a local SVG file.](set-the-fill-attribute-of-a-group-element-and-save-the-modified-svg-to-a-m-54703/set-the-fill-attribute-of-a-group-element-and-save-the-modified-svg-to-a-m-54703.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Re-theming SVG icons and logos to brand colors in bulk
- Converting colors between named, hex, RGB and HSL forms
- Auditing the colors a set of SVG files uses

---

Updated 2026-12-07 · 126 examples · [↑ Root agents.md](../agents.md)
