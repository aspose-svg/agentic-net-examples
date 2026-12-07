// Task: Create a Configuration, set IUserAgentService.CharSet to UTF-16 for matching input bytes without
//       conflicting encoding declarations before loading local international.svg, then render to PNG with
//       ImageSaveOptions and save the file.

using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Create a simple SVG containing Unicode characters.
        // The file is written with UTF‑16 encoding (Unicode) to require the CharSet setting.
        const string svgFileName = "international.svg";
        string svgContent =
            "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
            "<text x='10' y='50' font-size='24'>Привет, 世界!</text>" + // Russian and Chinese
            "</svg>";

        // Write the SVG using UTF‑16 (Unicode) encoding.
        File.WriteAllText(svgFileName, svgContent, Encoding.Unicode);

        // Prepare the Aspose.SVG configuration.
        using (Configuration configuration = new Configuration())
        {
            // Retrieve the user‑agent service and set the character set to UTF‑16.
            var userAgentService = (IUserAgentService)configuration.GetService(typeof(IUserAgentService));
            userAgentService.CharSet = "UTF-16";

            // Load the SVG document with the configured environment.
            using (SVGDocument document = new SVGDocument(svgFileName, configuration))
            {
                // Set up image save options (PNG is default).
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG.
                const string outputFile = "output.png";
                Converter.ConvertSVG(document, saveOptions, outputFile);

                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
