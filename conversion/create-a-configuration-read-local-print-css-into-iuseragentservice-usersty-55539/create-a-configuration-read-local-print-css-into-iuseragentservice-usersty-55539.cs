// Task: Create a Configuration, read local print.css into IUserAgentService.UserStyleSheet before loading
//       local brochure.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Ensure the CSS file exists – create a simple stylesheet if missing.
        const string cssPath = "print.css";
        if (!File.Exists(cssPath))
        {
            File.WriteAllText(cssPath,
                "/* Sample print stylesheet */\n" +
                "body { font-family: Arial, sans-serif; }\n" +
                ".title { font-size: 24pt; font-weight: bold; }\n");
        }

        // Ensure the SVG file exists – create a minimal brochure if missing.
        const string svgPath = "brochure.svg";
        if (!File.Exists(svgPath))
        {
            string svgContent =
                "<svg xmlns='http://www.w3.org/2000/svg' width='600' height='400'>\n" +
                "  <style>.title { fill: navy; }</style>\n" +
                "  <text x='50' y='80' class='title'>Brochure Title</text>\n" +
                "  <rect x='50' y='100' width='500' height='250' fill='lightgray' stroke='gray' stroke-width='2'/>\n" +
                "</svg>";
            File.WriteAllText(svgPath, svgContent);
        }

        // Output PNG file name.
        const string outputPath = "output.png";

        // Create a configuration and apply the user stylesheet before loading the SVG.
        using (var configuration = new Configuration())
        {
            // Obtain the user‑agent service and set the stylesheet content.
            var userAgent = configuration.GetService<IUserAgentService>();
            userAgent.UserStyleSheet = File.ReadAllText(cssPath);

            // Load the SVG document with the configured environment.
            using (var document = new SVGDocument(svgPath, configuration))
            {
                // Prepare image save options (PNG is the default format).
                var saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG using the save options.
                Converter.ConvertSVG(document, saveOptions, outputPath);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
