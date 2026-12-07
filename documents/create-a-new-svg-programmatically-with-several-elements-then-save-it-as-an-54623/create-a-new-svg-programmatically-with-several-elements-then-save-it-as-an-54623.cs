// Task: Create a new SVG programmatically with several elements, then save it as an SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI used for creating elements.
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Output file name (saved in the current working directory).
        string outputPath = "output.svg";

        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Access the root <svg> element and set basic canvas size.
            SVGSVGElement root = document.RootElement;
            root.SetAttribute("width", "200");
            root.SetAttribute("height", "200");
            root.SetAttribute("xmlns", SvgNamespace);

            // ---- Add a red rectangle ----
            var rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "80");
            rect.SetAttribute("height", "60");
            rect.SetAttribute("fill", "#ff0000");
            root.AppendChild(rect);

            // ---- Add a green circle ----
            var circle = document.CreateElementNS(SvgNamespace, "circle");
            circle.SetAttribute("cx", "150");
            circle.SetAttribute("cy", "50");
            circle.SetAttribute("r", "30");
            circle.SetAttribute("fill", "#00ff00");
            root.AppendChild(circle);

            // ---- Add a blue line ----
            var line = document.CreateElementNS(SvgNamespace, "line");
            line.SetAttribute("x1", "20");
            line.SetAttribute("y1", "150");
            line.SetAttribute("x2", "180");
            line.SetAttribute("y2", "150");
            line.SetAttribute("stroke", "#0000ff");
            line.SetAttribute("stroke-width", "2");
            root.AppendChild(line);

            // Save the constructed SVG to a file.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
