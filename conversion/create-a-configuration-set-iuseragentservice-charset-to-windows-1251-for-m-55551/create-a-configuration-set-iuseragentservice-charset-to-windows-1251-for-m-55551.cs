// Task: Create a Configuration, set IUserAgentService.CharSet to Windows-1251 for matching input bytes
//       without conflicting encoding declarations before loading local cyrillic.svg, then render to PNG with
//       ImageSaveOptions and save the file.

using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Ensure the code page provider is available for Windows-1251 encoding
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        // Create a simple SVG containing Cyrillic text.
        // The file is written using Windows-1251 encoding to match the charset we will set.
        const string svgFileName = "cyrillic.svg";
        string svgContent =
            "<?xml version=\"1.0\" encoding=\"windows-1251\"?>\n" +
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"100\">\n" +
            "  <text x=\"10\" y=\"50\" font-family=\"Arial\" font-size=\"24\">Привет мир</text>\n" +
            "</svg>";
        File.WriteAllText(svgFileName, svgContent, Encoding.GetEncoding("windows-1251"));

        // Create a configuration instance and set the character set before loading the SVG.
        using (Configuration configuration = new Configuration())
        {
            // Obtain the user‑agent service from the configuration.
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();

            // Set the character set to Windows‑1251 so Cyrillic bytes are interpreted correctly.
            userAgentService.CharSet = "Windows-1251";

            // Load the SVG file using the configuration that contains the charset setting.
            using (SVGDocument document = new SVGDocument(svgFileName, configuration))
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
