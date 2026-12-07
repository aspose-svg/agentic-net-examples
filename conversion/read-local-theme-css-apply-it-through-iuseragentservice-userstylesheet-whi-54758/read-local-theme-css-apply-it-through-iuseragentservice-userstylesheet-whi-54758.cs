// Task: Read local theme CSS, apply it through IUserAgentService.UserStyleSheet while loading a local
//       diagram, and convert to PNG; save the resulting artifact to a local file.

// Program.cs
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
        // Prepare a simple theme CSS file if it does not exist.
        const string cssFileName = "theme.css";
        if (!File.Exists(cssFileName))
        {
            string sampleCss = @"
                .shape { fill: #ff6600; stroke: #222222; stroke-width: 2; }
                .label { font-family: Arial; font-size: 14px; fill: #333333; }
            ";
            File.WriteAllText(cssFileName, sampleCss);
        }

        // Read the CSS content.
        string userStyleSheet = File.ReadAllText(cssFileName);

        // Configure the environment and apply the user stylesheet.
        using (var configuration = new Configuration())
        {
            // Obtain the user‑agent service and set the stylesheet.
            var userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.UserStyleSheet = userStyleSheet;

            // Load the SVG document with the custom configuration.
            using (var document = new SVGDocument("input.svg", configuration))
            {
                // Set up image save options (PNG is the default format).
                var saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG.
                const string outputPath = "output.png";
                Converter.ConvertSVG(document, saveOptions, outputPath);

                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
