// Task: Load SVG, export to PNG with transparent background using ImageSaveOptions, then save the PNG file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Output PNG file
        const string outputFile = "output.png";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create image save options; PNG is the default format
            var saveOptions = new ImageSaveOptions
            {
                // Ensure the background is fully transparent
                BackgroundColor = Color.Transparent
            };

            // Convert the SVG to PNG using the specified options
            Converter.ConvertSVG(document, saveOptions, outputFile);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
