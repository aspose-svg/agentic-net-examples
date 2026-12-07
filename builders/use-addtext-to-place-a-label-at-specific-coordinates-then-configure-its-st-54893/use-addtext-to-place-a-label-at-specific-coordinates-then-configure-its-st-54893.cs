// Task: Use AddText to place a label at specific coordinates, then configure its style with a lambda; attach
//       the constructed elements and save a local SVG document.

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
            // Build the root <svg> element, set its size, and add a text label.
            // The text is configured via a lambda that sets its position, font size and fill colour.
            new SVGSVGElementBuilder()
                .Width(400).Height(200).ViewBox(0, 0, 400, 200)
                .AddText(text => text
                    .X(50).Y(100)               // position of the text
                    .FontSize(24)               // font size
                    .Fill(Color.DarkRed))       // fill colour
                .Build(document.RootElement);   // attach the built <svg> to the document

            // Set the actual text content (the builder lambda configures only attributes).
            if (document.QuerySelector("text") is SVGTextElement txtElement)
            {
                txtElement.TextContent = "Hello Aspose";
            }

            // Save the resulting SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
