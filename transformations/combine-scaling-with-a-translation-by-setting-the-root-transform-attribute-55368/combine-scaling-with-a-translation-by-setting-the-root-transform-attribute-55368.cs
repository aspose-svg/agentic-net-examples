// Task: Combine scaling with a translation by setting the root transform attribute to "scale(0.9)
//       matrix(1,0,0,1,20,20)"; load or create the SVG document, apply the change to an attached shape, and
//       save a local SVG file.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input SVG file (exists in the sandbox). If missing, we will create a new document.
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load an existing document or create a new one with a simple shape.
        if (File.Exists(inputFile))
        {
            using (SVGDocument document = new SVGDocument(inputFile))
            {
                // Apply the combined scaling and translation to the root <svg> element.
                document.RootElement.SetAttribute("transform", "scale(0.9) matrix(1,0,0,1,20,20)");

                // Save the modified SVG.
                document.Save(outputFile);
                Console.WriteLine($"Saved {outputFile}");
            }
        }
        else
        {
            using (SVGDocument document = new SVGDocument())
            {
                // Create a rectangle and attach it to the document.
                SVGSVGElement svgRoot = document.RootElement;
                SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                    "http://www.w3.org/2000/svg", "rect");
                rect.X.BaseVal.Value = 10;
                rect.Y.BaseVal.Value = 10;
                rect.Width.BaseVal.Value = 100;
                rect.Height.BaseVal.Value = 50;
                rect.SetAttribute("fill", "red");
                svgRoot.AppendChild(rect);

                // Apply the combined scaling and translation to the root <svg> element.
                svgRoot.SetAttribute("transform", "scale(0.9) matrix(1,0,0,1,20,20)");

                // Save the new SVG.
                document.Save(outputFile);
                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
