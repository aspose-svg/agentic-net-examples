---
category: styles
display_name: Styles
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 78
generated: 2026-12-07
parent: ../agents.md
---

# Styles

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Styles**: styling SVG with CSS: style sheets, classes, inline styles and fonts.

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Styles** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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
| `Aspose.Svg` | 78 | SVGDocument and the SVG element types |
| `System` | 76 | Console, Math, exceptions |
| `Aspose.Svg.Dom` | 52 | DOM nodes, elements and attributes |
| `Aspose.Svg.Builder` | 17 | fluent SVG Builder API |
| `System.IO` | 12 | files, streams and paths |
| `System.Drawing` | 10 | Color for the builder API |
| `Aspose.Svg.Collections` | 7 | DOM collections |
| `System.Text` | 3 | StringBuilder, encodings |
| `Aspose.Svg.Dom.Css` | 3 | CSS object model |
| `System.Linq` | 2 | LINQ queries |
| `System.Collections.Generic` | 2 | List, Dictionary |
| `System.Text.Json` | 1 | JSON |

## Common Mistakes

Verified corrections learned while generating this category:

### Only SVGElement (or derived) objects expose the Style property; do not access Style on a generic Element.

❌ Wrong:
```csharp
ICSSStyleDeclaration style = element.Style;
```

✅ Right:
```csharp
if (element is SVGElement svgElement) { ICSSStyleDeclaration style = svgElement.Style; /* use style */ }
```

### Do not call a non‑existent AddStyle method on SVGSVGElement; instead create a &lt;style&gt; element via CreateElementNS, set its TextContent, and append it to the root.

❌ Wrong:
```csharp
document.RootElement.AddStyle(s => ...);
```

✅ Right:
```csharp
var style = (SVGStyleElement)document.CreateElementNS("http://www.w3.org/2000/svg", "style");
style.TextContent = "...";
document.RootElement.AppendChild(style);
```

### When accessing the inline style of an SVG node, cast the generic `Element` to `SVGElement` (or a more specific SVG element type) because the `Style` property is defined only on `SVGElement`, not on the base `Element` class.

❌ Wrong:
```csharp
ICSSStyleDeclaration inlineStyle = element.Style;
```

✅ Right:
```csharp
if (element is SVGElement svgElement) { ICSSStyleDeclaration inlineStyle = svgElement.Style; }
```

### Do not call a non‑existent SetProperty on RuleBuilder; instead use the AddRule overload that accepts a selector and a CSS declaration string (or use the proper property‑adding methods provided by the API).

❌ Wrong:
```csharp
rule.SetProperty("fill", "lightgrey");
```

✅ Right:
```csharp
style.AddRule("g", "fill: lightgrey; stroke: black; stroke-width: 2;");
```

### When specifying the offset for a gradient stop via Builder API, use the StopUnitType enum, not LengthType.

❌ Wrong:
```csharp
.AddStop(st => st.Offset(0, LengthType.Percentage).StopColor(Color.Red))
```

✅ Right:
```csharp
.AddStop(st => st.Offset(0, StopUnitType.Percentage).StopColor(Color.Red))
```

### When creating SVG-specific elements with `SvgDocument.CreateElementNS`, explicitly cast the returned `Element` to `SVGElement` before assigning to an `SVGElement` variable.

❌ Wrong:
```csharp
SVGElement styleElement = document.CreateElementNS(SvgNamespace, "style");
```

✅ Right:
```csharp
SVGElement styleElement = (SVGElement)document.CreateElementNS(SvgNamespace, "style");
```

### When setting visibility on a rule builder, use the Aspose.Svg.Builder.Visibility enum value instead of a string.

❌ Wrong:
```csharp
r.Visibility("visible");
```

