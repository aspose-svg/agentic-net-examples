// Task: Resize SVG content to specific dimensions during conversion to PNG via ImageSaveOptions; save the
//       resulting artifact to a local file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the source SVG file (must exist in the working directory)
        using var document = new SVGDocument("input.svg");

        // Create ImageSaveOptions – PNG is the default format
        var options = new ImageSaveOptions();

        // Define the target dimensions (e.g., 800x600 pixels)
        options.PageSetup.AnyPage = new Page(new Size(800, 600));

        // Resize the content to fill the defined page size (aspect ratio may change)
        options.PageSetup.Sizing = SizingType.ScaleContent;

        // Convert the SVG to PNG using the options and save the result
        Converter.ConvertSVG(document, options, "output.png");

        Console.WriteLine("Saved output.png");
    }
}
