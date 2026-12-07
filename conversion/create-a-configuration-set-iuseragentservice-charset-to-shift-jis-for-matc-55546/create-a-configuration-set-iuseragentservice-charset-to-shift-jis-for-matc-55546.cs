// Task: Create a Configuration, set IUserAgentService.CharSet to Shift_JIS for matching input bytes without
//       conflicting encoding declarations before loading local japaneseLegacy.svg, then render to PNG with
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
        const string inputPath = "japaneseLegacy.svg";
        const string outputPath = "output.png";

        // Register code page provider to enable Shift_JIS encoding.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        // Create a simple SVG with Japanese text if it does not exist.
        if (!File.Exists(inputPath))
        {
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
  <text x='10' y='50' font-family='Arial' font-size='24'>こんにちは世界</text>
</svg>";
            Encoding shiftJis = Encoding.GetEncoding("shift_jis");
            File.WriteAllText(inputPath, svgContent, shiftJis);
        }

        // Configure the environment and set the character set.
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgent = configuration.GetService<IUserAgentService>();
            userAgent.CharSet = "Shift_JIS";

            // Load the SVG document with the configured environment.
            using (SVGDocument document = new SVGDocument(inputPath, configuration))
            {
                // Prepare image save options (PNG is the default format).
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert SVG to PNG.
                Converter.ConvertSVG(document, saveOptions, outputPath);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
