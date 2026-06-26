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
using ufidelitas.lavacar.Filters;

namespace ufidelitas.lavacar.Controllers
{
    [AuditoriaFilter]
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
            if (automovil != null && _repository.ExistePlaca(automovil.Placa))
            {
                ModelState.AddModelError("Placa", "La placa ya se encuentra registrada en el sistema");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _repository.Add(automovil);
                    Log.Information("Automovil registrado exitosamente. Placa: {Placa}, Id: {Id}", automovil.Placa, automovil.Id);
                    TempData["MensajeExito"] = "Automóvil registrado correctamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Log.Error($"Vehiculo Placa: {automovil.Placa.Substring(0,2)}...{automovil.Placa.Substring(automovil.Placa.Length, -1)} no se almaceno por el siguiente error: {ex.ToString()}");
                }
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
                Log.Information("Automovil actualizado exitosamente. Placa: {Placa}, Id: {Id}", automovil.Placa, automovil.Id);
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
                string placa = model.Placa;
                _repository.Remove(model);
                Log.Information("Automovil eliminado exitosamente. Placa: {Placa}, Id: {Id}", placa, id);
                TempData["MensajeExito"] = "Automóvil eliminado correctamente";
                return RedirectToAction(nameof(Index));
            }
            TempData["MensajeError"] = "Automóvil no existe";
            return RedirectToAction(nameof(Index));
        }
    }
}