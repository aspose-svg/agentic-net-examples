// Task: Load an SVG, apply a gradient fill to a text element, set SVGSaveOptions.VectorizeText to true for
//       SVGDocument.Save, and save the gradient SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Path to the source SVG that contains a <text> element.
        const string inputFile = "text.svg";
        // Output file name.
        const string outputFile = "gradient_text.svg";

        // SVG namespace URI used for creating new elements.
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Ensure a <defs> container exists.
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // Create a linear gradient definition.
            Element linearGradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.SetAttribute("id", "myGradient");
            linearGradient.SetAttribute("x1", "0%");
            linearGradient.SetAttribute("y1", "0%");
            linearGradient.SetAttribute("x2", "100%");
            linearGradient.SetAttribute("y2", "0%");

            // First color stop (red at 0%).
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "#ff0000");

            // Second color stop (blue at 100%).
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "#0000ff");

            // Assemble the gradient.
            linearGradient.AppendChild(stop1);
            linearGradient.AppendChild(stop2);
            defs.AppendChild(linearGradient);

            // Find the first <text> element and apply the gradient as its fill.
            Element textElement = document.QuerySelector("text");
            if (textElement != null)
            {
                textElement.SetAttribute("fill", "url(#myGradient)");
            }

            // Configure save options to vectorize text.
            SVGSaveOptions saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the modified SVG.
            document.Save(outputFile, saveOptions);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
