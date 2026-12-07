---
category: optimization
display_name: Optimization
language: csharp
framework: net10.0
package: Aspose.SVG
version: 26.9.0
examples: 31
generated: 2026-12-07
parent: ../agents.md
---

# Optimization

> Compiler-validated C# examples for [Aspose.SVG for .NET](https://products.aspose.com/svg/net/) — **Optimization**: reducing SVG size with SVGOptimizer (path precision, collapsing groups, removing metadata).

## Persona

You are a C# developer working with Aspose.SVG for .NET in the **Optimization** category. You write small, complete console programs that do exactly what the task says and save their results to files.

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

The most common workflow in this category: **Load → optimize → Save**.

## Namespaces Used

| Namespace | Examples | Purpose |
|-----------|----------|---------|
| `Aspose.Svg` | 31 | SVGDocument and the SVG element types |
| `System` | 31 | Console, Math, exceptions |
| `Aspose.Svg.Toolkit.Optimizers` | 30 | SVGOptimizer and its options |
| `Aspose.Svg.Dom` | 1 | DOM nodes, elements and attributes |
| `System.Collections.Generic` | 1 | List, Dictionary |
| `System.IO` | 1 | files, streams and paths |
| `System.Text.RegularExpressions` | 1 | supporting types |

## Key API Surface

| API | Example |
|-----|---------|
| `new SVGDocument("input.svg")` | [Load SVG, disable CollapseGroups while keeping other defaults, call Optimize(), and produce an SVG without group merging; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-disable-collapsegroups-while-keeping-other-defaults-call-optimize-55522/load-svg-disable-collapsegroups-while-keeping-other-defaults-call-optimize-55522.cs) |
| `document.Save(…)` | [Load an SVG file, set PathOptimizationOptions.FloatPrecision to 2, enable CollapseGroups, call Optimize(), and save the result; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-an-svg-file-set-pathoptimizationoptions-floatprecision-to-2-enable-co-55497/load-an-svg-file-set-pathoptimizationoptions-floatprecision-to-2-enable-co-55497.cs) |
| `SVGOptimizer.Optimize(…)` | [Load an SVG file, set PathOptimizationOptions.FloatPrecision to 2, enable CollapseGroups, call Optimize(), and save the result; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-an-svg-file-set-pathoptimizationoptions-floatprecision-to-2-enable-co-55497/load-an-svg-file-set-pathoptimizationoptions-floatprecision-to-2-enable-co-55497.cs) |
| `document.QuerySelectorAll(…)` | [Remove all unused definitions from an SVG DOM, then save the cleaned SVG file.](remove-all-unused-definitions-from-an-svg-dom-then-save-the-cleaned-svg-file/remove-all-unused-definitions-from-an-svg-dom-then-save-the-cleaned-svg-file.cs) |

## Examples

