// Task: Create a Configuration, set IUserAgentService.CharSet to KOI8-R for matching input bytes without
//       conflicting encoding declarations before loading local russian.svg, then render to PNG with
//       ImageSaveOptions and save the file.

using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Services;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Register code page provider to enable KOI8-R encoding.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        const string inputFile = "russian.svg";
        const string outputFile = "output.png";

        // Create a simple SVG with Russian text if it does not already exist.
        if (!File.Exists(inputFile))
        {
            string svg = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                         "<text x='10' y='55' font-size='24'>Привет</text>" +
                         "</svg>";
            byte[] bytes = Encoding.GetEncoding("KOI8-R").GetBytes(svg);
            File.WriteAllBytes(inputFile, bytes);
        }

        // Configure the environment and set the character set.
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgent = configuration.GetService<IUserAgentService>();
            userAgent.CharSet = "KOI8-R";

            // Load the SVG document with the configuration that contains the charset setting.
            using (SVGDocument document = new SVGDocument(inputFile, configuration))
            {
                ImageSaveOptions saveOptions = new ImageSaveOptions(); // PNG is the default format.
                Converter.ConvertSVG(document, saveOptions, outputFile);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
