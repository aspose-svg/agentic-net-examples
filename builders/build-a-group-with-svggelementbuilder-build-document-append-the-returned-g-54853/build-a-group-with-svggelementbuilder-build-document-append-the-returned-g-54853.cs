// Task: Build a group with SVGGElementBuilder.Build(document), append the returned group to an existing SVG
//       root, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory
        using (var document = new SVGDocument("input.svg"))
        {
            // Create a new <g> (group) element using the SVGGElementBuilder
            SVGGElement group = new SVGGElementBuilder()
                .Build(document);

            // Append the newly created group to the root <svg> element
            document.RootElement.AppendChild(group);

            // Save the modified SVG as output.svg in the working directory
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
