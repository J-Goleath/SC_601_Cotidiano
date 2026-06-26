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
using Serilog;

namespace ufidelitas.lavacar.Controllers
{
    [RoutePrefix("Motocicletas")]
    public class MotocicletasController : Controller
    {
        private readonly IVehiculoRepository _repository;

        public MotocicletasController()
        {
            var context = new LavacarContext();
            _repository = new VehiculoRepository(context);
        }

        [HttpGet]
        public ActionResult Index()
        {
            var vehiculos = _repository.GetAll();
            return View(vehiculos.OfType<Motocicleta>());
        }

        [HttpGet]
        public ActionResult Create()
        {
            var model = new Motocicleta();
            model.Id = new Random().Next(1000000);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Motocicleta motocicleta)
        {
            if (_repository.ExistePlaca(motocicleta.Placa))
            {
                ModelState.AddModelError("Placa", "La placa ya se encuentra registrada en el sistema");
            }

            if (ModelState.IsValid)
            {
                _repository.Add(motocicleta);
                TempData["MensajeExito"] = "Motocicleta registrada correctamente";
                return RedirectToAction(nameof(Index));
            }
            return View(motocicleta);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var model = _repository.GetById(id) as Motocicleta;
            if (model == null)
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Motocicleta motocicleta)
        {
            if (ModelState.IsValid)
            {
                _repository.Update(motocicleta);
                TempData["MensajeExito"] = "Motocicleta actualizada correctamente";
                return RedirectToAction(nameof(Index));
            }
            return View(motocicleta);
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
                TempData["MensajeExito"] = "Motocicleta eliminada correctamente";
                return RedirectToAction(nameof(Index));
            }
            TempData["MensajeError"] = "Motocicleta no existe";
            return RedirectToAction(nameof(Index));
        }
    }
}