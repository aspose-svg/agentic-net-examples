// Task: Load an SVG, select the element with id logo, clone it into a new SVG document while preserving
//       required definitions and namespaces, and save logo.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    // SVG namespace used throughout the example
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a source SVG that contains an element with id="logo".
        // -----------------------------------------------------------------
        const string sourceSvg = @"
<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <defs>
    <linearGradient id='grad1' x1='0%' y1='0%' x2='100%' y2='0%'>
      <stop offset='0%' style='stop-color:rgb(255,255,0);stop-opacity:1' />
      <stop offset='100%' style='stop-color:rgb(255,0,0);stop-opacity:1' />
    </linearGradient>
  </defs>
  <g id='logo' fill='url(#grad1)'>
    <rect x='10' y='10' width='180' height='180' />
    <text x='100' y='110' font-size='30' text-anchor='middle' fill='black'>Logo</text>
  </g>
</svg>";
        File.WriteAllText("input.svg", sourceSvg);

        // ---------------------------------------------------------------
        // 2. Load the SVG, locate the element with id="logo".
        // ---------------------------------------------------------------
        using (SVGDocument sourceDoc = new SVGDocument("input.svg"))
        {
            // Find the <g id="logo"> element.
            Element logoElement = sourceDoc.QuerySelector("#logo");
            if (logoElement == null)
            {
                Console.WriteLine("Element with id 'logo' not found.");
                return;
            }

            // Optional: collect the <defs> element if it exists (required definitions).
            Element defsElement = sourceDoc.QuerySelector("defs");
            string defsMarkup = defsElement?.OuterHTML ?? string.Empty;

            // Retrieve the markup of the logo element.
            string logoMarkup = logoElement.OuterHTML;

            // Preserve width/height from the original root element.
            string width = sourceDoc.RootElement.GetAttribute("width");
            string height = sourceDoc.RootElement.GetAttribute("height");

            // -----------------------------------------------------------
            // 3. Build a new SVG document that contains the required defs
            //    and the cloned logo element.
            // -----------------------------------------------------------
            string newSvgContent = $"<svg xmlns='{SvgNamespace}' width='{width}' height='{height}'>{defsMarkup}{logoMarkup}</svg>";

            // Create a new SVGDocument from the constructed markup.
            using (SVGDocument logoDoc = new SVGDocument(newSvgContent, "."))
            {
                // -------------------------------------------------------
                // 4. Save the cloned logo as a separate SVG file.
                // -------------------------------------------------------
                logoDoc.Save("logo.svg");
            }
        }

        Console.WriteLine("Saved logo.svg");
    }
}
