// Task: Load a .svgz file, apply SizingType.FitContent and render to PNG as fitcontent.png; configure the
//       format-specific rendering options before conversion; save the resulting artifact to a local file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create image save options and configure page sizing to fit the content
            var options = new ImageSaveOptions();
            options.PageSetup.Sizing = SizingType.FitContent;

            // Explicitly set the output format to PNG (default is PNG, but set for clarity)
            options.Format = ImageFormat.Png;

            // Convert and save the rendered PNG
            Converter.ConvertSVG(document, options, "fitcontent.png");
        }

        Console.WriteLine("Saved fitcontent.png");
    }
}
