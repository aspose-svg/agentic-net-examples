// Task: Create a Configuration, read local seasonal.css into IUserAgentService.UserStyleSheet before loading
//       local spring.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Ensure the CSS file exists.
        const string cssPath = "seasonal.css";
        if (!File.Exists(cssPath))
        {
            string sampleCss = @"
                .season { fill: #88CC88; stroke: #336633; stroke-width: 2; }
                text { font-family: Arial, sans-serif; font-size: 14px; fill: #333333; }
            ";
            File.WriteAllText(cssPath, sampleCss);
        }

        // Ensure the SVG file exists.
        const string svgPath = "spring.svg";
        if (!File.Exists(svgPath))
        {
            string sampleSvg = @"
                <svg xmlns='http://www.w3.org/2000/svg' width='400' height='300'>
                    <rect width='400' height='300' fill='lightblue' />
                    <circle cx='200' cy='150' r='80' class='season' />
                    <text x='200' y='260' text-anchor='middle'>Spring</text>
                </svg>";
            File.WriteAllText(svgPath, sampleSvg);
        }

        // Read the CSS content.
        string cssContent = File.ReadAllText(cssPath);

        // Create a configuration and apply the user style sheet.
        using (var configuration = new Configuration())
        {
            var userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.UserStyleSheet = cssContent;

            // Load the SVG document with the configured environment.
            using (var document = new SVGDocument(svgPath, configuration))
            {
                // Prepare image save options (PNG is the default format).
                var saveOptions = new ImageSaveOptions();

                // Render the SVG to a PNG file.
                const string outputPath = "output.png";
                Converter.ConvertSVG(document, saveOptions, outputPath);

                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
