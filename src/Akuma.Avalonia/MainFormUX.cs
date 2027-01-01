using System;
using Aku;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using TaskList = Akuma.Model.TaskList;

namespace Akuma
{
    public class MainFormUX : AkuForm
    {
        private const Int32 DefaultWidth = 169;
        private const Int32 ExpandedWidth = 613;

        private readonly TextBlock lblTime = new TextBlock { Foreground = Brushes.White, Margin = new Thickness(28, 28, 0, 0), Height = 82 };
        private readonly ComboBox cmbTaskList = new ComboBox { DisplayMemberBinding = CompiledBinding.Create((TaskList list) => list.Title), HorizontalAlignment = HorizontalAlignment.Stretch };
        private readonly TextBox txtTask = new TextBox { PlaceholderText = "What you are doing ?" };
        private readonly TableView dgvTask = new TableView { Background = Brushes.White, Margin = new Thickness(12) };
        private readonly Button lnkStart = CreateLink("Start");
        private readonly Button lnkExpand = CreateLink("Expand");
        private readonly Button lnkExit = CreateLink("Exit");
        private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        private DateTime startTime;
        private Boolean isExpanded;

        private String SelectedListId => ((TaskList)cmbTaskList.SelectedItem)?.Id;

        public MainFormUX() : base(AkuColor.DialogBeginColor, AkuColor.DialogEndColor)
        {
            Title = "Akuma";
            Width = DefaultWidth;
            Height = 249;

            AddColumn("Title", CompiledBinding.Create((Model.Task task) => task.Title));
            AddColumn("TotalTime", CompiledBinding.Create((Model.Task task) => task.TotalTime));
            AddColumn("Timespan", CompiledBinding.Create((Model.Task task) => task.TimeSpan));
            dgvTask.ContextMenu = new ContextMenu { ItemsSource = new[] { CreateExportMenu() } };

            var links = new DockPanel { LastChildFill = false, Children = { lnkExpand, lnkExit } };
            DockPanel.SetDock(lnkExit, Dock.Right);
            var inputs = new StackPanel { Margin = new Thickness(12, 0), Spacing = 6, Children = { cmbTaskList, txtTask, lnkStart, links } };
            var side = new StackPanel { Width = DefaultWidth, Children = { lblTime, inputs } };
            DockPanel.SetDock(side, Dock.Left);
            Content = new DockPanel { Children = { side, dgvTask } };
            ContextMenu = new ContextMenu
            {
                ItemsSource = new[]
                {
                    CreateMenu("New List", ShowDialogDemo),
                    CreateExportMenu(),
                    CreateMenu("Hide", () => { Hide(); return Task.CompletedTask; }),
                    CreateMenu("Exit", AskExit)
                }
            };

            TaskStore.Initialize();
            cmbTaskList.ItemsSource = TaskStore.GetLists();
            cmbTaskList.SelectedIndex = 0;
            RefreshGrid();

            cmbTaskList.SelectionChanged += (sender, args) => Try(RefreshGrid);
            timer.Tick += (sender, args) => lblTime.Text = CalculateDuration(DateTime.Now - startTime);
            lnkStart.Click += (sender, args) => Try(StartOrStop);
            lnkExpand.Click += (sender, args) => ExpandOrCollapse();
            lnkExit.Click += (sender, args) => Close();
        }

        public void ShowFromTray()
        {
            Show();
            Activate();
        }

        public void ConfirmExit()
        {
            // a dialog cannot open on a hidden owner
            ShowFromTray();
            Try(AskExit);
        }

        private async Task AskExit()
        {
            if (await new Confirm("Sure to exit?").ShowDialog<Boolean>(this))
                Close();
        }

        private async Task ShowDialogDemo()
        {
            await new Confirm("You sure want to Confirm this?").ShowDialog(this);
            await new Alert("This is Alert!").ShowDialog(this);
            await new Prompt("What's your favorite color?").ShowDialog(this);
        }

        private void StartOrStop()
        {
            if (String.IsNullOrWhiteSpace(txtTask.Text))
                throw new InvalidOperationException("You forgot to tell me what task it is.\n[Hint] Lookie the textbox above start button.");

            if (timer.IsEnabled)
            {
                DateTime endTime = DateTime.Now;
                // save first: if it fails, the timer keeps running and nothing is lost
                TaskStore.Save(SelectedListId, txtTask.Text, startTime, endTime, CalculateDuration(endTime - startTime));
                timer.Stop();
                lblTime.Text = String.Empty;
                txtTask.Text = String.Empty;
                txtTask.IsReadOnly = false;
                lnkStart.Content = "Start";
                RefreshGrid();
            }
            else
            {
                startTime = DateTime.Now;
                timer.Start();
                txtTask.IsReadOnly = true;
                lnkStart.Content = "Stop";
            }
        }

        private void ExpandOrCollapse()
        {
            isExpanded = !isExpanded;
            Width = isExpanded ? ExpandedWidth : DefaultWidth;
            lnkExpand.Content = isExpanded ? "Collapse" : "Expand";
        }

        private void RefreshGrid()
        {
            dgvTask.ItemsSource = TaskStore.GetTasks(SelectedListId);
        }

        private static String CalculateDuration(TimeSpan duration)
        {
            Int32 hours = (Int32)duration.TotalHours;
            String hour = hours > 0 ? hours.ToString("00") + "h " : String.Empty;
            String minute = duration.Minutes > 0 ? duration.Minutes.ToString("00") + "m " : String.Empty;
            return hour + minute + duration.Seconds.ToString("00") + "s";
        }

        private MenuItem CreateExportMenu()
        {
            return new MenuItem
            {
                Header = "Export",
                ItemsSource = new[]
                {
                    CreateMenu("Excel", () => Export(Exporter.ToExcel)),
                    CreateMenu("Text", () => Export(Exporter.ToTodotxt))
                }
            };
        }

        private async Task Export(Func<System.Data.DataTable, String> export)
        {
            String file = export(TaskStore.GetTaskTable(SelectedListId));
            await new Alert("Done. " + file).ShowDialog(this);
        }

        private MenuItem CreateMenu(String text, Func<Task> action)
        {
            var item = new MenuItem { Header = text };
            item.Click += (sender, args) => Try(action);
            return item;
        }

        private void AddColumn(String header, BindingBase binding)
        {
            dgvTask.Columns.Add(new TableViewColumn { Header = header, Binding = binding, Width = GridLength.Star });
        }

        private static Button CreateLink(String text)
        {
            var link = new Button
            {
                Content = text,
                Foreground = Brushes.White,
                Background = Brushes.Transparent,
                Padding = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            link.Resources["ButtonBackgroundPointerOver"] = Brushes.Transparent;
            link.Resources["ButtonBackgroundPressed"] = Brushes.Transparent;
            link.Resources["ButtonForegroundPointerOver"] = Brushes.LightGray;
            link.Resources["ButtonForegroundPressed"] = Brushes.DarkGray;
            return link;
        }

        private void Try(Action action)
        {
            Try(() => { action(); return Task.CompletedTask; });
        }

        private async void Try(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                await new Alert(ex.Message).ShowDialog(this);
            }
        }
    }
}
