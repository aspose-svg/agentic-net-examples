// Task: Create a Configuration, set IUserAgentService.CharSet to GB18030 for matching input bytes without
//       conflicting encoding declarations before loading local chinese.svg, then render to PNG with
//       ImageSaveOptions and save the file.

using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Ensure GB18030 encoding is available
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        // Create a simple SVG containing Chinese characters if it does not exist
        const string svgFileName = "chinese.svg";
        if (!File.Exists(svgFileName))
        {
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"50\">" +
                                "<text x=\"10\" y=\"30\" font-family=\"Arial\" font-size=\"24\">中文测试</text>" +
                                "</svg>";
            File.WriteAllText(svgFileName, svgContent, Encoding.GetEncoding("GB18030"));
        }

        // Create a configuration instance and set the character set
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.CharSet = "GB18030";

            // Load the SVG document with the configured environment
            using (SVGDocument document = new SVGDocument(svgFileName, configuration))
            {
                // Prepare image save options (PNG is the default format)
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
