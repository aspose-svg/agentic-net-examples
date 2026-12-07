// Task: Load a local SVG file, remove an existing transform attribute from an element, and save.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Prepare a sample SVG that contains a transform attribute
        string inputPath = Path.Combine("input.svg");
        string sampleSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100"">
                                <rect id=""r1"" width=""50"" height=""50"" transform=""rotate(45)"" />
                             </svg>";
        File.WriteAllText(inputPath, sampleSvg);

        // Load the SVG file
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Find the first element that has a ""transform"" attribute
            Element elementWithTransform = document.QuerySelector("[transform]");

            // Remove the attribute if the element exists
            if (elementWithTransform != null)
            {
                elementWithTransform.RemoveAttribute("transform");
            }

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
