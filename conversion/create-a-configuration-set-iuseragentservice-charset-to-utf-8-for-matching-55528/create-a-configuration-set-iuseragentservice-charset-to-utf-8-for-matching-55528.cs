// Task: Create a Configuration, set IUserAgentService.CharSet to UTF-8 for matching input bytes without
//       conflicting encoding declarations before loading local multilingual.svg, then render to PNG with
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
        // Create a sample multilingual SVG file (UTF‑8 encoded)
        const string svgFileName = "multilingual.svg";
        string svgContent =
            "<svg xmlns='http://www.w3.org/2000/svg' width='400' height='200'>" +
            "  <text x='10' y='40' font-size='24'>Hello, world!</text>" +               // English
            "  <text x='10' y='80' font-size='24'>こんにちは世界</text>" +               // Japanese
            "  <text x='10' y='120' font-size='24'>Привет, мир!</text>" +              // Russian
            "  <text x='10' y='160' font-size='24'>مرحبا بالعالم</text>" +               // Arabic
            "</svg>";
        File.WriteAllText(svgFileName, svgContent, Encoding.UTF8);

        // Configure the environment: set the primary charset to UTF‑8
        using (Configuration configuration = new Configuration())
        {
            // Obtain the user‑agent service from the configuration
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();

            // Ensure the document is parsed using UTF‑8 regardless of any internal declarations
            userAgentService.CharSet = "UTF-8";

            // Load the SVG document with the prepared configuration
            using (SVGDocument document = new SVGDocument(svgFileName, configuration))
            {
                // Prepare PNG save options (default format is PNG)
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and write the result to output.png
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
