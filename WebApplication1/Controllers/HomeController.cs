using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Yancy()
    {

        YancyInfo data = new YancyInfo();

        data.Name = "Yancy";
        data.Age = 19;
        data.Program = "BSCS";
        data.School = "Polytechnic University of the Philippines";
        data.Description = "I'm a Bachelor of Science in Computer Science student at the Polytechnic University of the Philippines (PUP), passionate about technology, software development, and continuous learning. My long-term goal is to become a Data Engineer, where I can work with data to build efficient systems and develop solutions that support better decision-making.";
        data.Description += " Currently, I'm expanding my interests into mobile app development, exploring how to create applications that are functional, user-friendly, and practical. I enjoy experimenting with different technologies, learning new tools, and working on personal projects that help me strengthen my programming and problem-solving skills.";
        return View(data);
    }

    public IActionResult TeemerProfile()
    {
        TeemerInfo myInfo = new TeemerInfo();

        myInfo.Name = "Tyrone Louis V. Teemer";
        myInfo.Age = 19;
        myInfo.Program = "Conputer Science";
        myInfo.School = "Polytechnic University of the Philippines";
        return View(myInfo);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
