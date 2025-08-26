using Charity.BL.Interfaces;
using Charity.BL.Repos;
using Charity.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Charity.PL.Controllers
{
    [Authorize]
    public class RecipitantController : Controller
    {
        private readonly IRecipiantRepo recipiantRepo;

        public RecipitantController(IRecipiantRepo recipiantRepo)
        {
            this.recipiantRepo = recipiantRepo;
        }

        public IActionResult Index()
        {
            var recipitantsdata = recipiantRepo.GetAll();

            return View(recipitantsdata);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Create(Recipitants recipitant)
        {
            if (ModelState.IsValid)
            {
                recipiantRepo.Add(recipitant);
                return RedirectToAction("Index");
            }
            return View(recipitant);
        }
        public IActionResult Details(int? id, string viewname = "Details")
        {
            if (id == null)
            {
                return BadRequest();
            }
            var Reciptant = recipiantRepo.Get(id.Value);
            if (Reciptant == null) { return NotFound(); }
            return View(viewname, Reciptant);
        }


        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();


            var recipitant = recipiantRepo.Get(id.Value);
            if (recipitant == null)
            {
                return NotFound();
            }
            return View(recipitant);
        }
        [HttpPost]
        public IActionResult Edit(Recipitants recipitant)
        {
        
                try
                {
                    recipiantRepo.Update(recipitant);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception)
                {
                    throw;
                }
            
            return View(recipitant);
        }


        [HttpGet]
        public IActionResult Delete(int? id)
        {
            return Details(id, "Delete");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromRoute] int? id, Recipitants recipitant)
        {
            if (id != recipitant.Id)
            {
                return BadRequest();
            }

            try
            {
                recipiantRepo.Delete(recipitant);
                return RedirectToAction(nameof(Index));


            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(recipitant);
            }

        }
    }
}
