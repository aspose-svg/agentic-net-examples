// Task: Create a <circle> element, set custom attributes via lambda, append to root, and save.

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
            // Build the root <svg> element and add a <circle> using a lambda configuration
            new SVGSVGElementBuilder()
                .AddCircle(circle => circle
                    .Cx(150)               // center X
                    .Cy(100)               // center Y
                    .R(60)                 // radius
                    .SetAttribute("custom-attr", "custom-value")) // custom attribute via builder lambda
                .Build(document.RootElement); // construct the root element inside the document

            // Save the modified SVG to a file in the working directory
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
