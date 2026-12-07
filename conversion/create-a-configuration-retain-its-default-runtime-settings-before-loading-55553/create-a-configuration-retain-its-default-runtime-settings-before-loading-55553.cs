// Task: Create a Configuration, retain its default runtime settings before loading local runtimeTest.svg,
//       then render to PNG with ImageSaveOptions and save the file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        const string inputPath = "runtimeTest.svg";
        const string outputPath = "output.png";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputPath))
        {
            string minimalSvg = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
                                "<rect width='200' height='200' fill='red'/>" +
                                "</svg>";
            File.WriteAllText(inputPath, minimalSvg);
        }

        // Create a configuration with default runtime settings.
        using (Configuration config = new Configuration())
        {
            // Load the SVG document using the configuration.
            using (SVGDocument document = new SVGDocument(inputPath, config))
            {
                // Prepare image save options (PNG is the default format).
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result.
                Converter.ConvertSVG(document, saveOptions, outputPath);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
