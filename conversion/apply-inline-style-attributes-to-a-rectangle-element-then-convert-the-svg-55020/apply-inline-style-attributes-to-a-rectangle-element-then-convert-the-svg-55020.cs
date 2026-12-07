// Task: Apply inline style attributes to a rectangle element, then convert the SVG to PNG; save the
//       resulting artifact to a local file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Create an SVG file that contains a rectangle with inline style attributes.
        string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                            "<rect x='20' y='20' width='160' height='60' style='fill: blue; stroke: red; stroke-width: 4;' />" +
                            "</svg>";
        const string svgPath = "rect.svg";
        File.WriteAllText(svgPath, svgContent);

        // Load the SVG document.
        using var document = new SVGDocument(svgPath);

        // Prepare image save options (PNG is the default format).
        var saveOptions = new ImageSaveOptions();

        // Convert the SVG to PNG.
        const string outputPath = "output.png";
        Converter.ConvertSVG(document, saveOptions, outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
