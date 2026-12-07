// Task: Open an SVGZ document, insert a new group of elements, and re‑save as SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    // SVG namespace constant used for element creation
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Load the compressed SVGZ document from the working directory
        using (SVGDocument document = new SVGDocument("input.svgz"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a new <g> (group) element
            SVGGElement group = (SVGGElement)document.CreateElementNS(SvgNamespace, "g");
            group.SetAttribute("id", "newGroup");
            group.SetAttribute("fill", "none");
            group.SetAttribute("stroke", "magenta");
            group.SetAttribute("stroke-width", "2");

            // Create a simple rectangle and add it to the group
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;      // x position
            rect.Y.BaseVal.Value = 10;      // y position
            rect.Width.BaseVal.Value = 80;  // width
            rect.Height.BaseVal.Value = 40; // height
            rect.SetAttribute("fill", "lightblue");

            // Append the rectangle to the group
            group.AppendChild(rect);

            // Append the new group as the last child of the root <svg> element
            svgRoot.AppendChild(group);

            // Save the modified document back as SVGZ
            document.Save("output.svgz", SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved output.svgz");
    }
}
