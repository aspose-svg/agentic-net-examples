// Task: Create a Configuration, read local corporate.css into IUserAgentService.UserStyleSheet before
//       loading local report.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Ensure the CSS file exists – create a simple sample if it does not.
        const string cssPath = "corporate.css";
        if (!File.Exists(cssPath))
        {
            File.WriteAllText(cssPath,
                "/* Sample corporate style */\n" +
                ".title { font-size: 24px; fill: #003366; }\n" +
                ".highlight { fill: #FFCC00; }");
        }

        // Ensure the SVG file exists – create a minimal example if it does not.
        const string svgPath = "report.svg";
        if (!File.Exists(svgPath))
        {
            string svgContent =
                "<svg xmlns='http://www.w3.org/2000/svg' width='400' height='300'>\n" +
                "  <rect width='400' height='300' fill='lightgray'/>\n" +
                "  <text x='200' y='150' text-anchor='middle' class='title'>Report</text>\n" +
                "</svg>";
            File.WriteAllText(svgPath, svgContent);
        }

        // Read the CSS content.
        string cssContent = File.ReadAllText(cssPath);

        // Create a configuration and set the user style sheet.
        using (var configuration = new Configuration())
        {
            var userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.UserStyleSheet = cssContent;

            // Load the SVG document with the configured environment.
            using (var document = new SVGDocument(svgPath, configuration))
            {
                // Prepare image save options – PNG is the default format.
                var saveOptions = new ImageSaveOptions();

                // Render the SVG to a PNG file.
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
