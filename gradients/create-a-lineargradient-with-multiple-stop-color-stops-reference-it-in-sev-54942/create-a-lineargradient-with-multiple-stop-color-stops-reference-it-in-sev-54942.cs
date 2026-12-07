// Task: Create a linearGradient with multiple stop-color stops, reference it in several shapes, then save
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // SVG namespace used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Set basic size for the root <svg> element (optional)
            document.RootElement.SetAttribute("width", "400");
            document.RootElement.SetAttribute("height", "200");

            // ------------------------------------------------------------
            // Define a linear gradient with three color stops
            // ------------------------------------------------------------
            // <defs> container
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            document.RootElement.AppendChild(defs);

            // <linearGradient id="myGradient" x1="0%" y1="0%" x2="100%" y2="0%">
            Element linearGradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.SetAttribute("id", "myGradient");
            linearGradient.SetAttribute("x1", "0%");
            linearGradient.SetAttribute("y1", "0%");
            linearGradient.SetAttribute("x2", "100%");
            linearGradient.SetAttribute("y2", "0%");

            // First stop: red at 0%
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");

            // Second stop: green at 50%
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "50%");
            stop2.SetAttribute("stop-color", "green");

            // Third stop: blue at 100%
            Element stop3 = document.CreateElementNS(SvgNamespace, "stop");
            stop3.SetAttribute("offset", "100%");
            stop3.SetAttribute("stop-color", "blue");

            // Assemble gradient
            linearGradient.AppendChild(stop1);
            linearGradient.AppendChild(stop2);
            linearGradient.AppendChild(stop3);
            defs.AppendChild(linearGradient);

            // ------------------------------------------------------------
            // Create shapes that reference the gradient
            // ------------------------------------------------------------

            // Rectangle
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "80");
            rect.SetAttribute("fill", "url(#myGradient)");
            document.RootElement.AppendChild(rect);

            // Circle
            Element circle = document.CreateElementNS(SvgNamespace, "circle");
            circle.SetAttribute("cx", "200");
            circle.SetAttribute("cy", "50");
            circle.SetAttribute("r", "40");
            circle.SetAttribute("fill", "url(#myGradient)");
            document.RootElement.AppendChild(circle);

            // Ellipse
            Element ellipse = document.CreateElementNS(SvgNamespace, "ellipse");
            ellipse.SetAttribute("cx", "350");
            ellipse.SetAttribute("cy", "50");
            ellipse.SetAttribute("rx", "60");
            ellipse.SetAttribute("ry", "30");
            ellipse.SetAttribute("fill", "url(#myGradient)");
            document.RootElement.AppendChild(ellipse);

            // Save the SVG document
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
