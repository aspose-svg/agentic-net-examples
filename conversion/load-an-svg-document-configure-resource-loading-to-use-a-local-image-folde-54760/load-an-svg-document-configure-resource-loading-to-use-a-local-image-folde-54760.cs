// Task: Load an SVG document, configure resource loading to use a local image folder, convert to PNG, and
//       save.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Path to the SVG file to be converted
        const string svgFile = "input.svg";

        // Folder that contains external image resources referenced by the SVG
        const string imageFolder = "images";

        // Read the SVG markup
        string svgContent = File.ReadAllText(svgFile);

        // Base URI for resolving relative resource paths (the image folder)
        string baseUri = Path.GetFullPath(imageFolder);

        // Create a default configuration instance
        var configuration = new Configuration();

        // Load the SVG document with the specified base URI and configuration
        using var document = new SVGDocument(svgContent, baseUri, configuration);

        // Set up image save options – PNG format
        var saveOptions = new ImageSaveOptions(ImageFormat.Png);

        // Convert the SVG to PNG and save the result
        const string outputFile = "output.png";
        Converter.ConvertSVG(document, saveOptions, outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
