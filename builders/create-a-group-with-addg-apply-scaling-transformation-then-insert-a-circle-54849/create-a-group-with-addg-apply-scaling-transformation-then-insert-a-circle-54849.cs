// Task: Create a group with AddG, apply scaling transformation, then insert a circle inside; attach the
//       constructed elements and save a local SVG document.

using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element, add a <g> group with a scaling transform,
            // and place a circle inside the group
            new SVGSVGElementBuilder()
                .AddG(g => g
                    .Id("scaledGroup")
                    .Transform(t => t.Scale(2, 2))
                    .AddCircle(c => c
                        .Cx(50)
                        .Cy(50)
                        .R(30)
                        .Fill(Color.CornflowerBlue)))
                .Build(document.RootElement);

            // Save the SVG document
            const string outputFile = "output.svg";
            document.Save(outputFile);
        }
    }
}
