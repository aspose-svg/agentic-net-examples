// Task: Create a <circle> element, set custom attributes via lambda, and append it to the root; attach the
//       constructed elements and save a local SVG document.

using System;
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
            // Build the root <svg> element and add a <circle> using a lambda configuration.
            // The lambda sets geometry, fill color, and a custom attribute via the builder API.
            new SVGSVGElementBuilder()
                .AddCircle(circle => circle
                    .Cx(150).Cy(150).R(80)               // position and radius
                    .Fill(Color.Blue)                    // fill color
                    .Stroke(Paint.None)                  // no stroke
                    .SetAttribute("custom-attr", "myValue")) // custom attribute
                .Build(document.RootElement); // attach to the document's root

            // Save the resulting SVG to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
