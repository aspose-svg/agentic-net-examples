// Task: Use the simplified fluent call to create a circle element with ID "c1" and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build a <circle> element with ID "c1" in a single fluent chain
            var circle = new SVGCircleElementBuilder()
                .Id("c1")
                .Cx(100).Cy(100).R(50)
                .Build(document);

            // Add the circle to the root <svg> element
            document.RootElement.AppendChild(circle);

            // Save the SVG file
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
