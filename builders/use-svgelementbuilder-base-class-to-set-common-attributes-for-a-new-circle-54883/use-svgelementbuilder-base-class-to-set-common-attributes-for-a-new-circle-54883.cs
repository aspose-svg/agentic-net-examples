// Task: Use SVGElementBuilder base class to set common attributes for a new <circle>, append it, and save;
//       use element-builder Build(document), attach returned children to the SVG root, and save the
//       document.

// Program.cs
// Demonstrates using the SVGElementBuilder base class to set common attributes,
// creating a <circle> with an element builder, appending it to the SVG root, and saving.

using System;
using Aspose.Svg;               // SVGDocument, SVGCircleElement, SVGSVGElement
using Aspose.Svg.Builder;       // SVGCircleElementBuilder, SetAttribute extension

class Program
{
    static void Main()
    {
        // Create a new empty SVG document (it contains a root <svg> element).
        using (SVGDocument document = new SVGDocument())
        {
            // Build a <circle> element.
            // Set common attributes via the base builder (SetAttribute) and geometry via the derived builder.
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .SetAttribute("fill", "red")          // common attribute
                .SetAttribute("stroke", "black")      // common attribute
                .SetAttribute("stroke-width", "2")    // common attribute
                .Cx(100)                               // specific geometry
                .Cy(100)
                .R(50)
                .Build(document);                     // create the element in the document

            // Append the newly created circle to the root <svg> element.
            document.RootElement.AppendChild(circle);

            // Save the modified SVG to a file in the working directory.
            const string outputPath = "output.svg";
            document.Save(outputPath);

            // Inform the user.
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
