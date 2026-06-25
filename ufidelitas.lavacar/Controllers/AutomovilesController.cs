using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ufidelitas.lavacar.Entities;
using ufidelitas.lavacar.infrastructure.DbContexts;
using ufidelitas.lavacar.infrastructure.Repositories;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.Controllers
{
    [RoutePrefix("Automoviles")]
    public class AutomovilesController : Controller
    {
        private readonly IVehiculoRepository _repository;

        public AutomovilesController()
        {
            var context = new LavacarContext();
            _repository = new VehiculoRepository(context);
        }

        [HttpGet]
        public ActionResult Index()
        {
            var vehiculos = _repository.GetAll();
            return View(vehiculos.OfType<Automovil>());
        }

        [HttpGet]
        public ActionResult Create()
        {
            var model = new Automovil();
            model.Id = new Random().Next(1000000);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Automovil automovil)
        {
            if (ModelState.IsValid)
            {
                _repository.Add(automovil);
                TempData["MensajeExito"] = "Automóvil registrado correctamente";
                return RedirectToAction(nameof(Index));
            }
            return View(automovil);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var model = _repository.GetById(id) as Automovil;
            if (model == null)
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Automovil automovil)
        {
            if (ModelState.IsValid)
            {
                _repository.Update(automovil);
                TempData["MensajeExito"] = "Automóvil actualizado correctamente";
                return RedirectToAction(nameof(Index));
            }
            return View(automovil);
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var model = _repository.GetById(id);
            if (model == null)
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var model = _repository.GetById(id);
            if (model != null)
            {
                _repository.Remove(model);
                TempData["MensajeExito"] = "Automóvil eliminado correctamente";
                return RedirectToAction(nameof(Index));
            }
            TempData["MensajeError"] = "Automóvil no existe";
            return RedirectToAction(nameof(Index));
        }
    }
}