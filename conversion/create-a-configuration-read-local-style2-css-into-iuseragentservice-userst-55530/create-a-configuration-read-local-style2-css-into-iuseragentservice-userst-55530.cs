// Task: Create a Configuration, read local style2.css into IUserAgentService.UserStyleSheet, set
//       IUserAgentService.CharSet to ISO-8859-1 for matching input bytes without conflicting encoding
//       declarations before loading local complex.svg, then render to PNG with ImageSaveOptions and save the
//       file.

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
        // Ensure a sample CSS file exists
        const string cssFile = "style2.css";
        if (!File.Exists(cssFile))
        {
            File.WriteAllText(cssFile,
                "/* Sample user stylesheet */\n" +
                "rect { fill: #4A90E2; }\n" +
                ".highlight { stroke: #FF6600; stroke-width: 2; }\n");
        }

        // Ensure a sample SVG file exists
        const string svgFile = "complex.svg";
        if (!File.Exists(svgFile))
        {
            // Minimal but valid SVG content with a few elements
            string svgContent =
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"400\" height=\"300\">\n" +
                "  <style>.shape { stroke:#222222; stroke-width:2; }</style>\n" +
                "  <rect id=\"rect1\" class=\"shape\" x=\"10\" y=\"10\" width=\"100\" height=\"50\" fill=\"red\" />\n" +
                "  <circle id=\"circle1\" class=\"shape\" cx=\"200\" cy=\"150\" r=\"40\" fill=\"green\" />\n" +
                "  <text id=\"text1\" x=\"20\" y=\"200\" font-size=\"24\">Sample</text>\n" +
                "</svg>";
            File.WriteAllText(svgFile, svgContent);
        }

        // Read the CSS content
        string userCss = File.ReadAllText(cssFile);

        // Create a configuration and set up the user‑agent service
        using (Configuration configuration = new Configuration())
        {
            // Obtain the user‑agent service from the configuration
            IUserAgentService userAgent = configuration.GetService<IUserAgentService>();

            // Apply the external stylesheet (raw CSS string, not a file path)
            userAgent.UserStyleSheet = userCss;

            // Force ISO‑8859‑1 character set to match the input file encoding
            userAgent.CharSet = "ISO-8859-1";

            // Load the SVG document with the configured environment
            using (SVGDocument document = new SVGDocument(svgFile, configuration))
            {
                // Prepare image save options (PNG is the default format)
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Render the SVG to a PNG file
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
