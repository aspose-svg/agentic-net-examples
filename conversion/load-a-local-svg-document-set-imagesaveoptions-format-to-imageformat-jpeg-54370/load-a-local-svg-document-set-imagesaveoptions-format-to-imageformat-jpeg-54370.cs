// Task: Load a local SVG document, set ImageSaveOptions.Format to ImageFormat.Jpeg, call
//       Converter.ConvertSVG, and save the resulting image file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the SVG document from a local file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Initialize save options and set the output format to JPEG
            ImageSaveOptions options = new ImageSaveOptions();
            options.Format = ImageFormat.Jpeg;

            // Convert the SVG to a JPEG image file
            Converter.ConvertSVG(document, options, "output.jpg");
        }

        Console.WriteLine("Saved output.jpg");
    }
}
