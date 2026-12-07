// Task: Create an SVGStyleElementBuilder, call AddStyle to insert a <style> block with global text styling,
//       then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (var document = new SVGDocument())
        {
            // Build the <svg> root element, add a <style> block with global text styling,
            // and add a <text> element that will be styled by the rule.
            new SVGSVGElementBuilder()
                .Width(400).Height(200) // canvas size
                .AddStyle(style => style
                    // Global rule for all <text> elements: navy fill, 24px font size
                    .AddRule("text", "fill: navy; font-size: 24px;")
                )
                .AddText(t => t
                    .X(20).Y(60)               // position of the text
                    .AddContent("Styled Text") // visible text
                )
                // Build the SVG element into the document's root element
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file
            const string outputFile = "styled.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
