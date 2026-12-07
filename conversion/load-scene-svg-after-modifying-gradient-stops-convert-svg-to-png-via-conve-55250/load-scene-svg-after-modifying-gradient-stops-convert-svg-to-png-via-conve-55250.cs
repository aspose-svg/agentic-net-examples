// Task: Load scene.svg, after modifying gradient stops, convert SVG to PNG via Converter.ConvertSVG, save
//       scene_image.png.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        const string inputFile = "scene.svg";

        // Ensure the source SVG exists – create a minimal example if it does not.
        if (!File.Exists(inputFile))
        {
            string sampleSvg =
                "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
                "  <defs>" +
                "    <linearGradient id='grad1'>" +
                "      <stop offset='0%' stop-color='red' />" +
                "      <stop offset='100%' stop-color='green' />" +
                "    </linearGradient>" +
                "  </defs>" +
                "  <rect x='10' y='10' width='180' height='180' fill='url(#grad1)' />" +
                "</svg>";
            File.WriteAllText(inputFile, sampleSvg);
        }

        // Load the SVG document.
        using var document = new SVGDocument(inputFile);

        // Modify gradient stops – change the first stop from red to blue.
        Element gradient = document.QuerySelector("linearGradient#grad1");
        if (gradient != null)
        {
            foreach (Element stop in gradient.QuerySelectorAll("stop"))
            {
                string offset = stop.GetAttribute("offset")?.Trim();
                if (offset == "0%")
                {
                    stop.SetAttribute("stop-color", "blue");
                }
            }
        }

        // Prepare image save options (PNG is the default format).
        var saveOptions = new ImageSaveOptions();

        // Convert the edited SVG to PNG.
        const string outputFile = "scene_image.png";
        Converter.ConvertSVG(document, saveOptions, outputFile);

        Console.WriteLine("Saved " + outputFile);
    }
}
