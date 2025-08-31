using CongressSystem.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Utils
{
    public static class AlertUtil
    {
        public static void SetAlert(Controller controller, string title, string text, string icon, bool showButton = false, string confirmText = "OK", int timer = 3000)
        {
            controller.TempData["AlertTitle"] = title;
            controller.TempData["AlertText"] = text;
            controller.TempData["AlertIcon"] = icon;
            controller.TempData["ShowConfirmButton"] = showButton;
            controller.TempData["ConfirmButtonText"] = confirmText;
            controller.TempData["AlertTimer"] = timer;
        }

        public static void confirmAlert(Controller controller, string title, string text, string icon)
        {
            controller.TempData["AlertTitle"] = title;
            controller.TempData["AlertText"] = text;
            controller.TempData["AlertIcon"] = icon;
        }
        
    }
}
