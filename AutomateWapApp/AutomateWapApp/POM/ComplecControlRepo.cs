using FlaUI.Core.AutomationElements;
using FlaUI.Core.AutomationElements.Scrolling;
using FlaUI.UIA3;
using FlaUI.Core.Definitions;

namespace AutomateWapApp.POM
{
    public class ComplexObjectRepository
    {
        private readonly Window mainWindow;

        public ComplexObjectRepository(Window mainWindow)
        {
            this.mainWindow = mainWindow;/*?? throw new ArgumentNullException(nameof(mainWindow));*/
        }

        public TabItem ComplexControlButton => mainWindow.FindFirstDescendant(cf => cf.ByName("Complex Controls").And(cf.ByControlType(ControlType.TabItem))).AsTabItem();
        public Tree tree => mainWindow.FindFirstDescendant(cf => cf.ByControlType(ControlType.Tree))?.AsTree();
        public AutomationElement gridElement => mainWindow.FindFirstDescendant(cf => cf.ByControlType(ControlType.DataGrid));
        public AutomationElement largeListScroll => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("LargeListView"));
    }

}
