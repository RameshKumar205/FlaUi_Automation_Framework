using AutomateWapApp.POM;
using FlaUI.Core.AutomationElements;
using TestProject3;

namespace AutomateWapApp.Reusables
{
    public class Reuseables
    {
        private readonly ComplexObjectRepository complexRepo;
        private readonly ObjectRepository simpleControlrepo;
        public Reuseables(ComplexObjectRepository repo)
        {
            complexRepo = repo;
        }
        public Reuseables(ObjectRepository simpleRepo)
        {
            simpleControlrepo = simpleRepo;
        }
        public void Highlight(AutomationElement element, int milliseconds = 800)
        {
            if (element != null)
            {
                element.DrawHighlight();
                Thread.Sleep(milliseconds);
            }
        }
        public void SelectComplexTabButton()
        {
            var tabButton = complexRepo.ComplexControlButton;
            Assert.IsNotNull(tabButton, "Complex Controls Tab not found!");

            bool isSelected = tabButton.Patterns.SelectionItem.Pattern.IsSelected.Value;

            if (!isSelected)
            {
                tabButton.Select();
            }

            TestContext.WriteLine("Complex Controls Tab selected successfully");
        }

    }
}
