// Task: Create a polyline with specific points, append to root, and save the SVG to a file.

using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Define the SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Path for the output SVG file
        string outputPath = "output.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a <polyline> element in the SVG namespace
            SVGPolylineElement polyline = (SVGPolylineElement)document.CreateElementNS(SvgNamespace, "polyline");

            // Create points for the polyline
            SVGPoint p1 = root.CreateSVGPoint();
            p1.X = 50;  p1.Y = 150;
            SVGPoint p2 = root.CreateSVGPoint();
            p2.X = 150; p2.Y = 50;
            SVGPoint p3 = root.CreateSVGPoint();
            p3.X = 250; p3.Y = 150;

            // Add points to the polyline's Points list
            polyline.Points.AppendItem(p1);
            polyline.Points.AppendItem(p2);
            polyline.Points.AppendItem(p3);

            // Set visual attributes
            polyline.SetAttribute("stroke", "black");
            polyline.SetAttribute("stroke-width", "2");
            polyline.SetAttribute("fill", "none");

            // Append the polyline to the root element
            root.AppendChild(polyline);

            // Save the SVG document to a file
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
