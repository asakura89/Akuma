using System;

namespace Akuma
{
    // Boolean isOk = await new Confirm("...").ShowDialog<Boolean>(owner);
    public class Confirm : MessageForm
    {
        public Confirm(String message) : this(message, CreateButton("Ok", true, false), CreateButton("Cancel", false, true)) { }

        private Confirm(String message, AkuButton ok, AkuButton cancel) : base("Confirm", message, null, ok, cancel)
        {
            ok.Click += (sender, args) => Close(true);
            cancel.Click += (sender, args) => Close(false);
        }
    }
}
