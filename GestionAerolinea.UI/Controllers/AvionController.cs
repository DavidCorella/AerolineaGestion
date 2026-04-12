using Microsoft.AspNetCore.Mvc;
using GestionAerolinea.Model;
using System.Net.Http.Json;

namespace GestionAerolinea.UI.Controllers
{
    public class AvionController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _apiUrl = "https://gestionaerolinea-ewg6dtbchgdqeucy.canadacentral-01.azurewebsites.net/api/Aviones";

        public AvionController(IHttpClientFactory f)
        {
            _client = f.CreateClient();
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var lista = await _client.GetFromJsonAsync<List<Avion>>(_apiUrl);
                return View(lista ?? new List<Avion>());
            }
            catch { return View(new List<Avion>()); }
        }

        public IActionResult Crear() => View();

        [HttpPost]
        public async Task<IActionResult> Crear(Avion avion)
        {
            if (ModelState.IsValid)
            {
                await _client.PostAsJsonAsync(_apiUrl, avion);
                return RedirectToAction("Index");
            }
            return View(avion);
        }

        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var avion = await _client.GetFromJsonAsync<Avion>($"{_apiUrl}/{id}");
                if (avion == null) return NotFound();
                return View(avion);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Avion avion)
        {
            if (ModelState.IsValid)
            {
                await _client.PutAsJsonAsync($"{_apiUrl}/{avion.IdAvion}", avion);
                return RedirectToAction("Index");
            }
            return View(avion);
        }

     
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var avion = await _client.GetFromJsonAsync<Avion>($"{_apiUrl}/{id}");
                if (avion == null) return NotFound();
                return View(avion); 
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int IdAvion)
        {
            await _client.DeleteAsync($"{_apiUrl}/{IdAvion}");
            return RedirectToAction("Index");
        }
    }
}