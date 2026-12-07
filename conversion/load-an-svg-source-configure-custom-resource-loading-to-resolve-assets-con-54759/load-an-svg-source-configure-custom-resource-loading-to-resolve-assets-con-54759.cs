// Task: Load an SVG source, configure custom resource loading to resolve assets, convert to GIF, and save
//       the output.

// Program.cs
using System;
using System.IO;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

// Alias to avoid ambiguity with System.Drawing.ImageFormat
using ImageFormat = Aspose.Svg.Rendering.Image.ImageFormat;

class Program
{
    static void Main()
    {
        // Path to the SVG source file (present in the sandbox)
        const string svgFileName = "input.svg";

        // Read the SVG markup into a string
        string svgContent = File.ReadAllText(svgFileName);

        // Base URI for resolving relative resources (e.g., images, CSS) referenced in the SVG.
        // The trailing directory separator is required by Aspose.SVG.
        string baseUri = Path.GetFullPath(".") + Path.DirectorySeparatorChar;

        // Prepare image save options for GIF output
        ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Gif);

        // Output file name
        const string outputFileName = "output.gif";

        // Convert the SVG content to GIF using custom base URI for resource loading
        Converter.ConvertSVG(svgContent, baseUri, saveOptions, outputFileName);

        // Inform the user
        Console.WriteLine($"Saved {outputFileName}");
    }
}
