// Task: Create a polyline, set its points attribute, append to root, and save to a file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create an empty SVG document (it already contains a root <svg> element)
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            var root = document.RootElement;

            // Create a <polyline> element in the SVG namespace
            SVGPolylineElement polyline = (SVGPolylineElement)document.CreateElementNS(SvgNamespace, "polyline");

            // Define the points of the polyline
            polyline.SetAttribute("points", "10,10 50,10 50,50 10,50");

            // Append the polyline to the root element
            root.AppendChild(polyline);

            // Save the modified SVG to a file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
