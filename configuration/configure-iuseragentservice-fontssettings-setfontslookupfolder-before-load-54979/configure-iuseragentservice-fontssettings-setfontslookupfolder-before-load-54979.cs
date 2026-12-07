// Task: Configure IUserAgentService.FontsSettings.SetFontsLookupFolder before loading a local SVG, outline
//       its text with SVGSaveOptions.VectorizeText, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Services;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Use the system fonts folder so that at least one font is available
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

        // Create a configuration instance
        using (Configuration configuration = new Configuration())
        {
            // Obtain the user‑agent service from the configuration
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();

            // Configure the folder where fonts will be looked up
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the local SVG file using the configured environment
            using (SVGDocument document = new SVGDocument("input.svg", configuration))
            {
                // Prepare save options – enable text vectorization (outline text)
                SVGSaveOptions saveOptions = new SVGSaveOptions
                {
                    VectorizeText = true
                };

                // Save the modified SVG
                document.Save("output.svg", saveOptions);
            }
        }

        Console.WriteLine("Saved output.svg");
    }
}
