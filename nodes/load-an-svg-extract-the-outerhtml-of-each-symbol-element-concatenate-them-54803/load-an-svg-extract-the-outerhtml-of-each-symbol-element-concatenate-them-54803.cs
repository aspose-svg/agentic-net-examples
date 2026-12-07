// Task: Load an SVG, extract the OuterHTML of each <symbol> element, concatenate them, and write to a file;
//       wrap extracted content in a namespaced SVG root and copy required definitions so the output is a
//       complete SVG document.

using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        EnsureSampleSvgWithSymbol(inputPath);

        using (SVGDocument sourceDoc = new SVGDocument(inputPath))
        {
            // Collect all <symbol> elements
            var symbols = sourceDoc.QuerySelectorAll("symbol");
            var sb = new StringBuilder();

            foreach (Element symbol in symbols)
            {
                sb.Append(symbol.OuterHTML);
            }

            // Copy <defs> (if any) to preserve referenced resources
            Element defs = sourceDoc.QuerySelector("defs");
            string defsMarkup = defs?.OuterHTML ?? string.Empty;

            // Get size attributes from the source <svg> root
            Element root = sourceDoc.RootElement;
            string width = root.GetAttribute("width");
            string height = root.GetAttribute("height");

            var finalSvg = new StringBuilder();
            finalSvg.Append("<svg xmlns=\"http://www.w3.org/2000/svg\"");
            if (!string.IsNullOrEmpty(width)) finalSvg.Append($" width=\"{width}\"");
            if (!string.IsNullOrEmpty(height)) finalSvg.Append($" height=\"{height}\"");
            finalSvg.Append(">");

            finalSvg.Append(defsMarkup);
            finalSvg.Append(sb.ToString());

            finalSvg.Append("</svg>");

            File.WriteAllText(outputPath, finalSvg.ToString());
            Console.WriteLine($"Saved {outputPath}");
        }
    }

    // Creates a minimal SVG containing a <symbol> if the expected file is missing or empty.
    private static void EnsureSampleSvgWithSymbol(string path)
    {
        if (File.Exists(path))
        {
            string content = File.ReadAllText(path);
            if (content.Contains("<symbol"))
                return; // Assume it already has a symbol.
        }

        const string sampleSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <symbol id=""mySymbol"" viewBox=""0 0 100 100"">
      <rect width=""100"" height=""100"" fill=""red"" />
    </symbol>
  </defs>
</svg>";
        File.WriteAllText(path, sampleSvg);
    }
}
