// Task: Create a Configuration before loading an SVG, set IUserAgentService.CharSet to match its input
//       encoding, load the local document with that configuration, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Path to the SVG file that will be loaded.
        string inputPath = "input.svg";
        // Desired output file.
        string outputPath = "output.svg";

        // Create a configuration instance before loading the document.
        using (Configuration configuration = new Configuration())
        {
            // Retrieve the user‑agent service from the configuration.
            object service = configuration.GetService(typeof(IUserAgentService));
            if (service == null)
                throw new InvalidOperationException("IUserAgentService is not available.");

            IUserAgentService userAgentService = (IUserAgentService)service;

            // Set the character set that matches the input file encoding.
            // The sample SVG is UTF‑8, so we set the CharSet accordingly.
            userAgentService.CharSet = "UTF-8";

            // Load the SVG document using the configuration that contains the charset setting.
            using (SVGDocument document = new SVGDocument(inputPath, configuration))
            {
                // Save the document back to SVG.
                document.Save(outputPath);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
