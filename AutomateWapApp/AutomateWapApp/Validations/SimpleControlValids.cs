using AutomateWapApp.POM;
using AutomateWapApp.Reusables;
using FlaUI.Core.Definitions;
using TestProject3;

namespace AutomateWapApp.Validations
{
    [TestFixture]
    public class Tests : BaseClass
    {
        private ObjectRepository simpleControlrepo;
        private Reuseables utils;

        [SetUp]
        public void TestSetup()
        {
            simpleControlrepo = new ObjectRepository(mainWindow);
            utils = new Reuseables(simpleControlrepo);
        }
        [Test, Order(1)]
        public void ValidateLogin()
        {
            utils.Highlight(simpleControlrepo.LoginName);
            if (!string.IsNullOrEmpty(simpleControlrepo.LoginName.Text))
            {
                simpleControlrepo.LoginName.Text = ""; // clear
            }
            simpleControlrepo.LoginName.Enter("TestUser");
            utils.Highlight(simpleControlrepo.Password);
            if (simpleControlrepo.Password != null)
            {
                simpleControlrepo.Password.Text = "";
            }
            simpleControlrepo.Password.Enter("NoName121");
        }
        [Test, Order(2)]
        public void ValidateTypesOfDropdowns()
        {
            utils.Highlight(simpleControlrepo.TextDropDown);
            simpleControlrepo.TextDropDown.EditableText = "Item 1";
            simpleControlrepo.TextDropDown.Select("Item 2");
            simpleControlrepo.TextDropDown.Select(2);

        }
        [Test, Order(3)]
        public void EnableItem()
        {
            utils.Highlight(simpleControlrepo.ListBoxItem);
            simpleControlrepo.ListBoxItem.Click();
            bool isEnabled = simpleControlrepo.ListBoxItem.IsEnabled;
            Assert.True(isEnabled, "the listbox is not enabled");
        }
        [Test,Order(4)]
        public void ValidateChekbox_RadioBtn()
        {
            utils.Highlight(simpleControlrepo.SimpleCheckBox);
            if (!simpleControlrepo.SimpleCheckBox.IsChecked.Value)
            {
                simpleControlrepo.SimpleCheckBox.Toggle();
                Assert.True(simpleControlrepo.SimpleCheckBox.IsChecked, "checkbox is checked");
            }
            else
            {
                Assert.True(simpleControlrepo.SimpleCheckBox.IsChecked, "checkbox is not checked");
                simpleControlrepo.SimpleCheckBox.Toggle();
            }
            //validate 3 way checkbox ThreeStateCheckBox
            // Step 1: Start (whatever current state)
            ToggleState initialState = simpleControlrepo.ThreeStateCheckBox.ToggleState;
            // Step 2: Toggle 1 - Checked
            utils.Highlight(simpleControlrepo.SimpleCheckBox);
            simpleControlrepo.ThreeStateCheckBox.Toggle();
            Assert.That(simpleControlrepo.ThreeStateCheckBox.ToggleState, Is.EqualTo(ToggleState.On), "Checkbox should be Checked after first toggle.");
            // Step 3: Toggle 2 - Indeterminate
            simpleControlrepo.ThreeStateCheckBox.Toggle();
            Assert.That(simpleControlrepo.ThreeStateCheckBox.ToggleState, Is.EqualTo(ToggleState.Indeterminate), "Checkbox should be Indeterminate after second toggle.");
            // Step 4: Toggle 3 - Unchecked
            simpleControlrepo.ThreeStateCheckBox.Toggle();
            Assert.That(simpleControlrepo.ThreeStateCheckBox.ToggleState, Is.EqualTo(ToggleState.Off), "Checkbox should return to Unchecked after third toggle.");

            //Radio Buttons
            // Step 1: Select RadioButton1
            simpleControlrepo.RadioButton1.IsChecked = true;
            Assert.IsTrue(simpleControlrepo.RadioButton1.IsChecked, "RadioButton1 should be selected.");
            Assert.IsFalse(simpleControlrepo.RadioButton2.IsChecked, "RadioButton2 should not be selected after selecting RadioButton1.");

            // Step 2: Select RadioButton2
            simpleControlrepo.RadioButton2.IsChecked = true;
            Assert.IsTrue(simpleControlrepo.RadioButton2.IsChecked, "RadioButton2 should be selected now.");
            Assert.IsFalse(simpleControlrepo.RadioButton1.IsChecked, "RadioButton1 should be unselected after selecting RadioButton2.");

        }
        [Test, Order(5)]
        public void Slider()
        {
            utils.Highlight(simpleControlrepo.Slider);
            // Get min and max
            double min = simpleControlrepo.Slider.Minimum;
            double max = simpleControlrepo.Slider.Maximum;

            double targetValue = 2;
            simpleControlrepo.Slider.Value = targetValue;
            Assert.That(simpleControlrepo.Slider.Value, Is.EqualTo(targetValue).Within(0.1), $"Slider should be set to {targetValue}");
        }
        [Test, Order(6)]
        public void InvokrButton() 
        {
            utils.Highlight(simpleControlrepo.InvokeBtn);
            if (!simpleControlrepo.InvokeBtn.Name.Equals("Invoked!"))
            {
                simpleControlrepo.InvokeBtn.Invoke();
                Assert.That(simpleControlrepo.InvokeBtn.Name.Equals("Invoked!"), "Button text should be invoked");
            }
        }
        [Test, Order(7)]
        public void PopupToggle()
        {
            utils.Highlight(simpleControlrepo.ToggleButton);
            var togglePattern = simpleControlrepo.ToggleButton.Patterns.Toggle.PatternOrDefault;            
            //click is not hapenning
            if (togglePattern != null)
            {
                // Toggle only if not already ON/Open
                if (togglePattern.ToggleState != ToggleState.On)
                {
                    togglePattern.Toggle();
                    TestContext.WriteLine("Popup opened");
                }
                else
                {
                    TestContext.WriteLine("Popup already open — not toggling again");
                }
            }
            else
            {
                // Fallback — just click
                simpleControlrepo.ToggleButton.Click();
                TestContext.WriteLine("TogglePattern not found — clicked instead");
            }
        }
    }
}