// Task: Load SVG and convert to JPEG with ImageSaveOptions initialized with ImageFormat.Jpeg, saving the
//       resulting JPEG file locally.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Initialize save options with JPEG format
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Jpeg);

            // Convert and save the SVG as a JPEG image
            Converter.ConvertSVG(document, saveOptions, "output.jpg");
        }

        Console.WriteLine("Saved output.jpg");
    }
}
