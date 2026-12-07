// Task: Load an SVG document from a file and convert it to PNG format, saving as output.png.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG document from the input file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create image save options; PNG is the default format
            ImageSaveOptions saveOptions = new ImageSaveOptions();

            // Convert the SVG to PNG and save the result
            Converter.ConvertSVG(document, saveOptions, "output.png");
        }

        // Inform the user that the file has been saved
        Console.WriteLine("Saved output.png");
    }
}
