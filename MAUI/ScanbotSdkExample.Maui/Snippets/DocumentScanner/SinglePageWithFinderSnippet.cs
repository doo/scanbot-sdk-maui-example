using ScanbotSDK.MAUI;
using ScanbotSDK.MAUI.Document;
using ScanbotSDK.MAUI.Common;
using ScanbotSDK.MAUI.Core.Geometry;

namespace ScanbotSdkExample.Maui.Snippets.DocumentScanner;

public static class SinglePageWithFinderSnippet
{
    private static async Task StartScannerAsync()
    {
        // Create the default configuration object.
        var configuration = new DocumentScanningFlow();

        // Set the visibility of the view finder.
        configuration.Screens.Camera.ViewFinder.Visible = true;

        // Create the instance of the style, either `FinderCorneredStyle` or `FinderStrokedStyle`.
        var style = new FinderCorneredStyle
        {
            StrokeColor = new ColorValue("#FFFFFFFF"),
            StrokeWidth = 3.0,
            CornerRadius = 10.0
        };

        // Set the configured style.
        configuration.Screens.Camera.ViewFinder.Style = style;

        // Set the desired aspect ratio of the view finder.
        configuration.Screens.Camera.ViewFinder.AspectRatio = new AspectRatio { Width = 4.0, Height = 5.0 };

        // Set the overlay color.
        configuration.Screens.Camera.ViewFinder.OverlayColor = new ColorValue("#26000000");

        // Set the page limit.
        configuration.OutputSettings.PagesScanLimit = 1;

        // Show the introduction screen automatically when the scanner starts.
        configuration.Screens.Camera.Introduction.ShowAutomatically = true;

        // Disable the acknowledgment screen.
        configuration.Screens.Camera.Acknowledgement.AcknowledgementMode = AcknowledgementMode.None;

        // Disable the review screen.
        configuration.Screens.Review.Enabled = false;

        // Launch the scanner
        var result = await ScanbotSDKMain.Document.StartScannerAsync(configuration);
        if (!result.IsSuccess)
        {
            // Indicates failure in the operation. Please access the Exception object returned in `result.Error`
            return;
        }
        
        // Handle the document.
        var scannedDocument = result.Value;
    }
}