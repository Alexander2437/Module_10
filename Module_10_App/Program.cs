using System;

namespace Module_10_App
{
    class Program
    {
        public static void Main(string[] args)
        {
            NewMessenger newMessenger = new NewMessenger();

            ((IWhatsApp) newMessenger).SendMessage("Hello, Novosibirsk!");
            ((ITelegram)newMessenger).SendMessage("Hello, Russia!");

            Console.ReadKey();
        }
    }
}