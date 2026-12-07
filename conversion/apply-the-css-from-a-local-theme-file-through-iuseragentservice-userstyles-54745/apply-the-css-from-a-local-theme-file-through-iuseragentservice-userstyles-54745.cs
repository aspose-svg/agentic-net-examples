// Task: Apply the CSS from a local theme file through IUserAgentService.UserStyleSheet when loading a chart
//       document and convert to PNG; save the resulting artifact to a local file.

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
        const string themePath = "theme.css";
        if (!File.Exists(themePath))
        {
            string sampleCss = @"
                .shape { fill: #ff6600; stroke: #222222; stroke-width: 2; }
                .label { font-family: Arial; font-size: 14px; fill: #333333; }
            ";
            File.WriteAllText(themePath, sampleCss);
        }

        // Read the CSS content.
        string userCss = File.ReadAllText(themePath);

        // Configure the environment and apply the user stylesheet.
        using (var configuration = new Configuration())
        {
            // Obtain the user agent service and set the custom stylesheet.
            var userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.UserStyleSheet = userCss;

            // Load the SVG document (e.g., a chart) with the configured environment.
            using (var document = new SVGDocument("input.svg", configuration))
            {
                // Prepare image save options (PNG is default).
                var saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG, applying the custom CSS.
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
