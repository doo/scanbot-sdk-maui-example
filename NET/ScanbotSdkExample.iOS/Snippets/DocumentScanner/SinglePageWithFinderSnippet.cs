using ScanbotSDK.iOS;
using ScanbotSdkExample.iOS.Utils;

namespace ScanbotSdkExample.iOS.Snippets.DocumentScanner;

public class SinglePageWithFinderSnippet : UIViewController
{
    public override void ViewDidLoad()
    {
        if (ScanbotSDKGlobal.IsLicenseValid)
        {
            LaunchDocumentScanner();
        }
    }

    private void LaunchDocumentScanner()
    {
        // Create the default configuration object.
        var configuration = new SBSDKUI2DocumentScanningFlow();
		
        // Set the visibility of the view finder.
        configuration.Screens.Camera.ViewFinder.Visible = true;
        
        // Create the instance of the style, either `SBSDKUI2FinderCorneredStyle` or `SBSDKUI2FinderStrokedStyle`.
        var style = new SBSDKUI2FinderCorneredStyle(strokeColor: new SBSDKUI2Color(colorString: "#FFFFFFFF"),
            strokeWidth: 3.0,
            cornerRadius: 10.0);
		
        // Set the configured style.
        configuration.Screens.Camera.ViewFinder.Style = style;
        
        // Set the desired aspect ratio of the view finder.
        configuration.Screens.Camera.ViewFinder.AspectRatio = new SBSDKAspectRatio(width: 4.0, height: 5.0);
        
        // Set the overlay color.
        configuration.Screens.Camera.ViewFinder.OverlayColor = new SBSDKUI2Color(colorString: "#26000000");
        
        // Set the page limit.
        configuration.OutputSettings.PagesScanLimit = 1;
        
        // Show the introduction screen automatically when the scanner starts.
        configuration.Screens.Camera.Introduction.ShowAutomatically = true;
        
        // Disable the acknowledgment screen.
        configuration.Screens.Camera.Acknowledgement.AcknowledgementMode = SBSDKUI2AcknowledgementMode.None;
        
        // Disable the review screen.
        configuration.Screens.Review.Enabled = false;

        try
        {
            // Launch the scanner view controller
            SBSDKUI2DocumentScannerController.PresentOn(viewController: this, configuration: configuration, error: out var presentationError, completion: DocumentScannerCompletion).GetOrThrow(presentationError);
        }
        catch (Exception e)
        {
            // handle the error thrown from the GetOrThrow(...) function, referenced by the PresentOn(...) error object. 
            Console.WriteLine(e);
        }
    }

    private void DocumentScannerCompletion(SBSDKUI2DocumentScannerController controller, SBSDKScannedDocument document, NSError error)
    {
        // check for error
        if (error != null)
        {
            // display error
            Alert.ValidateAndShowError(error);
            return;
        }

        // Handle the document result.
        var documentId = document.Uuid;
    }
}