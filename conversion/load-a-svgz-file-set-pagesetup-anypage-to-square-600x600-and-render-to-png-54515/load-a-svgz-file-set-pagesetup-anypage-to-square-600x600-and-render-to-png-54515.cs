// Task: Load a .svgz file, set PageSetup.AnyPage to square 600x600 and render to PNG as square600.png;
//       configure the format-specific rendering options before conversion; save the resulting artifact to a
//       local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create image save options, explicitly set PNG format
            var options = new ImageSaveOptions(ImageFormat.Png);

            // Configure page setup: a square 600x600 page
            options.PageSetup.AnyPage = new Page(new Size(600, 600));

            // Convert the SVGZ to PNG using the configured options
            Converter.ConvertSVG(document, options, "square600.png");
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved square600.png");
    }
}
