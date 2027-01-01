using System;
using Avalonia.Controls;

namespace Akuma
{
    // String answer = await new Prompt("...").ShowDialog<String>(owner); null means cancelled
    public class Prompt : MessageForm
    {
        public Prompt(String message) : this(message, new TextBox(), CreateButton("Ok", true, false), CreateButton("Cancel", false, true)) { }

        private Prompt(String message, TextBox input, AkuButton ok, AkuButton cancel) : base("Prompt", message, input, ok, cancel)
        {
            ok.Click += (sender, args) => Close(input.Text ?? String.Empty);
            cancel.Click += (sender, args) => Close(null);
            Opened += (sender, args) => input.Focus();
        }
    }
}
