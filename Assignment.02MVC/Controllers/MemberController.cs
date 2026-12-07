using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Assignment._02MVC.Controllers
{
    public class MemberController : Controller
    {
       // All Request RElated to member
        public IActionResult Index()
        {
            return View();
            
        }
        // baseUrl /Member/GetMemberById/Id
        [HttpGet("Test/{id?}")]
       // [HttpGet("Test/{MemberId?}")]
        public IActionResult GetMemberById(int id)
        {
            return View();
        }
        //public IActionResult Search([FromRoute] int id)
        //{
        //    return View();
        //}
        //public IActionResult Search(string ? term,string? Name, int id)
        //{ 
        //    return View();
        //}
        //public IActionResult Search(ProductFilter filter)
        //{ 
        //    return View();
        //}
        [HttpGet ("test/{id}/{ohterId}")]
        public IActionResult Search(int id,int otherId)
        { 
            return View();
        }

        //public IActionResult Index()
        //{
        //    return RedirectToRoute("Nember");
        //}
    }
}
