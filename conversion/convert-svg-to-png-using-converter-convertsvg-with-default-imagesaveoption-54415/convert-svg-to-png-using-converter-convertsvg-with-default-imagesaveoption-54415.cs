// Task: Convert SVG to PNG using Converter.ConvertSVG with default ImageSaveOptions and write the image
//       file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create default image save options (PNG is the default format)
            ImageSaveOptions saveOptions = new ImageSaveOptions();

            // Convert the SVG to PNG and write the output file
            Converter.ConvertSVG(document, saveOptions, "output.png");
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.png");
    }
}
