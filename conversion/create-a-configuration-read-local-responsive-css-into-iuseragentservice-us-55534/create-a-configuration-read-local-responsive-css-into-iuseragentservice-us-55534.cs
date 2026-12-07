// Task: Create a Configuration, read local responsive.css into IUserAgentService.UserStyleSheet before
//       loading local dashboard.svg, then render to PNG with ImageSaveOptions and save the file.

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
        const string cssFileName = "responsive.css";
        if (!File.Exists(cssFileName))
        {
            File.WriteAllText(cssFileName,
                ".responsive { fill: #00AAFF; stroke: #003366; stroke-width: 2; }");
        }

        // Ensure the SVG file exists – create a minimal SVG if missing.
        const string svgFileName = "dashboard.svg";
        if (!File.Exists(svgFileName))
        {
            string minimalSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='400' height='300'>
  <rect width='400' height='300' fill='lightgray' />
  <text x='200' y='150' text-anchor='middle' font-size='24' class='responsive'>Dashboard</text>
</svg>";
            File.WriteAllText(svgFileName, minimalSvg);
        }

        // Read the CSS content.
        string userCss = File.ReadAllText(cssFileName);

        // Create a configuration and apply the user stylesheet.
        using (var configuration = new Configuration())
        {
            var userAgent = configuration.GetService<IUserAgentService>();
            userAgent.UserStyleSheet = userCss;

            // Load the SVG document with the configured environment.
            using (var document = new SVGDocument(svgFileName, configuration))
            {
                // Prepare image save options – PNG is the default format.
                var saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG.
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
