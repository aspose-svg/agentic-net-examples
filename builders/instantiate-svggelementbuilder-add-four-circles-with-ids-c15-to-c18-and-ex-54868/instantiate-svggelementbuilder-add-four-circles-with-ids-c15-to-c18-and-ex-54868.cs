// Task: Instantiate SVGGElementBuilder, add four circles with IDs "c15" to "c18", and export SVG; use
//       element-builder Build(document), attach returned children to the SVG root, and save the document.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build a <g> (group) element using SVGGElementBuilder
            SVGGElement group = new SVGGElementBuilder()
                .Build(document);

            // IDs for the circles
            string[] ids = { "c15", "c16", "c17", "c18" };

            // Simple geometry for the circles
            double startX = 20, startY = 20, radius = 10, offset = 30;

            // Create each circle with its ID and add it to the group
            for (int i = 0; i < ids.Length; i++)
            {
                SVGCircleElement circle = new SVGCircleElementBuilder()
                    .Id(ids[i])
                    .Cx(startX + i * offset)
                    .Cy(startY + i * offset)
                    .R(radius)
                    .Build(document);

                group.AppendChild(circle);
            }

            // Append the group to the root <svg> element
            document.RootElement.AppendChild(group);

            // Save the SVG document
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
