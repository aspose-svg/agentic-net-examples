// Task: Load an SVG, read the InnerHTML of a <symbol> element, and export it to a separate SVG file; wrap
//       extracted content in a namespaced SVG root and copy required definitions so the output is a complete
//       SVG document.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Prepare a source SVG that contains a <symbol> element.
        // -----------------------------------------------------------------
        const string sourcePath = "symbol_source.svg";
        const string svgNamespace = "http://www.w3.org/2000/svg";

        string sourceSvg = $@"
<svg xmlns=""{svgNamespace}"" width=""200"" height=""200"">
    <defs>
        <linearGradient id=""grad1"" x1=""0%"" y1=""0%"" x2=""100%"" y2=""0%"">
            <stop offset=""0%"" style=""stop-color:#ff0;stop-opacity:1"" />
            <stop offset=""100%"" style=""stop-color:#f00;stop-opacity:1"" />
        </linearGradient>
    </defs>
    <symbol id=""mySymbol"" viewBox=""0 0 100 100"">
        <rect width=""100"" height=""100"" fill=""url(#grad1)"" />
    </symbol>
</svg>";

        // Write the SVG markup to a file in the working directory.
        File.WriteAllText(sourcePath, sourceSvg);

        // -----------------------------------------------------------------
        // 2. Load the source SVG and locate the <symbol> element.
        // -----------------------------------------------------------------
        using (SVGDocument srcDoc = new SVGDocument(sourcePath))
        {
            Element symbol = srcDoc.QuerySelector("symbol");
            if (symbol == null)
            {
                Console.WriteLine("No <symbol> element found in the source SVG.");
                return;
            }

            // -----------------------------------------------------------------
            // 3. Extract the inner markup of the symbol.
            // -----------------------------------------------------------------
            string symbolContent = symbol.InnerHTML;

            // -----------------------------------------------------------------
            // 4. Copy the <defs> element (if present) to preserve definitions.
            // -----------------------------------------------------------------
            Element defs = srcDoc.QuerySelector("defs");
            string defsContent = defs != null ? defs.OuterHTML : string.Empty;

            // -----------------------------------------------------------------
            // 5. Preserve optional width/height attributes from the original root.
            // -----------------------------------------------------------------
            SVGSVGElement srcRoot = srcDoc.RootElement;
            string width = srcRoot.GetAttribute("width");
            string height = srcRoot.GetAttribute("height");

            // -----------------------------------------------------------------
            // 6. Build a complete SVG document string that wraps the extracted content.
            // -----------------------------------------------------------------
            string newSvg = $"<svg xmlns=\"{svgNamespace}\"";
            if (!string.IsNullOrEmpty(width)) newSvg += $" width=\"{width}\"";
            if (!string.IsNullOrEmpty(height)) newSvg += $" height=\"{height}\"";
            newSvg += $">{defsContent}{symbolContent}</svg>";

            // -----------------------------------------------------------------
            // 7. Create a new SVGDocument from the generated markup and save it.
            // -----------------------------------------------------------------
            using (SVGDocument outDoc = new SVGDocument(newSvg, "."))
            {
                const string outputPath = "symbol_extracted.svg";
                outDoc.Save(outputPath);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
