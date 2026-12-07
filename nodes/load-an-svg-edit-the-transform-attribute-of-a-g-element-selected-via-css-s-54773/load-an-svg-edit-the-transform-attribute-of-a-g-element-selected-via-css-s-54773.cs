// Task: Load an SVG, edit the transform attribute of a <g> element selected via CSS selector "#group1", and
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNs = "http://www.w3.org/2000/svg";

        // -----------------------------------------------------------------
        // 1. Create a minimal SVG that contains a <g id="group1"> with a shape.
        // -----------------------------------------------------------------
        using (SVGDocument doc = new SVGDocument())
        {
            // Root <svg> element.
            SVGSVGElement svg = doc.RootElement;

            // <g id="group1"> container.
            Element group = doc.CreateElementNS(SvgNs, "g");
            group.SetAttribute("id", "group1");

            // A visible rectangle inside the group.
            SVGRectElement rect = (SVGRectElement)doc.CreateElementNS(SvgNs, "rect");
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 80;
            rect.Height.BaseVal.Value = 60;
            rect.SetAttribute("fill", "orange");

            // Build the hierarchy and save as the source file.
            group.AppendChild(rect);
            svg.AppendChild(group);
            doc.Save("input.svg");
        }

        // -----------------------------------------------------------------
        // 2. Load the SVG, locate the group via CSS selector "#group1",
        //    edit its transform attribute, and save the result.
        // -----------------------------------------------------------------
        using (SVGDocument doc = new SVGDocument("input.svg"))
        {
            // Find the <g> element.
            Element group = doc.RootElement.QuerySelector("#group1");
            if (group == null)
                throw new InvalidOperationException("Element with id 'group1' not found.");

            // Apply a simple translation transform.
            group.SetAttribute("transform", "translate(30,20)");

            // Save the edited SVG.
            doc.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
