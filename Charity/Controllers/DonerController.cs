using Charity.BL.Interfaces;
using Charity.BL.Repos;
using Charity.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Charity.PL.Controllers
{
    [Authorize]
    public class DonerController : Controller
    {

        private IDonerRepo donerRepo;
        private readonly IRecipiantRepo recipiantRepo;

        public DonerController(IDonerRepo donerRepo,IRecipiantRepo recipiantRepo)
        {
            
            this.donerRepo = donerRepo;
            this.recipiantRepo = recipiantRepo;
        }


        public IActionResult Index()
        {
            var donersdata = donerRepo.GetAll();

            return View(donersdata);
        }
        public IActionResult Create()
        {
            ViewBag.reciptant = recipiantRepo.GetAll();
            
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Doners doner)
        {
            if (ModelState.IsValid)
            {
                donerRepo.Add(doner);
                return RedirectToAction("Index");
            }
            return View(doner);
        }

        public IActionResult Details(int? id,string viewname="Details")
        {
            if (id == null)
            {
                return BadRequest();
            }
            var doner = donerRepo.Get(id.Value);
            if (doner == null) { return NotFound(); }
            return View(viewname,doner);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();


            var doner = donerRepo.Get(id.Value);
            if (doner == null)
            {
                return NotFound();
            }
            return View(doner);
        }
        [HttpPost]
        public IActionResult Edit(Doners doner)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    donerRepo.Update(doner);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception)
                {
                    throw;
                }
            }
            return View(doner);
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            return Details(id, "Delete");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromRoute]int? id,Doners donor)
        {
            if (id != donor.Id)
            {
                return BadRequest();
            }

            try
            {
                donerRepo.Delete(donor);
                return RedirectToAction(nameof(Index));


            }
            catch(Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(donor);
            }

        }


    }
}
