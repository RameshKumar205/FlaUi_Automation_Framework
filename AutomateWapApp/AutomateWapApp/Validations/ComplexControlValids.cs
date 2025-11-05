using AutomateWapApp.POM;
using AutomateWapApp.Reusables;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using TestProject3;

namespace AutomateWapApp.Validations
{
    [TestFixture]
    public class ComplexTests : BaseClass
    {
        private ComplexObjectRepository complexRepo;
        private Reuseables utils;

        [SetUp]
        public void TestSetup()
        {
            complexRepo = new ComplexObjectRepository(mainWindow);
            utils = new Reuseables(complexRepo);
        }        
        [Test, Order(1)]
        //Automating trees
        public void ExpandAllTreeItems()
        {
             utils.SelectComplexTabButton();
            // Find the Tree control
            
            utils.Highlight(complexRepo.tree);
            Assert.NotNull(complexRepo.tree, " Tree control not found.");

            // Get all top-level items (like Lvl1 a, Lvl1 b)
            var rootItems = complexRepo.tree.Items;
            Console.WriteLine($"Found {rootItems.Length} root nodes.");

            // Expand all recursively
            foreach (var item in rootItems)
            {
                ExpandTreeItemRecursively(item);
            }
        }
        private void ExpandTreeItemRecursively(TreeItem item)
        {
            // Expand if possible
            if (item.Patterns.ExpandCollapse.IsSupported)
            {
                utils.Highlight(item);
                var pattern = item.Patterns.ExpandCollapse.Pattern;
                if (pattern != null)
                {
                    var state = pattern.ExpandCollapseState.Value;

                    if (state != ExpandCollapseState.Expanded && state != ExpandCollapseState.LeafNode)
                    {
                        pattern.Expand();
                    }
                }
            }

            // Wait briefly for children to load
            Thread.Sleep(300);

            //// Recurse into children
            var children = item.Items;
            foreach (var child in children)
            {
                ExpandTreeItemRecursively(child);
            }
        }
        private string GetCellText(AutomationElement cell)
        {
            // Try ValuePattern
            var valuePattern = cell.Patterns.Value.PatternOrDefault;
            if (valuePattern != null && valuePattern.Value != null)
                return valuePattern.Value.Value?.Trim() ?? "";

            // Try TextPattern
            var textPattern = cell.Patterns.Text.PatternOrDefault;
            if (textPattern != null)
                return textPattern.DocumentRange.GetText(-1)?.Trim() ?? "";

            // Fallback to Name
            return cell.Name?.Trim() ?? "";
        }
        [Test, Order(2)]
        public void AutomateListViewStyledGrid()
        {
            var mainWindow = app.GetMainWindow(automation);
            utils.SelectComplexTabButton();

            
            utils.Highlight(complexRepo.gridElement);
            Assert.IsNotNull(complexRepo.gridElement, "DataGrid/ListView not found!");

            TestContext.WriteLine("Grid Found");

            var list =complexRepo.gridElement.AsListBox();
            Assert.IsNotNull(list, "Could not cast to ListBox/ListView");

            var rows = list.Items;
            TestContext.WriteLine($"Total Rows: {rows.Length}");

            var gridPattern =complexRepo.gridElement.Patterns.Grid.Pattern;
            int rowCount = gridPattern.RowCount.Value;
            int colCount = gridPattern.ColumnCount.Value;
            TestContext.WriteLine($"Rows: {rowCount}, Cols: {colCount}");

            TestContext.WriteLine("\nGrid Data:");
            for (int r = 0; r < rowCount; r++)
            {
                for (int c = 0; c < colCount; c++)
                {
                    var cell = gridPattern.GetItem(r, c).AsTextBox();
                    string text = GetCellText(cell);
                    utils.Highlight(cell);
                    TestContext.Write($"{text} ");
                }
                TestContext.WriteLine("");
            }

            TestContext.WriteLine("\nClicking all rows...");
            foreach (var row in rows)
            {
                TestContext.WriteLine($"Click row -> {row.Text}");
                utils.Highlight(row);
                row.Select();
                Thread.Sleep(300);
            }

        }
        [Test, Order(3)]
        public void AutomateLargeScrollableList()
        {
            var mainWindow = app.GetMainWindow(automation);
            utils.SelectComplexTabButton();
            // Find the DataGrid/ListView with scroll
            
            utils.Highlight(complexRepo.largeListScroll);
            var gridPattern = complexRepo.largeListScroll.Patterns.Grid.Pattern;
            int rowCount = gridPattern.RowCount.Value;
            int colCount = gridPattern.ColumnCount.Value;

            TestContext.WriteLine($"Rows: {rowCount}, Cols: {colCount}");
            TestContext.WriteLine("Reading & scrolling...\n");

            var scrollPattern = complexRepo.largeListScroll.Patterns.Scroll.PatternOrDefault;
            bool canScroll = scrollPattern != null && scrollPattern.VerticallyScrollable.Value;

            for (int r = 0; r < rowCount; r++)
            {
                // Scroll if needed (for large lists)
                if (canScroll && r > 0)
                {
                    utils.Highlight(complexRepo.largeListScroll);
                    ScrollDown(complexRepo.largeListScroll);
                }

                // Print row data
                string rowData = "";
                for (int c = 0; c < colCount; c++)
                {
                    var cell = gridPattern.GetItem(r, c);
                    utils.Highlight(cell);
                    rowData += GetCellText(cell) + " ";
                }

                TestContext.WriteLine(rowData.Trim());

                // Click row if needed
                try
                {
                    var rowItem = gridPattern.GetItem(r, 0).Parent.AsListBoxItem();
                    utils.Highlight(rowItem);
                    rowItem?.Select();
                }
                catch { /* Some rows may not be clickable until scrolled */ }
            }

            TestContext.WriteLine("\nCompleted Grid Scroll & Read");
        }
        private void ScrollDown(AutomationElement grid)
        {
            var scrollPattern = grid.Patterns.Scroll.PatternOrDefault;
            if (scrollPattern == null)
            {
                TestContext.WriteLine("Scroll pattern not supported.");
            }
            else if (!scrollPattern.VerticallyScrollable.Value)
            {
                TestContext.WriteLine("Grid is not vertically scrollable.");
            }
            else
            {
                // Scroll one small step vertically:
                scrollPattern.Scroll(ScrollAmount.NoAmount, ScrollAmount.SmallIncrement);

                // Or to scroll to bottom:
                // scrollPattern.SetScrollPercent(scrollPattern.HorizontalScrollPercent.Value, 100);
            }

        }
    }
}

