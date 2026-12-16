using Android.Content;
using AndroidX.AppCompat.App;
using IO.Scanbot.Sdk.Ui_v2.Document;
using IO.Scanbot.Sdk.Ui_v2.Document.Configuration;

namespace ScanbotSdkExample.Droid.Snippets;

public class SinglePageSnippet : AppCompatActivity
{
    private IO.Scanbot.Sdk.ScanbotSDK _scanbotSdk;
    private const int ScanDocumentRequestCode = 001;

    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
		
        // Returns the singleton instance of the Sdk.
        _scanbotSdk = new IO.Scanbot.Sdk.ScanbotSDK(this);
		
        if (_scanbotSdk.LicenseInfo.IsValid)
        {
            LaunchDocumentScanner();
        }
    }

    private void LaunchDocumentScanner()
    {
        // Create the default configuration object.
        var configuration = new DocumentScanningFlow();
		
        // Set the page limit.
        configuration.OutputSettings.PagesScanLimit = 1;

        // Do not show the introduction screen automatically when the scanner starts.
        configuration.Screens.Camera.Introduction.ShowAutomatically = false;

        // Enable the acknowledgment screen.
        configuration.Screens.Camera.Acknowledgement.AcknowledgementMode = AcknowledgementMode.Always;

        // Disable the review screen.
        configuration.Screens.Review.Enabled = false;

        // Start the Document Scanner activity.
        var intent = DocumentScannerActivity.NewIntent(this, configuration);
        StartActivityForResult(intent, ScanDocumentRequestCode);
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent data)
    {
        base.OnActivityResult(requestCode, resultCode, data);
		
        // Check if the result was cancelled
        if (resultCode != Result.Ok)
        {
            return;
        }
        // Indicates that the cancel button was tapped.
        if (requestCode == ScanDocumentRequestCode)
        {
            // Handle the document result ("documentUuid").
            var documentUuid = data?.GetStringExtra(IO.Scanbot.Sdk.Ui_v2.Common.Activity.ActivityConstants
                .ExtraKeyRtuResult);
        }
    }
}