using System;

namespace Akuma
{
    public class Alert : MessageForm
    {
        public Alert(String message) : this(message, CreateButton("Ok", true, true)) { }

        private Alert(String message, AkuButton ok) : base("Alert", message, null, ok)
        {
            ok.Click += (sender, args) => Close();
        }
    }
}
