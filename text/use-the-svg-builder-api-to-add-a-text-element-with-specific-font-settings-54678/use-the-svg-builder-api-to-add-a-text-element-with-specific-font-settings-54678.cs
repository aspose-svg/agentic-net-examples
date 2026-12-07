// Task: Use the SVG Builder API to add a text element with specific font settings and save as
//       builder_text.svg.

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
            // Build the <svg> root element and add a <text> element with font settings
            new SVGSVGElementBuilder()
                .Width(400).Height(200)                     // optional canvas size
                .AddText(t => t
                    .X(50)                                   // x‑position
                    .Y(100)                                  // y‑position
                    .Fill(Color.DarkBlue)                    // text fill color
                    .FontSize(24, LengthType.Pt)            // font size (24 pt)
                    .AddContent("Hello, Aspose SVG Builder!") // text content
                )
                .Build(document.RootElement);               // attach to the document

            // Save the resulting SVG file
            document.Save("builder_text.svg");
            Console.WriteLine("Saved builder_text.svg");
        }
    }
}
