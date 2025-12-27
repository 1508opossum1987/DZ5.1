using System;

namespace DZ5._1.Models
{
    public class WelcomeMessageModel
    {
        public string WelcomeMessage(DateTime Now)
        {
            if (Now.Hour >= 6 && Now.Hour < 11)
                return "Доброе утро!";
            else if (Now.Hour >= 11 && Now.Hour < 17)
                return "Добрый день!";
            else if (Now.Hour >= 17 && Now.Hour < 23)
                return "Добрый вечер!";
            else return "Доброй ночи!";
        }
    }
}
