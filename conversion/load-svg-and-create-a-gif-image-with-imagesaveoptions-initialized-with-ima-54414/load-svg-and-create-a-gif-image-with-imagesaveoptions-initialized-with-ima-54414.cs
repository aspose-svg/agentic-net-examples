// Task: Load SVG and create a GIF image with ImageSaveOptions initialized with ImageFormat.Gif, saving the
//       output file locally.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the source SVG file (relative path)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Initialize ImageSaveOptions with GIF format
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Gif);

            // Convert the SVG to GIF and save the result
            Converter.ConvertSVG(document, saveOptions, "output.gif");
        }

        Console.WriteLine("Saved output.gif");
    }
}
