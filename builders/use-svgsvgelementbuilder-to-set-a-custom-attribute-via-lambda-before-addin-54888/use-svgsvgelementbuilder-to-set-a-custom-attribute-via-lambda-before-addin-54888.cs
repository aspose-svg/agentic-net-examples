// Task: Use SVGSVGElementBuilder to set a custom attribute via lambda before adding child elements; use
//       element-builder Build(document), attach returned children to the SVG root, and save the document.

// Program.cs
using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element, set size and add a <g> with a custom attribute via lambda
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .AddG(g => g.SetAttribute("data-custom", "example"))
                .Build(document.RootElement);   // creates the <svg> element and adds it to the document

            // Retrieve the created <g> element
            var group = svg.FirstElementChild as SVGGElement;

            // Build a circle element separately
            var circle = new SVGCircleElementBuilder()
                .Cx(200).Cy(150).R(80)
                .Fill(Color.Red).Stroke(Paint.None)
                .Build(document);   // creates the <circle> element

            // Attach the circle to the group (or directly to the root if the group is missing)
            if (group != null)
                group.AppendChild(circle);
            else
                svg.AppendChild(circle);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
