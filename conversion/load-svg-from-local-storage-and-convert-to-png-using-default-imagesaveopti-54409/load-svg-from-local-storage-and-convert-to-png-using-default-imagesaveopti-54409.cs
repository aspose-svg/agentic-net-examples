// Task: Load SVG from local storage and convert to PNG using default ImageSaveOptions, then save the image.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";

        // Output PNG file
        const string outputFile = "output.png";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Use default image save options (PNG is the default format)
            ImageSaveOptions saveOptions = new ImageSaveOptions();

            // Convert and save the SVG as a PNG image
            Converter.ConvertSVG(document, saveOptions, outputFile);
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved " + outputFile);
    }
}
