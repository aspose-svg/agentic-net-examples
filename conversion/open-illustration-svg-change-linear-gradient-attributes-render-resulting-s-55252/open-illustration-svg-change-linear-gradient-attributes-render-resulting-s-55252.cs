// Task: Open illustration.svg, change linear gradient attributes, render resulting SVG to PNG via
//       Converter.ConvertSVG, save illustration_png.png.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        const string inputFile = "illustration.svg";
        const string outputFile = "illustration_png.png";

        // Ensure the source SVG exists; create a minimal example if it does not.
        if (!File.Exists(inputFile))
        {
            string sampleSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <defs>
    <linearGradient id='linearGradient1' x1='0%' y1='0%' x2='100%' y2='0%'>
      <stop offset='0%' stop-color='red' />
      <stop offset='100%' stop-color='blue' />
    </linearGradient>
  </defs>
  <rect width='200' height='200' fill='url(#linearGradient1)' />
</svg>";
            File.WriteAllText(inputFile, sampleSvg);
        }

        // Load the SVG document
        using var document = new SVGDocument(inputFile);

        // Locate the linear gradient by its ID and modify its attributes
        if (document.GetElementById("linearGradient1") is SVGLinearGradientElement gradient)
        {
            gradient.SetAttribute("x1", "0%");
            gradient.SetAttribute("y1", "0%");
            gradient.SetAttribute("x2", "0%");
            gradient.SetAttribute("y2", "100%");
        }

        // Set up PNG output options (default format is PNG)
        var saveOptions = new ImageSaveOptions();

        // Convert the edited SVG to PNG
        Converter.ConvertSVG(document, saveOptions, outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
