using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using PruebaGrupo2_2.web.Data;
using PruebaGrupo2_2.web.Models;
using System.Net.NetworkInformation;
using ZstdSharp.Unsafe;

namespace PruebaGrupo2_2.web.Controllers
{
    public class TareasController : Controller
    {
        private readonly DataContext _dataContext;

        public TareasController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public IActionResult Index()
        {
            var tareas = _dataContext.Tareas.Where(x=> x.Estatus=="Pendiente").ToList();
            return View(tareas);
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            var tarea = new TareaEntity();

            tarea.FechaElaboracion = DateTime.Now;
            
            return View(tarea);
        }

        [HttpPost]
        public IActionResult Nuevo(TareaEntity newObj)
        {
            newObj.Id = 0;
            newObj.FechaElaboracion = DateTime.Now;
            if (ModelState.IsValid)
            {
               
                _dataContext.Tareas.Add(newObj);
                _dataContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(newObj);
        }

        [HttpGet]
        public IActionResult Borrar(int id)
        {
          
            var tarea = _dataContext.Tareas.Where(x => x.Id == id).FirstOrDefault();

            if (tarea != null)
            {
                _dataContext.Tareas.Remove(tarea);
                _dataContext.SaveChanges(); 
            }

            return RedirectToAction("Index");
        }

        [HttpGet] 
        public IActionResult Modificar(int id)
        {
            var tarea = _dataContext.Tareas.Where(x => x.Id == id).FirstOrDefault();
            return View(tarea);
        }

        [HttpPost]
        public IActionResult Modificar(TareaEntity obj)
        {
            var _tarea= _dataContext.Tareas.Where(x=> x.Id==obj.Id).FirstOrDefault();
            _tarea.Tarea = obj.Tarea;
            _tarea.Descripcion= obj.Descripcion;
            _tarea.FechaTerminacion = obj.FechaTerminacion;

            _dataContext.Tareas.Update(_tarea);
            _dataContext.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult TerminarTarea(int id)
        {
            var tarea = _dataContext.Tareas.Where(x => x.Id == id).FirstOrDefault();
            if (tarea != null)
            {
                tarea.Estatus = "Terminda";

                _dataContext.Tareas.Update(tarea);
                _dataContext.SaveChanges();
            }
            return RedirectToAction("Index");

        }


    }
}

