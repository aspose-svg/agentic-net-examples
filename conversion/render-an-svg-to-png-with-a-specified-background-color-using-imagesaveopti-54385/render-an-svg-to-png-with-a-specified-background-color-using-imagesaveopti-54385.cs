// Task: Render an SVG to PNG with a specified background color using ImageSaveOptions; save the resulting
//       artifact to a local file.

using System;
using System.Drawing;                     // for Color
using Aspose.Svg;                         // SVGDocument
using Aspose.Svg.Saving;                  // ImageSaveOptions
using Aspose.Svg.Converters;              // Converter

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";
        // Output PNG file
        const string outputPath = "output.png";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Configure save options with a custom background color
            ImageSaveOptions saveOptions = new ImageSaveOptions();
            saveOptions.BackgroundColor = Color.Gainsboro; // any desired background

            // Convert the SVG to PNG using the specified options
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
