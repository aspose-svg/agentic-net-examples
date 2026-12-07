// Task: Render an SVG with additional visual modifications to a PNG image, preserving the modifications;
//       save the resulting artifact to a local file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input SVG file (already present in the working directory)
        const string inputFile = "input.svg";

        // Output PNG file with the applied visual modification
        const string outputFile = "modified.png";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create save options and set a custom background color
            ImageSaveOptions saveOptions = new ImageSaveOptions();
            saveOptions.BackgroundColor = Color.LightYellow; // visual modification

            // Convert the modified SVG to PNG
            Converter.ConvertSVG(document, saveOptions, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
