// Task: Append a newly built <g> element to the root <svg> using AppendChild and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg must exist in the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Build a new <g> element using the fluent builder API
            var group = new SVGGElementBuilder()
                .Id("newGroup")          // optional identifier
                .Build(document);        // creates the element inside the document

            // Append the newly built <g> element to the root <svg>
            root.AppendChild(group);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved " + outputPath);
    }
}
