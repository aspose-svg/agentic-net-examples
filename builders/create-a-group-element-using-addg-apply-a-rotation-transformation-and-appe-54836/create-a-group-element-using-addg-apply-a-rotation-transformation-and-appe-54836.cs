// Task: Create a group element using AddG, apply a rotation transformation, and append it to the root;
//       attach the constructed elements and save a local SVG document.

using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element and add a <g> group with a rotation
            var svgBuilder = new SVGSVGElementBuilder()
                .AddG(g =>
                {
                    // Rotate 45 degrees about point (50,50)
                    g.SetAttribute("transform", "rotate(45,50,50)");

                    // Add a rectangle inside the group
                    g.AddRect(r => r
                        .X(20)
                        .Y(20)
                        .Width(60)
                        .Height(40)
                        .Fill(Color.Green));
                });

            // Apply the builder configuration to the document's root element
            svgBuilder.Build(document.RootElement);

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
        }
    }
}
