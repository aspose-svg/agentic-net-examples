// Task: Open chart.svg, render edited SVG document to PNG file using Converter.ConvertSVG, save
//       chart_output.png.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        const string inputFile = "chart.svg";
        const string outputFile = "chart_output.png";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                                      <rect width='200' height='200' fill='lightgray'/>
                                      <circle cx='100' cy='100' r='80' stroke='black' stroke-width='2' fill='steelblue'/>
                                  </svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Prepare image save options (PNG is default)
            ImageSaveOptions options = new ImageSaveOptions();

            // Convert the SVG to PNG
            Converter.ConvertSVG(document, options, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
