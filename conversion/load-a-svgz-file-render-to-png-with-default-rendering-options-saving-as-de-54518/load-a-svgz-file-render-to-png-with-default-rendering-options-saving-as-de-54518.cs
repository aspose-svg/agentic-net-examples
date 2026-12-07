// Task: Load a .svgz file, render to PNG with default rendering options, saving as default.png.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file.
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create default image save options (PNG is the default format).
            var options = new ImageSaveOptions();

            // Convert and save the rendered PNG.
            Converter.ConvertSVG(document, options, "default.png");
        }

        Console.WriteLine("Saved default.png");
    }
}
