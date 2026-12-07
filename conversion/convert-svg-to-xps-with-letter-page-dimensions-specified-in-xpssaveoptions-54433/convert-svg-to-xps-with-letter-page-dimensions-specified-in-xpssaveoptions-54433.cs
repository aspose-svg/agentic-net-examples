// Task: Convert SVG to XPS with Letter page dimensions specified in XpsSaveOptions, then store the output
//       file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using var document = new SVGDocument("input.svg");

        // Create XPS save options
        var saveOptions = new XpsSaveOptions();

        // Set Letter page size (8.5" x 11") – using 96 DPI to convert inches to pixels
        int width = (int)(8.5 * 96);
        int height = (int)(11 * 96);
        saveOptions.PageSetup.AnyPage.Size = new Size(width, height);

        // Convert the SVG to XPS and save the result
        Converter.ConvertSVG(document, saveOptions, "output.xps");

        Console.WriteLine("Saved output.xps");
    }
}
