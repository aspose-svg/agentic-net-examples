// Task: Create a Configuration, read local gradient.css into IUserAgentService.UserStyleSheet before loading
//       local gradientDemo.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Ensure the CSS file exists – create a simple example if it does not.
        const string cssFileName = "gradient.css";
        if (!File.Exists(cssFileName))
        {
            File.WriteAllText(cssFileName,
                ".shape { fill: url(#linearGradient1); }" + Environment.NewLine +
                "#linearGradient1 { stop-color: red; }");
        }

        // Ensure the SVG file exists – create a minimal example if it does not.
        const string svgFileName = "gradientDemo.svg";
        if (!File.Exists(svgFileName))
        {
            string svgContent =
                "<svg width=\"200\" height=\"200\" xmlns=\"http://www.w3.org/2000/svg\">" +
                "  <defs>" +
                "    <linearGradient id=\"linearGradient1\">" +
                "      <stop offset=\"0%\" stop-color=\"red\" />" +
                "      <stop offset=\"100%\" stop-color=\"blue\" />" +
                "    </linearGradient>" +
                "  </defs>" +
                "  <rect id=\"rect1\" class=\"shape\" x=\"10\" y=\"10\" width=\"180\" height=\"180\" />" +
                "</svg>";
            File.WriteAllText(svgFileName, svgContent);
        }

        // Read the CSS content.
        string cssContent = File.ReadAllText(cssFileName);

        // Create a configuration instance.
        using (Configuration config = new Configuration())
        {
            // Obtain the user‑agent service from the configuration.
            IUserAgentService userAgent = config.GetService<IUserAgentService>();

            // Assign the CSS stylesheet to the user‑agent.
            userAgent.UserStyleSheet = cssContent;

            // Load the SVG document after the stylesheet has been set.
            using (SVGDocument document = new SVGDocument(svgFileName, config))
            {
                // Prepare image save options (PNG is the default format).
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result.
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
