// Task: Create a Configuration, set IUserAgentService.CharSet to Windows-1252 for matching input bytes
//       without conflicting encoding declarations before loading local historic.svg, then render to PNG with
//       ImageSaveOptions and save the file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        const string inputPath = "historic.svg";
        const string outputPath = "output.png";

        // Ensure the source SVG exists; create a minimal example if it does not.
        if (!File.Exists(inputPath))
        {
            string sampleSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='400' height='300'>
                                    <rect width='400' height='300' fill='lightgray'/>
                                    <text x='200' y='150' font-size='24' text-anchor='middle' fill='black'>Historic SVG</text>
                                 </svg>";
            File.WriteAllText(inputPath, sampleSvg);
        }

        // Create a configuration instance and set the character set before loading the document.
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgent = configuration.GetService<IUserAgentService>();
            userAgent.CharSet = "Windows-1252";

            // Load the SVG document with the custom configuration.
            using (SVGDocument document = new SVGDocument(inputPath, configuration))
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
