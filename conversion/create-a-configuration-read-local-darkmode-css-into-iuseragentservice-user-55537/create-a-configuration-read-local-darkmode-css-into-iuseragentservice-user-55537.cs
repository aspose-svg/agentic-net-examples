// Task: Create a Configuration, read local darkmode.css into IUserAgentService.UserStyleSheet before loading
//       local night.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Ensure the CSS file exists; create a simple stylesheet if it does not.
        const string cssPath = "darkmode.css";
        if (!File.Exists(cssPath))
        {
            string sampleCss = @"
svg { background-color: #000000; }
.shape { stroke: #ffffff; stroke-width: 2; }
";
            File.WriteAllText(cssPath, sampleCss);
        }

        // Read the CSS content.
        string cssContent = File.ReadAllText(cssPath);

        // Ensure the SVG file exists; create a minimal example if it does not.
        const string svgPath = "night.svg";
        if (!File.Exists(svgPath))
        {
            string sampleSvg = @"
<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='black' />
  <circle cx='100' cy='100' r='50' class='shape' fill='gray' />
</svg>";
            File.WriteAllText(svgPath, sampleSvg);
        }

        // Create a configuration and apply the user stylesheet.
        using (var configuration = new Configuration())
        {
            var userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.UserStyleSheet = cssContent;

            // Load the SVG document with the configuration that contains the stylesheet.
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
