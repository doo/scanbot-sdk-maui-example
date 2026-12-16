namespace ScanbotSdkExample.iOS
{
    /// <summary>
    /// Creates the app window for the UIKit scene lifecycle, which is required for apps built with the iOS 27 SDK or later.
    /// Registered in Info.plist under UIApplicationSceneManifest.
    /// </summary>
    [Register("SceneDelegate")]
    public class SceneDelegate : UIResponder, IUIWindowSceneDelegate
    {
        [Export("window")]
        public UIWindow Window { get; set; }

        [Export("scene:willConnectToSession:connectionOptions:")]
        public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
        {
            if (scene is not UIWindowScene windowScene)
                return;

            var controller = AppDelegate.CreateRootController();
            if (UIApplication.SharedApplication.Delegate is AppDelegate appDelegate)
            {
                appDelegate.Controller = controller;
            }

            Window = new UIWindow(windowScene)
            {
                RootViewController = controller
            };
            Window.MakeKeyAndVisible();
        }
    }
}
