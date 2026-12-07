// Task: Create a Configuration, read local style1.css into IUserAgentService.UserStyleSheet before loading
//       local diagram.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Create a simple CSS file (style1.css)
        const string cssPath = "style1.css";
        File.WriteAllText(cssPath,
            "rect { fill: green; } " +
            ".myClass { stroke: blue; stroke-width: 2; }");

        // Create a simple SVG file (diagram.svg)
        const string svgPath = "diagram.svg";
        string svgContent =
            "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
            "  <rect id='r1' x='20' y='20' width='160' height='160' class='myClass'/>" +
            "</svg>";
        File.WriteAllText(svgPath, svgContent);

        // Read the CSS content
        string userCss = File.ReadAllText(cssPath);

        // Set up configuration with the user style sheet
        using (var configuration = new Configuration())
        {
            var userAgent = configuration.GetService<IUserAgentService>();
            userAgent.UserStyleSheet = userCss; // apply the CSS to the document

            // Load the SVG document using the configuration
            using (var document = new SVGDocument(svgPath, configuration))
            {
                // Prepare image save options (PNG is default)
                var saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
