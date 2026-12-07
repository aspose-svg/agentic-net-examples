// Task: Load SVG and produce XPS document with a specific background color configured in XpsSaveOptions;
//       save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Drawing;
using Color = System.Drawing.Color;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create XPS save options and set a custom background color
            XpsSaveOptions saveOptions = new XpsSaveOptions();
            saveOptions.BackgroundColor = Color.Gray; // any valid System.Drawing.Color

            // Convert the SVG to XPS and save the result
            string outputPath = "output.xps";
            Converter.ConvertSVG(document, saveOptions, outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
