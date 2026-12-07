// Task: Use AddText method to add a text element with content and position to the SVG; attach the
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
            // Build the root <svg> element, set its size, and add a text element
            new SVGSVGElementBuilder()
                .Width(400)               // canvas width
                .Height(300)              // canvas height
                .AddText(t => t
                    .X(50)                // x position of the text
                    .Y(150)               // y position of the text
                    .Fill(Color.Black)    // text color
                    .FontSize(24)         // font size (default unit is px)
                    .AddContent("Hello, Aspose SVG!")) // text content
                .Build(document.RootElement); // attach the built <svg> to the document

            // Save the SVG to a file in the working directory
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
