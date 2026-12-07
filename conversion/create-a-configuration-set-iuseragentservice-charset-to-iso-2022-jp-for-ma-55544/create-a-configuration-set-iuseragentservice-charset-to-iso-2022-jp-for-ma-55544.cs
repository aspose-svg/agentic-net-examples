// Task: Create a Configuration, set IUserAgentService.CharSet to ISO-2022-JP for matching input bytes
//       without conflicting encoding declarations before loading local japanese.svg, then render to PNG with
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
        // Register code page provider for ISO-2022-JP encoding
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        // Create a simple SVG containing Japanese characters and write it using the specified encoding.
        const string svgFile = "japanese.svg";
        string svgContent = @"<?xml version='1.0' encoding='ISO-2022-JP'?>
<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
  <text x='10' y='50' font-family='Arial' font-size='24'>こんにちは世界</text>
</svg>";
        File.WriteAllText(svgFile, svgContent, Encoding.GetEncoding("ISO-2022-JP"));

        // Prepare the output PNG file name.
        const string outputFile = "output.png";

        // Create a configuration and set the character set for the user‑agent service.
        using (Configuration configuration = new Configuration())
        {
            // Retrieve the IUserAgentService from the configuration.
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();
            if (userAgentService == null)
                throw new InvalidOperationException("Unable to obtain IUserAgentService.");

            // Set the charset to ISO‑2022‑JP as required.
            userAgentService.CharSet = "ISO-2022-JP";

            // Load the SVG document with the custom configuration.
            using (SVGDocument document = new SVGDocument(svgFile, configuration))
            {
                // Create default image save options (PNG format).
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG using the save options.
                Converter.ConvertSVG(document, saveOptions, outputFile);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
