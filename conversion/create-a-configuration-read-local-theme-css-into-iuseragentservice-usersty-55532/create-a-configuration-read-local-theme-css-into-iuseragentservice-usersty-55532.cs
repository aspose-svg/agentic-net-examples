// Task: Create a Configuration, read local theme.css into IUserAgentService.UserStyleSheet before loading
//       local chart.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Create a simple CSS file (theme.css) that will be applied as a user stylesheet.
        const string cssPath = "theme.css";
        File.WriteAllText(cssPath,
            "rect { fill: #ff0000; } " +
            ".myClass { stroke: #00ff00; stroke-width: 2; }");

        // Create a minimal SVG file (chart.svg) to be rendered.
        const string svgPath = "chart.svg";
        string svgContent =
            "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
            "<rect id='r1' width='100' height='100' x='10' y='10' class='myClass'/>" +
            "<circle cx='150' cy='150' r='40'/>" +
            "</svg>";
        File.WriteAllText(svgPath, svgContent);

        // Read the CSS content.
        string userStyleSheet = File.ReadAllText(cssPath);

        // Set up the Aspose.SVG configuration and apply the user stylesheet.
        using (var configuration = new Configuration())
        {
            var userAgent = configuration.GetService<IUserAgentService>();
            userAgent.UserStyleSheet = userStyleSheet;

            // Load the SVG document with the configured environment.
            using (var document = new SVGDocument(svgPath, configuration))
            {
                // Prepare image save options (PNG is the default format).
                var saveOptions = new ImageSaveOptions();

                // Render the SVG to PNG and save the result.
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
