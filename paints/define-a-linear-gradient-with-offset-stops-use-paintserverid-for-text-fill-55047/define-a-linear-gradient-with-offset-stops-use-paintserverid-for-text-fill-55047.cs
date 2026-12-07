// Task: Define a linear gradient with offset stops, use PaintServerId for text fill, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Define a linear gradient inside <defs>
            // ------------------------------------------------------------
            // <defs>
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <linearGradient id="myGradient" x1="0%" y1="0%" x2="100%" y2="0%">
            var linearGrad = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGrad.Id = "myGradient";
            linearGrad.SetAttribute("x1", "0%");
            linearGrad.SetAttribute("y1", "0%");
            linearGrad.SetAttribute("x2", "100%");
            linearGrad.SetAttribute("y2", "0%");
            defs.AppendChild(linearGrad);

            // First stop (red at 0%)
            var stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            linearGrad.AppendChild(stop1);

            // Second stop (blue at 100%)
            var stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");
            linearGrad.AppendChild(stop2);

            // ------------------------------------------------------------
            // 2. Create a <text> element that uses the gradient as fill
            // ------------------------------------------------------------
            // Build the text element with PaintServerId to reference the gradient
            var textBuilder = new SVGTextElementBuilder()
                .X(50)                     // x position
                .Y(100)                    // y position
                .Fill(p => p.PaintServerId("myGradient")) // use the gradient as fill
                .AddContent("Gradient Text"); // text content

            // Build the element within the current document and append it
            SVGTextElement textElement = textBuilder.Build(document);
            svgRoot.AppendChild(textElement);

            // ------------------------------------------------------------
            // 3. Save the SVG document
            // ------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
