# Output Files Not Included

The example [`create-a-configuration-read-local-minimal-css-into-iuseragentservice-users-55543.cs`](../create-a-configuration-read-local-minimal-css-into-iuseragentservice-users-55543.cs) produced this file, but it is not in this repository:

| File | Why it is not included |
|------|------------------------|
| `minimalFonts/AGENCYB.TTF` | a font file; fonts copied from Windows may not be redistributed |

The code itself is complete. Run the example and it creates the missing file with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Create a Configuration, read local minimal.css into IUserAgentService.UserStyleSheet, call IUserAgentService.FontsSettings.SetFontsLookupFolder for minimalFonts before loading local simple.svg, then render to PNG with ImageSaveOptions and save the file.
