// Task: Instantiate a new SVG document using the builder API and save it to a file.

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
            // Build the root <svg> element using the Builder API
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200)      // optional size
                .Height(200)
                .Build(document.RootElement);   // adds the element to the document

            // Save the document to a file in the working directory
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
