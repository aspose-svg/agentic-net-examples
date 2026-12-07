// Task: Apply custom resolution during SVG to JPEG conversion by configuring ImageSaveOptions; save the
//       resulting artifact to a local file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the source SVG file (present in the working directory)
        using var document = new SVGDocument("input.svg");

        // Create save options for JPEG output
        var options = new ImageSaveOptions(ImageFormat.Jpeg);

        // Apply a custom resolution (e.g., 150 DPI) for both axes
        options.HorizontalResolution = 150; // implicit conversion to Resolution
        options.VerticalResolution   = 150; // implicit conversion to Resolution

        // Convert the SVG to JPEG using the configured options
        Converter.ConvertSVG(document, options, "output.jpg");

        // Inform the user about the generated file
        Console.WriteLine("Saved output.jpg");
    }
}
