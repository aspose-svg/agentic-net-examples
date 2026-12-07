// Task: Convert SVG to JPG by specifying ImageSaveOptions.Format as ImageFormat.Jpeg when calling
//       Converter.ConvertSVG; save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the source SVG file
        using var document = new SVGDocument("input.svg");

        // Create image save options specifying JPEG format
        var saveOptions = new ImageSaveOptions(ImageFormat.Jpeg);

        // Convert the SVG to JPEG and save the result
        Converter.ConvertSVG(document, saveOptions, "output.jpg");

        // Inform the user
        Console.WriteLine("Saved output.jpg");
    }
}
