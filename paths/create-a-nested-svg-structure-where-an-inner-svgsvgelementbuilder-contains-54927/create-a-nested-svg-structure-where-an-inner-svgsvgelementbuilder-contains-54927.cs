// Task: Create a nested SVG structure where an inner SVGSVGElementBuilder contains its own PathBuilder;
//       assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the path data string with PathBuilder.
            var pathBuilder = new PathBuilder()
                .M(10, 10)   // Move to (10,10)
                .L(180, 10)  // Line to (180,10)
                .L(180, 80)  // Line to (180,80)
                .Z();         // Close path

            string d = pathBuilder.Build(); // The "d" attribute value.

            // Build the outer <svg> element.
            // Inside it, add a nested <svg> (inner) that contains the path.
            new SVGSVGElementBuilder()
                .Width(300).Height(200)               // Outer canvas size.
                .AddSvg(inner => inner                 // Nested <svg>.
                    .Width(200).Height(150)           // Inner canvas size.
                    .AddPath(p => p
                        .SetAttribute("d", d)        // Assign the built path data.
                        .Fill(Color.CornflowerBlue)) // Simple fill for visibility.
                )
                .Build(document.FirstChild as SVGSVGElement); // Attach to document.

            // Save the resulting SVG file.
            document.Save("nested.svg");
        }

        Console.WriteLine("Saved nested.svg");
    }
}
