// Task: Load a local SVG, read a local CSS theme, set IUserAgentService.UserStyleSheet before document
//       loading, and convert to PNG; save the resulting artifact to a local file.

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
        // -----------------------------------------------------------------
        // 1. Create a CSS theme file (theme.css) with sample style rules.
        // -----------------------------------------------------------------
        const string cssFileName = "theme.css";
        const string cssContent = @"
            /* Sample theme */
            .shape { fill: #ffcc00; stroke: #333333; stroke-width: 1; }
            text { fill: #006600; font-size: 14px; }
        ";
        File.WriteAllText(cssFileName, cssContent);

        // -----------------------------------------------------------------
        // 2. Read the CSS theme content.
        // -----------------------------------------------------------------
        string userStyleSheet = File.ReadAllText(cssFileName);

        // -----------------------------------------------------------------
        // 3. Configure the environment and set the user style sheet.
        // -----------------------------------------------------------------
        using (var configuration = new Configuration())
        {
            // Obtain the user‑agent service from the configuration.
            var userAgentService = configuration.GetService<IUserAgentService>();
            // Apply the CSS theme before loading the SVG document.
            userAgentService.UserStyleSheet = userStyleSheet;

            // -----------------------------------------------------------------
            // 4. Load the SVG document with the configured environment.
            // -----------------------------------------------------------------
            using (var document = new SVGDocument("input.svg", configuration))
            {
                // -----------------------------------------------------------------
                // 5. Prepare image save options (PNG is the default format).
                // -----------------------------------------------------------------
                var saveOptions = new ImageSaveOptions(); // PNG by default

                // -----------------------------------------------------------------
                // 6. Convert the SVG to PNG and save the result.
                // -----------------------------------------------------------------
                const string outputFile = "output.png";
                Converter.ConvertSVG(document, saveOptions, outputFile);

                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
