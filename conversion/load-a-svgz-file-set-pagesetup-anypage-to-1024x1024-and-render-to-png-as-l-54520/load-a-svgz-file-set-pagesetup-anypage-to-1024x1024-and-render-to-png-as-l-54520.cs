// Task: Load a .svgz file, set PageSetup.AnyPage to 1024x1024 and render to PNG as large1024.png; configure
//       the format-specific rendering options before conversion; save the resulting artifact to a local
//       file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file.
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create image save options (PNG is the default format).
            var options = new ImageSaveOptions();

            // Configure the page size to 1024x1024 for all pages.
            options.PageSetup.AnyPage = new Page(new Size(1024, 1024));

            // Explicitly set the output image format to PNG (optional, shown for clarity).
            options.Format = ImageFormat.Png;

            // Convert the SVGZ document to a PNG file named large1024.png.
            Converter.ConvertSVG(document, options, "large1024.png");
        }

        Console.WriteLine("Saved large1024.png");
    }
}
