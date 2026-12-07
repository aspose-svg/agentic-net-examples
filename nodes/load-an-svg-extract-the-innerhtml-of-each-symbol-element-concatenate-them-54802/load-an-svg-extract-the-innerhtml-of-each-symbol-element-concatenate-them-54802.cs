// Task: Load an SVG, extract the InnerHTML of each <symbol> element, concatenate them into a sprite sheet
//       file; wrap extracted content in a namespaced SVG root and copy required definitions so the output is
//       a complete SVG document.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // -----------------------------------------------------------------
        // 1. Create a source SVG that contains <symbol> elements (if it does not exist)
        // -----------------------------------------------------------------
        const string sourcePath = "source.svg";
        if (!File.Exists(sourcePath))
        {
            string sourceSvg = $@"
<svg xmlns=""{SvgNamespace}"" width=""200"" height=""200"">
  <defs>
    <linearGradient id=""grad1"" x1=""0%"" y1=""0%"" x2=""100%"" y2=""0%"">
      <stop offset=""0%"" style=""stop-color:#ff0;stop-opacity:1"" />
      <stop offset=""100%"" style=""stop-color:#f00;stop-opacity:1"" />
    </linearGradient>
  </defs>

  <!-- First symbol -->
  <symbol id=""icon-circle"" viewBox=""0 0 100 100"">
    <circle cx=""50"" cy=""50"" r=""40"" fill=""url(#grad1)"" />
  </symbol>

  <!-- Second symbol -->
  <symbol id=""icon-rect"" viewBox=""0 0 100 100"">
    <rect x=""10"" y=""10"" width=""80"" height=""80"" fill=""#00f"" />
  </symbol>

  <!-- Some other content that is not a symbol -->
  <rect x=""0"" y=""0"" width=""200"" height=""200"" fill=""none"" stroke=""#000"" />
</svg>";
            File.WriteAllText(sourcePath, sourceSvg);
        }

        // -----------------------------------------------------------------
        // 2. Load the source SVG
        // -----------------------------------------------------------------
        using (SVGDocument sourceDoc = new SVGDocument(sourcePath))
        {
            // -----------------------------------------------------------------
            // 3. Extract InnerHTML of each <symbol> element
            // -----------------------------------------------------------------
            var symbolElements = sourceDoc.QuerySelectorAll("symbol");
            string concatenatedSymbols = string.Empty;
            foreach (Element symbol in symbolElements)
            {
                concatenatedSymbols += symbol.InnerHTML + "\n";
            }

            // -----------------------------------------------------------------
            // 4. Copy required definitions (<defs> elements) from the source
            // -----------------------------------------------------------------
            var defsElements = sourceDoc.QuerySelectorAll("defs");
            string copiedDefs = string.Empty;
            foreach (Element defs in defsElements)
            {
                copiedDefs += defs.OuterHTML + "\n";
            }

            // -----------------------------------------------------------------
            // 5. Build the sprite sheet SVG markup
            // -----------------------------------------------------------------
            string spriteSvg = $@"
<svg xmlns=""{SvgNamespace}"">
{copiedDefs}{concatenatedSymbols}
</svg>";

            // -----------------------------------------------------------------
            // 6. Save the sprite sheet to a file
            // -----------------------------------------------------------------
            const string outputPath = "sprite.svg";
            using (SVGDocument spriteDoc = new SVGDocument(spriteSvg, "."))
            {
                spriteDoc.Save(outputPath);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
