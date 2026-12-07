// Task: Load a local SVG, replace defs InnerHTML with a linearGradient retaining id grad1 and red/blue stops
//       at 0 and 1; retain other referenced definitions, and save the updated SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a minimal SVG containing a <defs> with a gradient id="grad1"
        //    and a rectangle that uses this gradient. Save it as input.svg.
        // -----------------------------------------------------------------
        const string svgNamespace = "http://www.w3.org/2000/svg";
        string initialSvg =
$@"<svg xmlns=""{svgNamespace}"" width=""200"" height=""200"">
    <defs>
        <linearGradient id=""grad1"">
            <stop offset=""0%"" stop-color=""black""/>
            <stop offset=""100%"" stop-color=""white""/>
        </linearGradient>
    </defs>
    <rect x=""10"" y=""10"" width=""180"" height=""180"" fill=""url(#grad1)""/>
</svg>";

        File.WriteAllText("input.svg", initialSvg);

        // -----------------------------------------------------------------
        // 2. Load the SVG document.
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // -----------------------------------------------------------------
            // 3. Locate the <defs> element.
            // -----------------------------------------------------------------
            Element defs = document.QuerySelector("defs");
            if (defs == null)
                throw new InvalidOperationException("No <defs> element found in the SVG.");

            // -----------------------------------------------------------------
            // 4. Replace the inner HTML of <defs> with a new linearGradient.
            //    The gradient keeps the same id ("grad1") and now has red/blue stops.
            // -----------------------------------------------------------------
            string newDefsContent =
@"<linearGradient id=""grad1"">
    <stop offset=""0%"" stop-color=""red""/>
    <stop offset=""100%"" stop-color=""blue""/>
</linearGradient>";
            defs.InnerHTML = newDefsContent;

            // -----------------------------------------------------------------
            // 5. Save the updated SVG.
            // -----------------------------------------------------------------
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
