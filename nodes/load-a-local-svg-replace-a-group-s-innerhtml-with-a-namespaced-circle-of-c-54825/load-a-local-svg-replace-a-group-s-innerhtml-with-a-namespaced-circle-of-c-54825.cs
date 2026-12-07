// Task: Load a local SVG, replace a group's InnerHTML with a namespaced circle of cx 50, cy 50, r 20 and
//       blue fill, and save the updated SVG.

using System;
using System.Linq;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document from the working directory.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the first <g> element in the document.
            SVGGElement group = document.GetElementsByTagName("g").First() as SVGGElement;
            if (group == null)
                throw new InvalidOperationException("No <g> element found in the SVG.");

            // Replace the group's content with a single <circle> element.
            // The circle is defined with the required attributes and the SVG namespace.
            group.InnerHTML = $"<circle cx=\"50\" cy=\"50\" r=\"20\" fill=\"blue\" xmlns=\"{SvgNamespace}\"/>";

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
