using Microsoft.AspNetCore.Mvc;
using GestionAerolinea.Model;
using System.Net.Http.Json;

namespace GestionAerolinea.UI.Controllers
{
    public class AerolineaController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _urlAero = "https://gestionaerolinea-ewg6dtbchgdqeucy.canadacentral-01.azurewebsites.net/api/Aerolineas";

        public AerolineaController(IHttpClientFactory f)
        {
            _client = f.CreateClient();
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var lista = await _client.GetFromJsonAsync<List<Aerolinea>>(_urlAero);
                return View(lista ?? new List<Aerolinea>());
            }
            catch { return View(new List<Aerolinea>()); }
        }

        public IActionResult Crear() => View();

        [HttpPost]
        public async Task<IActionResult> Crear(Aerolinea item)
        {
            if (ModelState.IsValid)
            {
                await _client.PostAsJsonAsync(_urlAero, item);
                return RedirectToAction("Index");
            }
            return View(item);
        }

        public async Task<IActionResult> Editar(int id)
        {
            var item = await _client.GetFromJsonAsync<Aerolinea>($"{_urlAero}/{id}");
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Aerolinea item)
        {
            if (ModelState.IsValid)
            {
                await _client.PutAsJsonAsync($"{_urlAero}/{item.IdAerolinea}", item);
                return RedirectToAction("Index");
            }
            return View(item);
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var a = await _client.GetFromJsonAsync<Aerolinea>($"{_urlAero}/{id}");
                if (a == null) return NotFound();
                return View(a);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int IdAerolinea)
        {
            await _client.DeleteAsync($"{_urlAero}/{IdAerolinea}");
            return RedirectToAction("Index");
        }
    }
}