using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using FlaUI.Core.Definitions;



namespace TestProject3
{
    
    [SetUpFixture]
    public class BaseClass
    {
        public static Application app;
        public static UIA3Automation automation;
        public static Window mainWindow;
        public static string appPath = @"C:\Users\ramesh\OneDrive\Desktop\FlaUI\FlaUI-master\FlaUI-master\src\TestApplications\WpfApplication\bin\WpfApplication.exe";

        [OneTimeSetUp]
        public void GlobalSetup()
        {
            TestContext.Progress.WriteLine("Starting application for test suite...");

            app = Application.Launch(appPath);
            automation = new UIA3Automation();

            mainWindow = Retry.WhileNull(() => app.GetMainWindow(automation),TimeSpan.FromSeconds(5)).Result;
            if (mainWindow != null)
            {
                mainWindow?.Patterns.Window.Pattern.SetWindowVisualState(WindowVisualState.Maximized);
                TestContext.Progress.WriteLine("Window maximized");
            }
            else
            {
                TestContext.Progress.WriteLine("Could not maximize: mainWindow is null");
            }

            Assert.IsNotNull(mainWindow, "mainWindow failed to initialize");

            TestContext.Progress.WriteLine("App launched & automation initialized.");
        }

        [SetUp]
        public void BeforeEachTest()
        {
            TestContext.Progress.WriteLine($"--- Starting Test: {TestContext.CurrentContext.Test.Name} ---");
        }

        [TearDown]
        public void AfterEachTest()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;

            if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                CaptureScreenshot();
            }

            TestContext.Progress.WriteLine($"--- Test Finished: {status} ---");
        }

        [OneTimeTearDown]
        public void GlobalTeardown()
        {
            TestContext.Progress.WriteLine("Closing application...");

            automation?.Dispose();
            app?.Close();

            TestContext.Progress.WriteLine("App closed & resources disposed.");
        }

        public void CaptureScreenshot(string fileNamePrefix = "screenshot")
        {
            try
            {
                var window = app.GetMainWindow(automation);
                Assert.IsNotNull(window, "Main window is null — screenshot cannot be taken.");

                var img = window.Capture(); // RawImage object

                string file = Path.Combine(TestContext.CurrentContext.WorkDirectory,$"{fileNamePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

                img.Save(file);

                TestContext.WriteLine($"Screenshot saved: {file}");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Failed to capture screenshot: {ex.Message}");
                throw;
            }
        }

    }
}
