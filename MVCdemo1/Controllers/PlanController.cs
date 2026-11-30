using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCdemo1.Context;
using MVCdemo1.Entities;
using MVCdemo1.Reposatories.Classes;
using MVCdemo1.Reposatories.Interfaces;

namespace MVCdemo1.Controllers
{
    public class PlanController : Controller
    {
        private readonly IplanReposatory planRepo;

        public PlanController(IplanReposatory PlanRepo) 
        {
            planRepo = PlanRepo;
        }


        public async Task<IActionResult> Index()
        {
            var Plans = await PlanRepo.GetAllAsync(); //getallasync here is a method that take the request and go to reposatory PlanReposatory to get all plans data to controller to present it 
            return View(Plans); //return variable plans that have the data of Plans table (in dbset in gymdbcontext file) , present data
        }
    }
}
