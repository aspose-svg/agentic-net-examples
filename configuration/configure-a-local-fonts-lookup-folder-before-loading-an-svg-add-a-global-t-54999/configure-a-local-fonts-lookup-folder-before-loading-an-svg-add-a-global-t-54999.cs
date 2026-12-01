// Task: Configure a local fonts lookup folder before loading an SVG, add a global text CSS rule, outline the
//       text with SVGSaveOptions.VectorizeText, and save SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Use the OS fonts folder (contains .ttf/.otf files) as the lookup directory
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        if (string.IsNullOrWhiteSpace(fontsFolder) || !Directory.Exists(fontsFolder))
        {
            // Fallback to a local "fonts" folder if the system path is unavailable
            fontsFolder = "fonts";
            Directory.CreateDirectory(fontsFolder);
        }

        // Create a configuration instance and set the fonts lookup folder
        using (Configuration configuration = Configuration.Create())
        {
            var userAgent = configuration.GetService<IUserAgentService>();
            userAgent.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the custom configuration
            using (SVGDocument document = new SVGDocument("input.svg", configuration))
            {
                // Add a global CSS rule that outlines all text elements
                var styleElement = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
                styleElement.TextContent = "text { stroke: black; fill: none; stroke-width: 1; }";
                document.RootElement.AppendChild(styleElement);

                // Enable text vectorization
                var saveOptions = new SVGSaveOptions
                {
                    VectorizeText = true
                };

                // Save the modified SVG
                string outputPath = "output.svg";
                document.Save(outputPath, saveOptions);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
