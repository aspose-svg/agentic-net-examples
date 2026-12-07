// Task: Load scene.svg, create linear gradient lgCopy with stop children at offsets 0 and 1 colored #CCCCCC
//       and #FFFFFF, assign it to a rectangle's fill, and save SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string InputFile = "scene.svg";

        // Ensure the source SVG exists; create a simple one if it does not.
        if (!File.Exists(InputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
    <rect id=""targetRect"" x=""10"" y=""10"" width=""180"" height=""180"" fill=""#CCCCCC"" />
</svg>";
            File.WriteAllText(InputFile, minimalSvg);
        }

        // Load the existing SVG file
        using (SVGDocument document = new SVGDocument(InputFile))
        {
            // Find the first <rect> element to apply the gradient to
            SVGRectElement rect = document.RootElement.QuerySelector("rect") as SVGRectElement;
            if (rect == null)
                throw new InvalidOperationException("No <rect> element found in the SVG.");

            // Ensure a <defs> element exists; create one if missing
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.InsertBefore(defs, document.RootElement.FirstChild);
            }

            // Create a new <linearGradient> element with id="lgCopy"
            Element linearGradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.SetAttribute("id", "lgCopy");
            linearGradient.SetAttribute("x1", "0%");
            linearGradient.SetAttribute("y1", "0%");
            linearGradient.SetAttribute("x2", "100%");
            linearGradient.SetAttribute("y2", "0%");

            // First stop: offset 0%, color #CCCCCC
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "#CCCCCC");
            linearGradient.AppendChild(stop1);

            // Second stop: offset 100%, color #FFFFFF
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "#FFFFFF");
            linearGradient.AppendChild(stop2);

            // Add the gradient to the <defs> section
            defs.AppendChild(linearGradient);

            // Apply the gradient to the rectangle's fill attribute
            rect.SetAttribute("fill", "url(#lgCopy)");

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
