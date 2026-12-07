// Task: Update the text content of an existing text element using its builder and then Save the file.

using System;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file that contains a <text> element.
        using (SVGDocument document = new SVGDocument("text.svg"))
        {
            // Find the first <text> element in the document.
            SVGTextElement textElement = document.GetElementsByTagName("text")
                                                .FirstOrDefault() as SVGTextElement;
            if (textElement == null)
                throw new InvalidOperationException("No <text> element found in the SVG.");

            // Remove existing text content.
            textElement.TextContent = string.Empty;

            // Update the text content using the SVGTextElementBuilder.
            new SVGTextElementBuilder()
                .AddContent("Updated text content")
                .Build(textElement);

            // Save the modified SVG to a new file.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
