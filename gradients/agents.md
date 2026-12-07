---
category: gradients
display_name: Gradients
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 51
generated: 2026-12-07
parent: ../agents.md
---

# Gradients

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Gradients**: creating and editing linear and radial gradients.

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Gradients** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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
| `Aspose.Svg` | 51 | SVGDocument and the SVG element types |
| `System` | 51 | Console, Math, exceptions |
| `Aspose.Svg.Dom` | 38 | DOM nodes, elements and attributes |
| `System.IO` | 24 | files, streams and paths |
| `System.Collections.Generic` | 3 | List, Dictionary |
| `Aspose.Svg.Builder` | 3 | fluent SVG Builder API |
| `System.Drawing` | 3 | Color for the builder API |
| `System.Linq` | 1 | LINQ queries |
| `Aspose.Svg.Drawing` | 1 | Aspose.SVG drawing types |
| `Aspose.Svg.Collections` | 1 | DOM collections |

## Common Mistakes

Verified corrections learned while generating this category:

### Do not assign a double value to SVGLength.BaseVal.Value; use a float or cast to float.

❌ Wrong:
```csharp
circle.Cx.BaseVal.Value = cx; // cx is double
```

✅ Right:
```csharp
circle.Cx.BaseVal.Value = (float)cx; // or declare cx as float
```

### When passing numeric literals to methods that set SVGLength values, use float literals (suffix f) to match the expected float type.

❌ Wrong:
```csharp
AddCircle(120, 120, 80);
```

✅ Right:
```csharp
AddCircle(120f, 120f, 80f);
```

### Elements retrieved from a NodeList are of type Node; cast them to Element before assigning to an Element variable.

❌ Wrong:
```csharp
Element middleStop = stops[1];
```

✅ Right:
```csharp
Element middleStop = (Element)stops[1];
```

### When assigning numeric values to SVG length properties (e.g., Cx, Cy) via the BaseVal.Value member, explicitly cast or convert the value to `float` because the `Value` property is of type `float`, not `double`.

❌ Wrong:
```csharp
radialGradient.Cx.BaseVal.Value = centreX;
```

✅ Right:
```csharp
radialGradient.Cx.BaseVal.Value = (float)centreX;
```

### When iterating over the result of QuerySelectorAll, use the Length property of the returned NodeList instead of a non‑existent Count property.

❌ Wrong:
```csharp
if (stops.Count < 2)
```

✅ Right:
```csharp
if (stops.Length < 2)
```

### Prefer setting length attributes via ValueAsString (string representation) to avoid type‑mismatch and to support unit specifications such as percentages.

❌ Wrong:
```csharp
radial.Fx.BaseVal.Value = 0.25; // or using a double
```

✅ Right:
```csharp
radial.Fx.BaseVal.ValueAsString = "25%";
```

### When specifying a color for a gradient stop, pass a System.Drawing.Color value, not a string.

❌ Wrong:
```csharp
.StopColor("red")
```

