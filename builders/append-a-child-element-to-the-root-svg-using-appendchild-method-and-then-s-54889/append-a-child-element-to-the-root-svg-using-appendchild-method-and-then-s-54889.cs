// Task: Append a child element to the root <svg> using AppendChild method and then Save the document.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";
        // Output file name
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create a new <circle> element using the fluent builder API
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Cx(150)          // X‑coordinate of the centre
                .Cy(150)          // Y‑coordinate of the centre
                .R(40)            // Radius
                .Fill(Color.Green) // Fill colour
                .Build(document); // Build the element inside the document

            // Append the newly created circle to the root <svg> element
            document.RootElement.AppendChild(circle);

            // Save the modified SVG document
            document.Save(outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.svg");
    }
}
