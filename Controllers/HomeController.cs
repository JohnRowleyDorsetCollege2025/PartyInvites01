using Microsoft.AspNetCore.Mvc;
using PartyInvites.Models;

namespace PartyInvites.Controllers {
    public class HomeController : Controller {

        private ILogger<HomeController> _logger;
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }


        public IActionResult Index() {
            _logger.LogInformation("Index page visited at {Time}", DateTime.UtcNow);
            return View();
        }

        [HttpGet]
        public ViewResult RsvpForm() {
            return View();
        }

        [HttpPost]
        public ViewResult RsvpForm(GuestResponse guestResponse) {
            if (ModelState.IsValid) {
                _logger.LogInformation("Received RSVP from {Name} at {Time}", guestResponse.Name, DateTime.UtcNow); 
                _logger.LogDebug("Guest details: Email={Email}, Phone={Phone}, WillAttend={WillAttend}", guestResponse.Email, guestResponse.Phone, guestResponse.WillAttend);
                Repository.AddResponse(guestResponse);
                return View("Thanks", guestResponse);
            } else {
                return View();
            }
        }

        public ViewResult ListResponses() {
            return View(Repository.Responses.Where(r => r.WillAttend == true));
        }
    }
}