| Task | Key APIs |
|------|----------|
| [Load an SVG document, enable RemoveDescriptions and RemoveEmptyAttributes, run Optimize(), then write the optimized SVG to disk; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-an-svg-document-enable-removedescriptions-and-removeemptyattributes-r-55498/load-an-svg-document-enable-removedescriptions-and-removeemptyattributes-r-55498.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load an SVG file, set PathOptimizationOptions.FloatPrecision to 2, enable CollapseGroups, call Optimize(), and save the result; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-an-svg-file-set-pathoptimizationoptions-floatprecision-to-2-enable-co-55497/load-an-svg-file-set-pathoptimizationoptions-floatprecision-to-2-enable-co-55497.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, disable CollapseGroups while keeping other defaults, call Optimize(), and produce an SVG without group merging; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-disable-collapsegroups-while-keeping-other-defaults-call-optimize-55522/load-svg-disable-collapsegroups-while-keeping-other-defaults-call-optimize-55522.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, disable RemoveEmptyAttributes while keeping other defaults, call Optimize(), and store the partially optimized SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-disable-removeemptyattributes-while-keeping-other-defaults-call-o-55507/load-svg-disable-removeemptyattributes-while-keeping-other-defaults-call-o-55507.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, enable CleanListOfValues, enable RemoveEmptyAttributes, Optimize(), and store the SVG with rounded attribute values; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-enable-cleanlistofvalues-enable-removeemptyattributes-optimize-an-55525/load-svg-enable-cleanlistofvalues-enable-removeemptyattributes-optimize-an-55525.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, enable CleanListOfValues to round numeric values, call Optimize(), and output the cleaned SVG file; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-enable-cleanlistofvalues-to-round-numeric-values-call-optimize-an-55501/load-svg-enable-cleanlistofvalues-to-round-numeric-values-call-optimize-an-55501.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, enable CleanListOfValues to round values, enable RemoveEmptyAttributes, Optimize(), and save cleaned SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-enable-cleanlistofvalues-to-round-values-enable-removeemptyattrib-55513/load-svg-enable-cleanlistofvalues-to-round-values-enable-removeemptyattrib-55513.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, enable RemoveDescriptions, RemoveEmptyAttributes, RemoveEmptyContainers, and RemoveEmptyText, then Optimize() and save minimal SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-enable-removedescriptions-removeemptyattributes-removeemptycontai-55504/load-svg-enable-removedescriptions-removeemptyattributes-removeemptycontai-55504.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, enable RemoveDescriptions, RemoveEmptyAttributes, RemoveEmptyContainers, RemoveEmptyText, and CollapseGroups, then Optimize() and save fully optimized SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-enable-removedescriptions-removeemptyattributes-removeemptycontai-55516/load-svg-enable-removedescriptions-removeemptyattributes-removeemptycontai-55516.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, set PathOptimizationOptions.FloatPrecision to 2, remove empty nodes, Optimize(), then write the compact SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-set-pathoptimizationoptions-floatprecision-to-2-remove-empty-node-55519/load-svg-set-pathoptimizationoptions-floatprecision-to-2-remove-empty-node-55519.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Load SVG, set PathOptimizationOptions.FloatPrecision to 4, enable RemoveEmptyContainers, Optimize(), and write the high‑precision SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](load-svg-set-pathoptimizationoptions-floatprecision-to-4-enable-removeempt-55510/load-svg-set-pathoptimizationoptions-floatprecision-to-4-enable-removeempt-55510.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open an SVG file, activate RemoveEmptyContainers and RemoveEmptyText, execute Optimize(), and store the resulting SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](open-an-svg-file-activate-removeemptycontainers-and-removeemptytext-execut-55499/open-an-svg-file-activate-removeemptycontainers-and-removeemptytext-execut-55499.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG, apply PathOptimizationOptions.ApplyTransforms, enable CollapseGroups, Optimize(), and save the transformed and collapsed SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](open-svg-apply-pathoptimizationoptions-applytransforms-enable-collapsegrou-55520/open-svg-apply-pathoptimizationoptions-applytransforms-enable-collapsegrou-55520.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG, configure both Path Optimization Options and SVG Optimization Options, run Optimize(), and save the result; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file; set PathOptimizationOptions.FloatPrecision to 3.](open-svg-configure-both-path-optimization-options-and-svg-optimization-opt-55526/open-svg-configure-both-path-optimization-options-and-svg-optimization-opt-55526.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG, configure Path Optimization Options, run Optimize(), and output an SVG with simplified paths; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file; set PathOptimizationOptions.FloatPrecision to 3.](open-svg-configure-path-optimization-options-run-optimize-and-output-an-sv-55517/open-svg-configure-path-optimization-options-run-optimize-and-output-an-sv-55517.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG, disable other cleanup options and enable RemoveDescriptions, run Optimize(), and save the SVG with removed editor descriptions or empty description nodes; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](open-svg-disable-other-cleanup-options-and-enable-removedescriptions-run-o-55508/open-svg-disable-other-cleanup-options-and-enable-removedescriptions-run-o-55508.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG, enable CollapseGroups and RemoveEmptyText, run Optimize(), then save the streamlined SVG document; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](open-svg-enable-collapsegroups-and-removeemptytext-run-optimize-then-save-55511/open-svg-enable-collapsegroups-and-removeemptytext-run-optimize-then-save-55511.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG, enable RemoveEmptyText, apply PathOptimizationOptions.ApplyTransforms, Optimize(), then save the SVG with trimmed text nodes; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](open-svg-enable-removeemptytext-apply-pathoptimizationoptions-applytransfo-55523/open-svg-enable-removeemptytext-apply-pathoptimizationoptions-applytransfo-55523.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG file, set PathOptimizationOptions.FloatPrecision to 1, apply PathOptimizationOptions.ApplyTransforms, run Optimize(), and save the result; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](open-svg-file-set-pathoptimizationoptions-floatprecision-to-1-apply-pathop-55505/open-svg-file-set-pathoptimizationoptions-floatprecision-to-1-apply-pathop-55505.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG, set PathOptimizationOptions.FloatPrecision to 0, collapse groups, Optimize(), and produce a highly compressed SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](open-svg-set-pathoptimizationoptions-floatprecision-to-0-collapse-groups-o-55514/open-svg-set-pathoptimizationoptions-floatprecision-to-0-collapse-groups-o-55514.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Open SVG, set PathOptimizationOptions.FloatPrecision to 3, enable path compression heuristics, run Optimize(), and write the optimized file; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](open-svg-set-pathoptimizationoptions-floatprecision-to-3-enable-path-compr-55502/open-svg-set-pathoptimizationoptions-floatprecision-to-3-enable-path-compr-55502.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read an SVG, apply the PathOptimizationOptions.ApplyTransforms operation to paths, then call Optimize() and save the transformed SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-an-svg-apply-the-pathoptimizationoptions-applytransforms-operation-to-55500/read-an-svg-apply-the-pathoptimizationoptions-applytransforms-operation-to-55500.cs) | `new SVGDocument("input.svg")`, `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read SVG, apply path compression heuristics via Optimize(), and output a smaller SVG file; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-svg-apply-path-compression-heuristics-via-optimize-and-output-a-small-55512/read-svg-apply-path-compression-heuristics-via-optimize-and-output-a-small-55512.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read SVG, apply PathOptimizationOptions.ApplyTransforms, then enable CleanListOfValues, Optimize(), and output the refined SVG file; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-svg-apply-pathoptimizationoptions-applytransforms-then-enable-cleanli-55509/read-svg-apply-pathoptimizationoptions-applytransforms-then-enable-cleanli-55509.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read SVG, enable CleanListOfValues for three‑decimal rounding, enable CollapseGroups, Optimize(), then write optimized SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-svg-enable-cleanlistofvalues-for-three-decimal-rounding-enable-collap-55506/read-svg-enable-cleanlistofvalues-for-three-decimal-rounding-enable-collap-55506.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read SVG, enable CleanListOfValues for three‑decimal rounding, enable RemoveEmptyContainers, Optimize(), and output refined SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-svg-enable-cleanlistofvalues-for-three-decimal-rounding-enable-remove-55521/read-svg-enable-cleanlistofvalues-for-three-decimal-rounding-enable-remove-55521.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read SVG, enable CollapseGroups, remove unused elements, call Optimize(), and save the compacted SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-svg-enable-collapsegroups-remove-unused-elements-call-optimize-and-sa-55503/read-svg-enable-collapsegroups-remove-unused-elements-call-optimize-and-sa-55503.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read SVG, enable RemoveDescriptions, enable CleanListOfValues, Optimize(), and store the metadata‑reduced final SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-svg-enable-removedescriptions-enable-cleanlistofvalues-optimize-and-s-55518/read-svg-enable-removedescriptions-enable-cleanlistofvalues-optimize-and-s-55518.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read SVG, enable RemoveEmptyContainers and RemoveEmptyText, apply PathOptimizationOptions.ApplyTransforms, Optimize(), then write optimized SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-svg-enable-removeemptycontainers-and-removeemptytext-apply-pathoptimi-55515/read-svg-enable-removeemptycontainers-and-removeemptytext-apply-pathoptimi-55515.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Read SVG, set PathOptimizationOptions.FloatPrecision to 5, enable RemoveDescriptions, RemoveEmptyAttributes, RemoveEmptyContainers, RemoveEmptyText, Optimize(), and write highly optimized SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.](read-svg-set-pathoptimizationoptions-floatprecision-to-5-enable-removedesc-55524/read-svg-set-pathoptimizationoptions-floatprecision-to-5-enable-removedesc-55524.cs) | `document.Save(…)`, `SVGOptimizer.Optimize(…)` |
| [Remove all unused definitions from an SVG DOM, then save the cleaned SVG file.](remove-all-unused-definitions-from-an-svg-dom-then-save-the-cleaned-svg-file/remove-all-unused-definitions-from-an-svg-dom-then-save-the-cleaned-svg-file.cs) | `document.Save(…)`, `document.QuerySelectorAll(…)` |

## Testing Guide

Every example here passed SvgForge's checks: `dotnet build`, `dotnet run` (exit code 0, no exception), and a check of each output file (valid SVG / PNG / PDF …, the elements and attributes the task asks for, rendered content inside the canvas).

## Real-World Use Cases

- Shrinking SVG assets for faster web pages
- Cleaning exported artwork before publishing
- Normalizing SVG files in a build pipeline

---

Updated 2026-12-07 · 31 examples · [↑ Root agents.md](../agents.md)
