// Task: Add an !important CSS declaration to a fill property, then save SVG with the updated styling
//       applied.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Prepare output file name
        string outputPath = "output.svg";

        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a <style> element in the SVG namespace
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            // Add a CSS rule with an !important declaration for the fill property
            styleElement.InnerHTML = "rect { fill: #ff0000 !important; }";

            // Append the <style> element to the root
            root.AppendChild(styleElement);

            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            root.AppendChild(rect);

            // Save the SVG document with the updated styling
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
