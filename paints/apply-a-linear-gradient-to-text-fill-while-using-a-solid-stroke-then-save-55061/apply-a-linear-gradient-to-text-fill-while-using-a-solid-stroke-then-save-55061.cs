// Task: Apply a linear gradient to text fill while using a solid stroke, then save the SVG file.

// Program.cs
using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // -------------------------------------------------
            // 1. Define a linear gradient inside <defs>
            // -------------------------------------------------
            // <defs>
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // <linearGradient id="textGradient" x1="0%" y1="0%" x2="100%" y2="0%">
            var gradient = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            gradient.SetAttribute("id", "textGradient");
            gradient.SetAttribute("x1", "0%");
            gradient.SetAttribute("y1", "0%");
            gradient.SetAttribute("x2", "100%");
            gradient.SetAttribute("y2", "0%");
            defs.AppendChild(gradient);

            // First stop (red at 0%)
            var stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            gradient.AppendChild(stop1);

            // Second stop (blue at 100%)
            var stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");
            gradient.AppendChild(stop2);

            // -------------------------------------------------
            // 2. Create a <text> element that uses the gradient for fill
            //    and a solid stroke.
            // -------------------------------------------------
            var text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            text.SetAttribute("x", "50");
            text.SetAttribute("y", "100");
            // Fill references the gradient defined above
            text.SetAttribute("fill", "url(#textGradient)");
            // Solid stroke
            text.SetAttribute("stroke", "black");
            text.SetAttribute("stroke-width", "1");
            text.TextContent = "Gradient Text";
            svg.AppendChild(text);

            // -------------------------------------------------
            // 3. Save the SVG file
            // -------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
