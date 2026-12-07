// Task: Use Builder API to create rectangle with transform attribute "translate(15,25) rotate(45,0,0)", then
//       save; attach the rectangle to the SVG root and save a local SVG file.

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
            // Build the root <svg> element, add a rectangle with the required transform,
            // and attach it to the document's root element
            new SVGSVGElementBuilder()
                .Width(400).Height(300) // optional canvas size
                .AddRect(r => r
                    .Rect(100, 0, 120, 80)                     // position and size
                    .Transform(t => t.Translate(15, 25)        // translate then rotate about (0,0)
                                   .Rotate(45, 0, 0))
                    .Fill(Color.CornflowerBlue))               // visible fill
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file in the current working directory
            const string outputFile = "output.svg";
            document.Save(outputFile);
        }
    }
}
