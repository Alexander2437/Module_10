using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_10_App
{
    public class NewMessenger : IWhatsApp, ITelegram
    {
        void IWhatsApp.SendMessage(string message)
        {
            Console.WriteLine("{0}: {1}", "WhatsApp", message);
        }

        void ITelegram.SendMessage(string message)
        {
            Console.WriteLine("{0}: {1}", "Telegram", message);
        }
    }
}
