using FlaUI.Core.AutomationElements;
using FlaUI.Core.AutomationElements.Scrolling;
using FlaUI.UIA3;
using FlaUI.Core.Definitions;

namespace AutomateWapApp.POM
{
    public class ObjectRepository
    {
        private readonly Window mainWindow;

        public ObjectRepository(Window mainWindow)
        {
            this.mainWindow = mainWindow;
        }

        // Login elements
        public TextBox LoginName => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("TextBox"))?.AsTextBox();
        public TextBox Password => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("PasswordBox"))?.AsTextBox();

        // Dropdown elements
        public ComboBox TextDropDown => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("EditableCombo"))?.AsComboBox();

        // ListBox elements
        public ListBox ListBoxItem => mainWindow.FindFirstDescendant(cf => cf.ByName("ListBox Item #1"))?.AsListBox();

        // Checkbox and RadioButton elements
        public CheckBox SimpleCheckBox => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("SimpleCheckBox"))?.AsCheckBox();
        public CheckBox ThreeStateCheckBox => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("ThreeStateCheckBox"))?.AsCheckBox();
        public RadioButton RadioButton1 => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("RadioButton1"))?.AsRadioButton();
        public RadioButton RadioButton2 => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("RadioButton2"))?.AsRadioButton();

        // Slider elements
        public Slider Slider => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("Slider"))?.AsSlider();

        // Invoke me Btn
        public Button InvokeBtn => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("InvokableButton")).AsButton();
        //Vertical scrollbar
        public VerticalScrollBar VerticalScrollBar => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("VerticalScrollBar")).AsVerticalScrollBar();
        //Horizontal Scrollbar
        public HorizontalScrollBar HorizontalScrollBar => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("HorizontalScrollBar")).AsHorizontalScrollBar();
        //Popup Toggle1
        public Button ToggleButton => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("PopupToggleButton1")).AsButton();
        //PopUp checkbox
        public CheckBox PopUpCheckBox => mainWindow.FindFirstDescendant(cf => cf.ByName("This is a popup").And(cf.ByClassName("CheckBox"))).AsCheckBox();

    }
}