✅ Right:
```csharp
r.Visibility(Visibility.Visible);
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load a local SVG file, use QuerySelectorAll to increase stroke width of selected &lt;line&gt; elements, and save.](load-a-local-svg-file-use-queryselectorall-to-increase-stroke-width-of-sel-54648/load-a-local-svg-file-use-queryselectorall-to-increase-stroke-width-of-sel-54648.cs) |
| `new SVGDocument()` | [Update line stroke attribute via Builder API, setting color #123456 and width 2, then save.](update-line-stroke-attribute-via-builder-api-setting-color-123456-and-widt-54940/update-line-stroke-attribute-via-builder-api-setting-color-123456-and-widt-54940.cs) |
| `document.Save(…)` | [Load an SVG file, change the stroke width of path elements via code, and save the resulting SVG.](load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978/load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978.cs) |
| `new SVGSVGElementBuilder()` | [Update line stroke attribute via Builder API, setting color #123456 and width 2, then save.](update-line-stroke-attribute-via-builder-api-setting-color-123456-and-widt-54940/update-line-stroke-attribute-via-builder-api-setting-color-123456-and-widt-54940.cs) |
| `document.QuerySelectorAll(…)` | [Load an SVG file, change the stroke width of path elements via code, and save the resulting SVG.](load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978/load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978.cs) |
| `document.CreateElementNS(…)` | [Load an SVG file, apply global CSS rules after normalization, then save the SVG.](load-an-svg-file-apply-global-css-rules-after-normalization-then-save-the-svg/load-an-svg-file-apply-global-css-rules-after-normalization-then-save-the-svg.cs) |
| `element.SetAttribute(…)` | [Load an SVG file, normalize its styling, and save the normalized SVG document.](load-an-svg-file-normalize-its-styling-and-save-the-normalized-svg-document/load-an-svg-file-normalize-its-styling-and-save-the-normalized-svg-document.cs) |
| `element.Style.SetProperty(…)` | [Load an SVG file, change the stroke width of path elements via code, and save the resulting SVG.](load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978/load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Add a CSS rule for polygons, then apply an inline style overriding fill color, and save SVG.](add-a-css-rule-for-polygons-then-apply-an-inline-style-overriding-fill-col-54941/add-a-css-rule-for-polygons-then-apply-an-inline-style-overriding-fill-col-54941.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Add a selector for paths setting fill-rule evenodd and clip-rule nonzero, then save SVG.](add-a-selector-for-paths-setting-fill-rule-evenodd-and-clip-rule-nonzero-t-54960/add-a-selector-for-paths-setting-fill-rule-evenodd-and-clip-rule-nonzero-t-54960.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Add a selector for text elements setting font-weight bold and text-anchor middle, then save SVG.](add-a-selector-for-text-elements-setting-font-weight-bold-and-text-anchor-54952/add-a-selector-for-text-elements-setting-font-weight-bold-and-text-anchor-54952.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Add an !important CSS declaration to a fill property, then save SVG with the updated styling applied.](add-an-important-css-declaration-to-a-fill-property-then-save-svg-with-the-55015/add-an-important-css-declaration-to-a-fill-property-then-save-svg-with-the-55015.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Add an !important declaration in a CSS rule to override inline styles, then save the SVG.](add-an-important-declaration-in-a-css-rule-to-override-inline-styles-then-55006/add-an-important-declaration-in-a-css-rule-to-override-inline-styles-then-55006.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Add @font-face rule with data URI source and apply embedded font to captions via CSS, then save SVG.](add-font-face-rule-with-data-uri-source-and-apply-embedded-font-to-caption-54968/add-font-face-rule-with-data-uri-source-and-apply-embedded-font-to-caption-54968.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Add @font-face rule with local font path and apply to headings via CSS selector, then save SVG.](add-font-face-rule-with-local-font-path-and-apply-to-headings-via-css-sele-54953/add-font-face-rule-with-local-font-path-and-apply-to-headings-via-css-sele-54953.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Add multiple text elements with consistent styling using a global CSS block, then save SVG.](add-multiple-text-elements-with-consistent-styling-using-a-global-css-bloc-55011/add-multiple-text-elements-with-consistent-styling-using-a-global-css-bloc-55011.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Apply both CSS !important and inline style to same attribute, then save SVG with the updated styling applied.](apply-both-css-important-and-inline-style-to-same-attribute-then-save-svg-55025/apply-both-css-important-and-inline-style-to-same-attribute-then-save-svg-55025.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Apply global CSS styles to an entire SVG document, then save the fully styled SVG file.](apply-global-css-styles-to-an-entire-svg-document-then-save-the-fully-styl-55013/apply-global-css-styles-to-an-entire-svg-document-then-save-the-fully-styl-55013.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Apply inline style attributes to specific SVG elements, then save the modified SVG file.](apply-inline-style-attributes-to-specific-svg-elements-then-save-the-modif-55004/apply-inline-style-attributes-to-specific-svg-elements-then-save-the-modif-55004.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Create a CSS rule for groups, then add inline styles on elements to override color, and save SVG.](create-a-css-rule-for-groups-then-add-inline-styles-on-elements-to-overrid-54958/create-a-css-rule-for-groups-then-add-inline-styles-on-elements-to-overrid-54958.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Create a CSS selector applying the custom @font-face font to text elements, then save SVG.](create-a-css-selector-applying-the-custom-font-face-font-to-text-elements-54935/create-a-css-selector-applying-the-custom-font-face-font-to-text-elements-54935.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a CSS selector for SVG text setting font-size and text-decoration, apply it to visible text, and save SVG.](create-a-css-selector-for-svg-text-setting-font-size-and-text-decoration-a-54961/create-a-css-selector-for-svg-text-setting-font-size-and-text-decoration-a-54961.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a new Style element containing global CSS, append it to the SVG root, and save the document.](create-a-new-style-element-containing-global-css-append-it-to-the-svg-root-55003/create-a-new-style-element-containing-global-css-append-it-to-the-svg-root-55003.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a selector for lines setting marker-start to a custom arrow defined in defs, then save SVG.](create-a-selector-for-lines-setting-marker-start-to-a-custom-arrow-defined-54969/create-a-selector-for-lines-setting-marker-start-to-a-custom-arrow-defined-54969.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a style element that defines font-family, append to SVG root, and save document.](create-a-style-element-that-defines-font-family-append-to-svg-root-and-sav-55024/create-a-style-element-that-defines-font-family-append-to-svg-root-and-sav-55024.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a styled circle using RuleBuilder, assigning fill and stroke from defined CSS rules, then save.](create-a-styled-circle-using-rulebuilder-assigning-fill-and-stroke-from-de-54936/create-a-styled-circle-using-rulebuilder-assigning-fill-and-stroke-from-de-54936.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Create an SVG containing a canvas-sized background rectangle, style that rectangle with a CSS fill rule, and save SVG.](create-an-svg-containing-a-canvas-sized-background-rectangle-style-that-re-55030/create-an-svg-containing-a-canvas-sized-background-rectangle-style-that-re-55030.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create an SVG style element with CSS rules for text specifying font-size and fill, add text using those rules, and save SVG.](create-an-svg-style-element-with-css-rules-for-text-specifying-font-size-a-54944/create-an-svg-style-element-with-css-rules-for-text-specifying-font-size-a-54944.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create an SVG with both presentation attributes and inline styles, then save with the updated styling applied.](create-an-svg-with-both-presentation-attributes-and-inline-styles-then-sav-55014/create-an-svg-with-both-presentation-attributes-and-inline-styles-then-sav-55014.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Create an SVGStyleElementBuilder, call AddStyle to insert a &lt;style&gt; block with global text styling, then save.](create-an-svgstyleelementbuilder-call-addstyle-to-insert-a-style-block-wit-54932/create-an-svgstyleelementbuilder-call-addstyle-to-insert-a-style-block-wit-54932.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Define a CSS rule for links, then apply an inline style changing fill, and save SVG.](define-a-css-rule-for-links-then-apply-an-inline-style-changing-fill-and-s-54949/define-a-css-rule-for-links-then-apply-an-inline-style-changing-fill-and-s-54949.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Ensure @font-face src points to local .otf file, render subtitles, then save SVG.](ensure-font-face-src-points-to-local-otf-file-render-subtitles-then-save-svg/ensure-font-face-src-points-to-local-otf-file-render-subtitles-then-save-svg.cs) | `document.Save(…)` |
| [Initialize a RuleBuilder and add a selector for groups setting opacity and visibility, then save SVG.](initialize-a-rulebuilder-and-add-a-selector-for-groups-setting-opacity-and-54943/initialize-a-rulebuilder-and-add-a-selector-for-groups-setting-opacity-and-54943.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Initialize a RuleBuilder and create a CSS selector that sets circle fill color to blue, then save SVG.](initialize-a-rulebuilder-and-create-a-css-selector-that-sets-circle-fill-c-54931/initialize-a-rulebuilder-and-create-a-css-selector-that-sets-circle-fill-c-54931.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Inject a style element containing multiple CSS selectors, append to root, and save SVG.](inject-a-style-element-containing-multiple-css-selectors-append-to-root-an-55033/inject-a-style-element-containing-multiple-css-selectors-append-to-root-an-55033.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Inspect presentation attributes of a shape element using DOM inspection tools and export the SVG.](inspect-presentation-attributes-of-a-shape-element-using-dom-inspection-to-55008/inspect-presentation-attributes-of-a-shape-element-using-dom-inspection-to-55008.cs) | `document.Save(…)` |
| [Load a local SVG file, extract all style definitions and save them to styles.css.](load-a-local-svg-file-extract-all-style-definitions-and-save-them-to-styles-css/load-a-local-svg-file-extract-all-style-definitions-and-save-them-to-styles-css.cs) | `document.QuerySelectorAll(…)` |
| [Load a local SVG file, extract the content of the style element and save as extracted_style.css.](load-a-local-svg-file-extract-the-content-of-the-style-element-and-save-as-54669/load-a-local-svg-file-extract-the-content-of-the-style-element-and-save-as-54669.cs) |  |
| [Load a local SVG file, select an element with class "highlight", set its style to "stroke:red", and save.](load-a-local-svg-file-select-an-element-with-class-highlight-set-its-style-54664/load-a-local-svg-file-select-an-element-with-class-highlight-set-its-style-54664.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load a local SVG file, use QuerySelectorAll to increase stroke width of selected &lt;line&gt; elements, and save.](load-a-local-svg-file-use-queryselectorall-to-increase-stroke-width-of-sel-54648/load-a-local-svg-file-use-queryselectorall-to-increase-stroke-width-of-sel-54648.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load a TrueType font from relative path, link it in @font-face rule, then save SVG.](load-a-truetype-font-from-relative-path-link-it-in-font-face-rule-then-save-svg/load-a-truetype-font-from-relative-path-link-it-in-font-face-rule-then-save-svg.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Load an SVG, add a global CSS rule targeting class .highlight, and save the SVG.](load-an-svg-add-a-global-css-rule-targeting-class-highlight-and-save-the-svg/load-an-svg-add-a-global-css-rule-targeting-class-highlight-and-save-the-svg.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, add a style element whose TextContent contains an @font-face rule referencing a local TrueType font, apply that font to visible text, and save SVG.](load-an-svg-add-a-style-element-whose-textcontent-contains-an-font-face-ru-54934/load-an-svg-add-a-style-element-whose-textcontent-contains-an-font-face-ru-54934.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, add multiple shape elements with shared CSS class, and save the SVG.](load-an-svg-add-multiple-shape-elements-with-shared-css-class-and-save-the-svg/load-an-svg-add-multiple-shape-elements-with-shared-css-class-and-save-the-svg.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, apply both presentation attributes and CSS rules, and save the combined styled SVG.](load-an-svg-apply-both-presentation-attributes-and-css-rules-and-save-the-55012/load-an-svg-apply-both-presentation-attributes-and-css-rules-and-save-the-55012.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG, apply CSS rule with !important to override existing inline color, save SVG.](load-an-svg-apply-css-rule-with-important-to-override-existing-inline-colo-55031/load-an-svg-apply-css-rule-with-important-to-override-existing-inline-colo-55031.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, collect presentation attributes, inline declarations and matching style rules for a selected element, and save a JSON inventory without claiming a computed cascade result.](load-an-svg-collect-presentation-attributes-inline-declarations-and-matchi-54983/load-an-svg-collect-presentation-attributes-inline-declarations-and-matchi-54983.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG file, apply consistent styling using presentation attributes, and save the SVG.](load-an-svg-file-apply-consistent-styling-using-presentation-attributes-an-54988/load-an-svg-file-apply-consistent-styling-using-presentation-attributes-an-54988.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG file, apply global CSS rules after normalization, then save the SVG.](load-an-svg-file-apply-global-css-rules-after-normalization-then-save-the-svg/load-an-svg-file-apply-global-css-rules-after-normalization-then-save-the-svg.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG file, apply global CSS rules to all elements, and save the updated SVG.](load-an-svg-file-apply-global-css-rules-to-all-elements-and-save-the-updated-svg/load-an-svg-file-apply-global-css-rules-to-all-elements-and-save-the-updated-svg.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG file, apply global CSS then rewrite inline styles to presentation attributes, and save the SVG.](load-an-svg-file-apply-global-css-then-rewrite-inline-styles-to-presentati-54996/load-an-svg-file-apply-global-css-then-rewrite-inline-styles-to-presentati-54996.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG file, apply presentation attributes to all &lt;tspan&gt; elements, and save the SVG.](load-an-svg-file-apply-presentation-attributes-to-all-tspan-elements-and-s-55001/load-an-svg-file-apply-presentation-attributes-to-all-tspan-elements-and-s-55001.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG file, apply presentation attributes to both &lt;text&gt; and all &lt;tspan&gt; elements, and save the SVG.](load-an-svg-file-apply-presentation-attributes-to-both-text-and-all-tspan-54984/load-an-svg-file-apply-presentation-attributes-to-both-text-and-all-tspan-54984.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG file, apply presentation attributes to &lt;text&gt; elements only, and save the SVG.](load-an-svg-file-apply-presentation-attributes-to-text-elements-only-and-s-55000/load-an-svg-file-apply-presentation-attributes-to-text-elements-only-and-s-55000.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG file, change fill by rewriting inline styles, and save the modified SVG.](load-an-svg-file-change-fill-by-rewriting-inline-styles-and-save-the-modif-54989/load-an-svg-file-change-fill-by-rewriting-inline-styles-and-save-the-modif-54989.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG file, change the fill property of every shape via code, and save the SVG.](load-an-svg-file-change-the-fill-property-of-every-shape-via-code-and-save-54977/load-an-svg-file-change-the-fill-property-of-every-shape-via-code-and-save-54977.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG file, change the stroke width of path elements via code, and save the resulting SVG.](load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978/load-an-svg-file-change-the-stroke-width-of-path-elements-via-code-and-sav-54978.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.Style.SetProperty(…)` |
| [Load an SVG file, inject a &lt;style&gt; element with CSS rules, and save the updated SVG.](load-an-svg-file-inject-a-style-element-with-css-rules-and-save-the-updated-svg/load-an-svg-file-inject-a-style-element-with-css-rules-and-save-the-updated-svg.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG file, inspect inline style attributes to decide modification strategy, and save a CSV of elements and styles.](load-an-svg-file-inspect-inline-style-attributes-to-decide-modification-st-54991/load-an-svg-file-inspect-inline-style-attributes-to-decide-modification-st-54991.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.Style.SetProperty(…)` |
| [Load an SVG file, inspect style sources before making changes, and output a summary text file.](load-an-svg-file-inspect-style-sources-before-making-changes-and-output-a-54995/load-an-svg-file-inspect-style-sources-before-making-changes-and-output-a-54995.cs) | `document.QuerySelectorAll(…)` |
| [Load an SVG file, normalize its styling, and save the normalized SVG document.](load-an-svg-file-normalize-its-styling-and-save-the-normalized-svg-document/load-an-svg-file-normalize-its-styling-and-save-the-normalized-svg-document.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load an SVG file, normalize styling then rewrite inline styles to presentation attributes, and save the SVG.](load-an-svg-file-normalize-styling-then-rewrite-inline-styles-to-presentat-54987/load-an-svg-file-normalize-styling-then-rewrite-inline-styles-to-presentat-54987.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG file, remove all inline style attributes, and save the cleaned SVG document.](load-an-svg-file-remove-all-inline-style-attributes-and-save-the-cleaned-s-54976/load-an-svg-file-remove-all-inline-style-attributes-and-save-the-cleaned-s-54976.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG file, remove inline style attributes when necessary, and save the cleaned SVG.](load-an-svg-file-remove-inline-style-attributes-when-necessary-and-save-th-54990/load-an-svg-file-remove-inline-style-attributes-when-necessary-and-save-th-54990.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG file, replace inline styles with a centralized &lt;style&gt; element, and save the SVG.](load-an-svg-file-replace-inline-styles-with-a-centralized-style-element-an-54985/load-an-svg-file-replace-inline-styles-with-a-centralized-style-element-an-54985.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `document.CreateElementNS(…)` |
| [Load an SVG file, rewrite inline style attributes as presentation attributes, and save the modified SVG.](load-an-svg-file-rewrite-inline-style-attributes-as-presentation-attribute-54975/load-an-svg-file-rewrite-inline-style-attributes-as-presentation-attribute-54975.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load an SVG, remove conflicting inline fill declarations from selected shapes, assign a centralized fill rule, and save the cleaned SVG.](load-an-svg-remove-conflicting-inline-fill-declarations-from-selected-shap-54998/load-an-svg-remove-conflicting-inline-fill-declarations-from-selected-shap-54998.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, replace an obsolete style block with CSS rules changing circle fill to blue, and save SVG.](load-an-svg-replace-an-obsolete-style-block-with-css-rules-changing-circle-55019/load-an-svg-replace-an-obsolete-style-block-with-css-rules-changing-circle-55019.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, replace its style element with new CSS that changes stroke width, and save.](load-an-svg-replace-its-style-element-with-new-css-that-changes-stroke-wid-55016/load-an-svg-replace-its-style-element-with-new-css-that-changes-stroke-wid-55016.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, resolve a fill conflict by removing the selected element's inline fill declaration and applying a centralized CSS rule, then save SVG.](load-an-svg-resolve-a-fill-conflict-by-removing-the-selected-element-s-inl-54972/load-an-svg-resolve-a-fill-conflict-by-removing-the-selected-element-s-inl-54972.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, set presentation attribute opacity, add CSS rule for same property, save SVG.](load-an-svg-set-presentation-attribute-opacity-add-css-rule-for-same-prope-55036/load-an-svg-set-presentation-attribute-opacity-add-css-rule-for-same-prope-55036.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Programmatically modify SVG attributes via DOM methods, inspect changes, and save the resulting SVG.](programmatically-modify-svg-attributes-via-dom-methods-inspect-changes-and-55007/programmatically-modify-svg-attributes-via-dom-methods-inspect-changes-and-55007.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Remove all inline styles from an SVG, rely on CSS rules, and save the cleaned SVG.](remove-all-inline-styles-from-an-svg-rely-on-css-rules-and-save-the-cleaned-svg/remove-all-inline-styles-from-an-svg-rely-on-css-rules-and-save-the-cleaned-svg.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Remove inline style attributes from elements to allow CSS rules to take effect, then save SVG.](remove-inline-style-attributes-from-elements-to-allow-css-rules-to-take-ef-55010/remove-inline-style-attributes-from-elements-to-allow-css-rules-to-take-ef-55010.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Remove the existing style element, add a new one with updated rules, and save SVG.](remove-the-existing-style-element-add-a-new-one-with-updated-rules-and-save-svg/remove-the-existing-style-element-add-a-new-one-with-updated-rules-and-save-svg.cs) | `document.Save(…)`, `document.CreateElementNS(…)` |
| [Replace an existing &lt;style&gt; element with updated CSS rules, then save the modified SVG.](replace-an-existing-style-element-with-updated-css-rules-then-save-the-mod-55009/replace-an-existing-style-element-with-updated-css-rules-then-save-the-mod-55009.cs) | `document.Save(…)` |
| [Replace presentation attribute fill with CSS rule, then save SVG with the updated styling applied.](replace-presentation-attribute-fill-with-css-rule-then-save-svg-with-the-u-55028/replace-presentation-attribute-fill-with-css-rule-then-save-svg-with-the-u-55028.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Set base-level styling using presentation attributes like fill and stroke, and save the SVG.](set-base-level-styling-using-presentation-attributes-like-fill-and-stroke-55005/set-base-level-styling-using-presentation-attributes-like-fill-and-stroke-55005.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Set polygon fill to reference a predefined gradient ID via Builder API, then save SVG.](set-polygon-fill-to-reference-a-predefined-gradient-id-via-builder-api-the-54964/set-polygon-fill-to-reference-a-predefined-gradient-id-via-builder-api-the-54964.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Update line stroke attribute via Builder API, setting color #123456 and width 2, then save.](update-line-stroke-attribute-via-builder-api-setting-color-123456-and-widt-54940/update-line-stroke-attribute-via-builder-api-setting-color-123456-and-widt-54940.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Update path fill attribute via Builder API to reference predefined gradient, then save SVG.](update-path-fill-attribute-via-builder-api-to-reference-predefined-gradien-54939/update-path-fill-attribute-via-builder-api-to-reference-predefined-gradien-54939.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Update stroke-width attribute of a polyline element directly through Builder API to increase line thickness uniformly, then save.](update-stroke-width-attribute-of-a-polyline-element-directly-through-build-54957/update-stroke-width-attribute-of-a-polyline-element-directly-through-build-54957.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Use AddRule to add a rectangle selector defining stroke width and dash array properties, then save.](use-addrule-to-add-a-rectangle-selector-defining-stroke-width-and-dash-arr-54933/use-addrule-to-add-a-rectangle-selector-defining-stroke-width-and-dash-arr-54933.cs) | `new SVGDocument()`, `document.Save(…)` |
| [Use AddRule to create a selector for path elements that sets both fill-rule and clip-rule properties, then save.](use-addrule-to-create-a-selector-for-path-elements-that-sets-both-fill-rul-54945/use-addrule-to-create-a-selector-for-path-elements-that-sets-both-fill-rul-54945.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use AddRule to define a selector for polygons setting fill-opacity to 0.5 and stroke-dasharray to 5,5, then save.](use-addrule-to-define-a-selector-for-polygons-setting-fill-opacity-to-0-5-54954/use-addrule-to-define-a-selector-for-polygons-setting-fill-opacity-to-0-5-54954.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the SVG Builder API to add a style element with CSS rules and save the styled SVG.](use-the-svg-builder-api-to-add-a-style-element-with-css-rules-and-save-the-54684/use-the-svg-builder-api-to-add-a-style-element-with-css-rules-and-save-the-54684.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Applying a corporate style sheet to many SVG files
- Moving inline styles into CSS classes, or the reverse
- Embedding and switching fonts with @font-face

---

Updated 2026-12-07 · 78 examples · [↑ Root agents.md](../agents.md)
