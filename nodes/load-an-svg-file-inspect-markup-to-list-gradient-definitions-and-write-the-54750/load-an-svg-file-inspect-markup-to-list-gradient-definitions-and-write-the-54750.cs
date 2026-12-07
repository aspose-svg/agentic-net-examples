// Task: Load an SVG file, inspect markup to list gradient definitions, and write the list to a JSON file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Dom;

namespace GradientLister
{
    // Simple DTO for JSON output
    class GradientInfo
    {
        public string Id { get; set; }
        public string Type { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // Path to the SVG file (present in the working directory)
            const string svgPath = "input.svg";

            // Load the SVG document
            using (SVGDocument document = new SVGDocument(svgPath))
            {
                // Collect gradient definitions
                List<GradientInfo> gradients = new List<GradientInfo>();

                // Select both linear and radial gradients
                foreach (Element element in document.QuerySelectorAll("linearGradient, radialGradient"))
                {
                    // Retrieve the gradient's id attribute (may be empty)
                    string id = element.GetAttribute("id") ?? string.Empty;

                    // Determine the gradient type by its runtime class
                    string type = element is SVGLinearGradientElement
                        ? "linear"
                        : element is SVGRadialGradientElement
                            ? "radial"
                            : "unknown";

                    gradients.Add(new GradientInfo { Id = id, Type = type });
                }

                // Serialize the list to JSON (indented for readability)
                string json = JsonSerializer.Serialize(gradients, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to a file in the working directory
                const string jsonPath = "gradients.json";
                File.WriteAllText(jsonPath, json);

                Console.WriteLine($"Saved {jsonPath}");
            }
        }
    }
}
