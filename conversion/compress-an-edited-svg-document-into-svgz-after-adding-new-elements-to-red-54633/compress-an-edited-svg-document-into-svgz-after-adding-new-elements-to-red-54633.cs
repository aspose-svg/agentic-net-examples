// Task: Compress an edited SVG document into SVGZ after adding new elements to reduce file size; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Create an empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Define the canvas size.
            document.RootElement.SetAttribute("width", "200");
            document.RootElement.SetAttribute("height", "200");

            // Add a rectangle and a circle to the document.
            string elements = "<rect x=\"10\" y=\"10\" width=\"80\" height=\"80\" fill=\"red\" />" +
                              "<circle cx=\"150\" cy=\"150\" r=\"40\" fill=\"blue\" />";
            document.RootElement.InnerHTML = elements;

            // Save the edited document as a compressed SVGZ file.
            document.Save("output.svgz", SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved output.svgz");
    }
}