✅ Right:
```csharp
.StopColor(Color.Red)
```

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load an SVG, edit linearGradient stop-color values to replace the first stop with hexadecimal #FF0000, then save.](load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108/load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108.cs) |
| `new SVGDocument()` | [Update stop-color attribute of a gradient stop directly via Builder API to change gradient hue, then save.](update-stop-color-attribute-of-a-gradient-stop-directly-via-builder-api-to-54948/update-stop-color-attribute-of-a-gradient-stop-directly-via-builder-api-to-54948.cs) |
| `document.Save(…)` | [Load an SVG, edit linearGradient stop-color values to replace the first stop with hexadecimal #FF0000, then save.](load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108/load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108.cs) |
| `new SVGSVGElementBuilder()` | [Update stop-color attribute of a gradient stop directly via Builder API to change gradient hue, then save.](update-stop-color-attribute-of-a-gradient-stop-directly-via-builder-api-to-54948/update-stop-color-attribute-of-a-gradient-stop-directly-via-builder-api-to-54948.cs) |
| `document.QuerySelectorAll(…)` | [Load an SVG, edit linearGradient stop-color values to replace the first stop with hexadecimal #FF0000, then save.](load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108/load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108.cs) |
| `document.CreateElementNS(…)` | [Load layout.svg, insert stop element into radial gradient #rgNew with offset 0 and stop-color #ABCDEF via SetAttribute, save layout_step1.svg.](load-layout-svg-insert-stop-element-into-radial-gradient-rgnew-with-offset-55233/load-layout-svg-insert-stop-element-into-radial-gradient-rgnew-with-offset-55233.cs) |
| `element.SetAttribute(…)` | [Load an SVG, edit linearGradient stop-color values to replace the first stop with hexadecimal #FF0000, then save.](load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108/load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Add gradientTransform to linearGradient to scale it, affecting rectangle fill, then save SVG.](add-gradienttransform-to-lineargradient-to-scale-it-affecting-rectangle-fi-54970/add-gradienttransform-to-lineargradient-to-scale-it-affecting-rectangle-fi-54970.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Adjust radialGradient fy attribute to move focal point vertically for subtle shading, then save SVG.](adjust-radialgradient-fy-attribute-to-move-focal-point-vertically-for-subt-54963/adjust-radialgradient-fy-attribute-to-move-focal-point-vertically-for-subt-54963.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Create a linearGradient with multiple stop-color stops, reference it in several shapes, then save SVG.](create-a-lineargradient-with-multiple-stop-color-stops-reference-it-in-sev-54942/create-a-lineargradient-with-multiple-stop-color-stops-reference-it-in-sev-54942.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a radialGradient with focal point offset, apply to multiple circles, then save SVG.](create-a-radialgradient-with-focal-point-offset-apply-to-multiple-circles-54950/create-a-radialgradient-with-focal-point-offset-apply-to-multiple-circles-54950.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Create a radialGradient with large radius, apply to multiple path strokes, then save SVG.](create-a-radialgradient-with-large-radius-apply-to-multiple-path-strokes-t-54965/create-a-radialgradient-with-large-radius-apply-to-multiple-path-strokes-t-54965.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Define a linearGradient with multiple stops, reference it in shape fills, then save SVG.](define-a-lineargradient-with-multiple-stops-reference-it-in-shape-fills-th-54959/define-a-lineargradient-with-multiple-stops-reference-it-in-shape-fills-th-54959.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Edit a linearGradient definition to transition from red to yellow and assign it as rectangle fill, then save.](edit-a-lineargradient-definition-to-transition-from-red-to-yellow-and-assi-54937/edit-a-lineargradient-definition-to-transition-from-red-to-yellow-and-assi-54937.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Edit a linearGradient to set its xlink:href attribute referencing another gradient, creating a gradient inheritance chain, then save.](edit-a-lineargradient-to-set-its-xlink-href-attribute-referencing-another-54962/edit-a-lineargradient-to-set-its-xlink-href-attribute-referencing-another-54962.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Edit a radialGradient to create a green-to-transparent fade and apply it to ellipse stroke, then save.](edit-a-radialgradient-to-create-a-green-to-transparent-fade-and-apply-it-t-54938/edit-a-radialgradient-to-create-a-green-to-transparent-fade-and-apply-it-t-54938.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Edit linearGradient to add gradientUnits attribute set to userSpaceOnUse for precise coordinate control, then save.](edit-lineargradient-to-add-gradientunits-attribute-set-to-userspaceonuse-f-54955/edit-lineargradient-to-add-gradientunits-attribute-set-to-userspaceonuse-f-54955.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Edit linearGradient to add stops at 0%, 50% and 100% for smooth transition, then save SVG.](edit-lineargradient-to-add-stops-at-0-50-and-100-for-smooth-transition-the-54946/edit-lineargradient-to-add-stops-at-0-50-and-100-for-smooth-transition-the-54946.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, apply linearGradient fill with stop colors #FF0000 and #0000FF to new rectangle, then save.](load-an-svg-apply-lineargradient-fill-with-stop-colors-ff0000-and-0000ff-t-55127/load-an-svg-apply-lineargradient-fill-with-stop-colors-ff0000-and-0000ff-t-55127.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load an SVG, apply radialGradient fill with stops HSLA 0,100%,50%,1 and #00FF00 to new circle, then save.](load-an-svg-apply-radialgradient-fill-with-stops-hsla-0-100-50-1-and-00ff0-55128/load-an-svg-apply-radialgradient-fill-with-stops-hsla-0-100-50-1-and-00ff0-55128.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, edit linearGradient stop-color values to change the last stop to HSLA 120,100%,50%,0.8, then save.](load-an-svg-edit-lineargradient-stop-color-values-to-change-the-last-stop-55109/load-an-svg-edit-lineargradient-stop-color-values-to-change-the-last-stop-55109.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, edit linearGradient stop-color values to replace the first stop with hexadecimal #FF0000, then save.](load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108/load-an-svg-edit-lineargradient-stop-color-values-to-replace-the-first-sto-55108.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load an SVG, edit radialGradient stop-color values to update the middle stop to hexadecimal #00FFFF, then save.](load-an-svg-edit-radialgradient-stop-color-values-to-update-the-middle-sto-55110/load-an-svg-edit-radialgradient-stop-color-values-to-update-the-middle-sto-55110.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `document.CreateElementNS(…)` |
| [Load an SVG, replace gradient stop-color #FFAA00 with hexadecimal #00AAFF throughout the file, then save.](load-an-svg-replace-gradient-stop-color-ffaa00-with-hexadecimal-00aaff-thr-55113/load-an-svg-replace-gradient-stop-color-ffaa00-with-hexadecimal-00aaff-thr-55113.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load artwork.svg, add radial gradient #rgNew with cx="30%" cy="30%" r="20%" via SetAttribute, save artwork_radial.svg; create stop children at offsets 0 and 1, give them different colors, and reference the gradient from a visible shape's fill before saving.](load-artwork-svg-add-radial-gradient-rgnew-with-cx-30-cy-30-r-20-via-setat-55242/load-artwork-svg-add-radial-gradient-rgnew-with-cx-30-cy-30-r-20-via-setat-55242.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load design_step1.svg, add second stop to linear gradient #lgMulti with offset 0.5 and color #777777 using SetAttribute, save design_step2.svg.](load-design-step1-svg-add-second-stop-to-linear-gradient-lgmulti-with-offs-55247/load-design-step1-svg-add-second-stop-to-linear-gradient-lgmulti-with-offs-55247.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load design_step2.svg, add third stop to linear gradient #lgMulti offset 1 color #FFFFFF via SetAttribute, save design_multi.svg.](load-design-step2-svg-add-third-stop-to-linear-gradient-lgmulti-offset-1-c-55248/load-design-step2-svg-add-third-stop-to-linear-gradient-lgmulti-offset-1-c-55248.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load design.svg, create linear gradient #lgMulti and set first stop offset 0 color #111111 via SetAttribute, save design_step1.svg; create stop children at offsets 0 and 1, give them different colors, and reference the gradient from a visible shape's fill before saving.](load-design-svg-create-linear-gradient-lgmulti-and-set-first-stop-offset-0-55246/load-design-svg-create-linear-gradient-lgmulti-and-set-first-stop-offset-0-55246.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load diagram.svg, create new linearGradient element with id newLinear, append to &lt;defs&gt; using AppendChild, save newdefs.svg; create stop children at offsets 0 and 1, give them different colors, and reference the gradient from a visible shape's fill before saving.](load-diagram-svg-create-new-lineargradient-element-with-id-newlinear-appen-55230/load-diagram-svg-create-new-lineargradient-element-with-id-newlinear-appen-55230.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load diagram.svg, find radial gradient rgA, select its first stop child, set stop-color to #00AAFF, and save updated.svg.](load-diagram-svg-find-radial-gradient-rga-select-its-first-stop-child-set-55227/load-diagram-svg-find-radial-gradient-rga-select-its-first-stop-child-set-55227.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load diagram.svg, set linear gradient #lgNew attributes x1="10%" y1="10%" x2="90%" y2="90%" via SetAttribute, save diagram_attrs.svg.](load-diagram-svg-set-linear-gradient-lgnew-attributes-x1-10-y1-10-x2-90-y2-55243/load-diagram-svg-set-linear-gradient-lgnew-attributes-x1-10-y1-10-x2-90-y2-55243.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Load input.svg, find linear gradient lg1, select its first stop child, set stop-color to #FF5733, and save edited.svg.](load-input-svg-find-linear-gradient-lg1-select-its-first-stop-child-set-st-55226/load-input-svg-find-linear-gradient-lg1-select-its-first-stop-child-set-st-55226.cs) | `new SVGDocument("input.svg")`, `new SVGDocument()`, `document.Save(…)` |
| [Load layout_step1.svg, add second stop to radial gradient #rgNew with offset 1 and stop-color #FEDCBA using SetAttribute, save layout_final.svg.](load-layout-step1-svg-add-second-stop-to-radial-gradient-rgnew-with-offset-55234/load-layout-step1-svg-add-second-stop-to-radial-gradient-rgnew-with-offset-55234.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load layout.svg, insert stop element into radial gradient #rgNew with offset 0 and stop-color #ABCDEF via SetAttribute, save layout_step1.svg.](load-layout-svg-insert-stop-element-into-radial-gradient-rgnew-with-offset-55233/load-layout-svg-insert-stop-element-into-radial-gradient-rgnew-with-offset-55233.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load map_step1.svg, add second stop to linear gradient #lgNew with color #222222 offset 1 using SetAttribute, save map_with_gradient.svg.](load-map-step1-svg-add-second-stop-to-linear-gradient-lgnew-with-color-222-55238/load-map-step1-svg-add-second-stop-to-linear-gradient-lgnew-with-color-222-55238.cs) | `new SVGDocument()`, `document.Save(…)`, `document.CreateElementNS(…)` |
| [Load map.svg, create linear gradient #lgNew with first stop color #111111 offset 0 via SetAttribute, save map_step1.svg; create stop children at offsets 0 and 1, give them different colors, and reference the gradient from a visible shape's fill before saving.](load-map-svg-create-linear-gradient-lgnew-with-first-stop-color-111111-off-55237/load-map-svg-create-linear-gradient-lgnew-with-first-stop-color-111111-off-55237.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load scene.svg, create linear gradient lgCopy with stop children at offsets 0 and 1 colored #CCCCCC and #FFFFFF, assign it to a rectangle's fill, and save SVG.](load-scene-svg-create-linear-gradient-lgcopy-with-stop-children-at-offsets-55241/load-scene-svg-create-linear-gradient-lgcopy-with-stop-children-at-offsets-55241.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace a specific stop-color in a gradient using GetAttribute and SetAttribute, then save.](load-svg-replace-a-specific-stop-color-in-a-gradient-using-getattribute-an-55185/load-svg-replace-a-specific-stop-color-in-a-gradient-using-getattribute-an-55185.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace gradient stop-color values matching a given color via GetAttribute and SetAttribute, then save.](load-svg-replace-gradient-stop-color-values-matching-a-given-color-via-get-55165/load-svg-replace-gradient-stop-color-values-matching-a-given-color-via-get-55165.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Load SVG, replace gradient stop colors using the Color class to convert formats, then save.](load-svg-replace-gradient-stop-colors-using-the-color-class-to-convert-for-55184/load-svg-replace-gradient-stop-colors-using-the-color-class-to-convert-for-55184.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Load SVG, replace multiple gradient stop colors by iterating with QuerySelectorAll and SetAttribute, then save.](load-svg-replace-multiple-gradient-stop-colors-by-iterating-with-querysele-55186/load-svg-replace-multiple-gradient-stop-colors-by-iterating-with-querysele-55186.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Modify radialGradient cx and cy attributes to center it within a rectangle, then save SVG.](modify-radialgradient-cx-and-cy-attributes-to-center-it-within-a-rectangle-54956/modify-radialgradient-cx-and-cy-attributes-to-center-it-within-a-rectangle-54956.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Open artwork.svg, select linear gradient #gradientX via QuerySelector, modify first stop offset to 0.25 with SetAttribute, save result.svg.](open-artwork-svg-select-linear-gradient-gradientx-via-queryselector-modify-55228/open-artwork-svg-select-linear-gradient-gradientx-via-queryselector-modify-55228.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `element.SetAttribute(…)` |
| [Open design.svg, add stop child to gradient #lg2 with offset 0.5 and stop-color #123456 using SetAttribute, save design_updated.svg.](open-design-svg-add-stop-child-to-gradient-lg2-with-offset-0-5-and-stop-co-55232/open-design-svg-add-stop-child-to-gradient-lg2-with-offset-0-5-and-stop-co-55232.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Open layout.svg, modify second stop color in linear gradient #lg1 to #00AABB via SetAttribute, save layout_stop2.svg.](open-layout-svg-modify-second-stop-color-in-linear-gradient-lg1-to-00aabb-55245/open-layout-svg-modify-second-stop-color-in-linear-gradient-lg1-to-00aabb-55245.cs) | `new SVGDocument()`, `document.Save(…)`, `document.QuerySelectorAll(…)` |
| [Open vector.svg, edit stop colors of linear gradient, save modified SVG as vector_mod.svg.](open-vector-svg-edit-stop-colors-of-linear-gradient-save-modified-svg-as-v-55255/open-vector-svg-edit-stop-colors-of-linear-gradient-save-modified-svg-as-v-55255.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Open vector.svg, modify radial gradient #rg3 stop offsets to 0.2 and 0.8 using SetAttribute, save vector_offsets.svg.](open-vector-svg-modify-radial-gradient-rg3-stop-offsets-to-0-2-and-0-8-usi-55240/open-vector-svg-modify-radial-gradient-rg3-stop-offsets-to-0-2-and-0-8-usi-55240.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Open vector.svg, set linear gradient #lg3 attributes x1="0%" y1="0%" x2="100%" y2="0%" via SetAttribute, save vector_attrs.svg.](open-vector-svg-set-linear-gradient-lg3-attributes-x1-0-y1-0-x2-100-y2-0-v-55235/open-vector-svg-set-linear-gradient-lg3-attributes-x1-0-y1-0-x2-100-y2-0-v-55235.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Read chart.svg, edit linear gradient #lg5 stop colors to #FF0000 and #00FF00 respectively via SetAttribute, save chart_colors.svg.](read-chart-svg-edit-linear-gradient-lg5-stop-colors-to-ff0000-and-00ff00-r-55239/read-chart-svg-edit-linear-gradient-lg5-stop-colors-to-ff0000-and-00ff00-r-55239.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Read illustration.svg, add radialGradient element id radialNew inside &lt;defs&gt; via AppendChild, save radial_added.svg; create stop children at offsets 0 and 1, give them different colors, and reference the gradient from a visible shape's fill before saving.](read-illustration-svg-add-radialgradient-element-id-radialnew-inside-defs-55231/read-illustration-svg-add-radialgradient-element-id-radialnew-inside-defs-55231.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Read map.svg, change stop-color of first stop in radial gradient #rg1 to #FFAA00 using SetAttribute, save map_stop1.svg.](read-map-svg-change-stop-color-of-first-stop-in-radial-gradient-rg1-to-ffa-55244/read-map-svg-change-stop-color-of-first-stop-in-radial-gradient-rg1-to-ffa-55244.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Read scene.svg, modify radial gradient #rg2 attributes cx="50%" cy="50%" r="40%" using SetAttribute, save scene_modified.svg.](read-scene-svg-modify-radial-gradient-rg2-attributes-cx-50-cy-50-r-40-usin-55236/read-scene-svg-modify-radial-gradient-rg2-attributes-cx-50-cy-50-r-40-usin-55236.cs) | `document.Save(…)`, `element.SetAttribute(…)` |
| [Read scene.svg, query radial gradient #radial1, update second stop offset to 0.75 using SetAttribute, write modified.svg.](read-scene-svg-query-radial-gradient-radial1-update-second-stop-offset-to-55229/read-scene-svg-query-radial-gradient-radial1-update-second-stop-offset-to-55229.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)`, `element.SetAttribute(…)` |
| [Set gradientTransform on radialGradient to rotate it for dynamic effect on a star, then save SVG.](set-gradienttransform-on-radialgradient-to-rotate-it-for-dynamic-effect-on-54947/set-gradienttransform-on-radialgradient-to-rotate-it-for-dynamic-effect-on-54947.cs) | `document.Save(…)`, `document.CreateElementNS(…)`, `element.SetAttribute(…)` |
| [Set radialGradient spreadMethod to pad to prevent repeat beyond radius, then save SVG.](set-radialgradient-spreadmethod-to-pad-to-prevent-repeat-beyond-radius-the-54971/set-radialgradient-spreadmethod-to-pad-to-prevent-repeat-beyond-radius-the-54971.cs) | `new SVGDocument("input.svg")`, `document.Save(…)` |
| [Update stop-color attribute of a gradient stop directly via Builder API to change gradient hue, then save.](update-stop-color-attribute-of-a-gradient-stop-directly-via-builder-api-to-54948/update-stop-color-attribute-of-a-gradient-stop-directly-via-builder-api-to-54948.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the SVG Builder API to create a circle with a radial gradient fill and save as builder_circle.svg.](use-the-svg-builder-api-to-create-a-circle-with-a-radial-gradient-fill-and-54677/use-the-svg-builder-api-to-create-a-circle-with-a-radial-gradient-fill-and-54677.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |
| [Use the SVG Builder API to define a linear gradient and apply it to a rectangle, then save.](use-the-svg-builder-api-to-define-a-linear-gradient-and-apply-it-to-a-rect-54682/use-the-svg-builder-api-to-define-a-linear-gradient-and-apply-it-to-a-rect-54682.cs) | `new SVGDocument()`, `document.Save(…)`, `new SVGSVGElementBuilder()` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Styling buttons, backgrounds and charts with gradient fills
- Adjusting gradient stops and geometry in existing artwork
- Generating gradient swatches programmatically

---

Updated 2026-12-07 · 51 examples · [↑ Root agents.md](../agents.md)
