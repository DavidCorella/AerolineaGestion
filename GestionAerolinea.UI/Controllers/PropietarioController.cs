using Microsoft.AspNetCore.Mvc;
using GestionAerolinea.Model;
using System.Net.Http.Json;

namespace GestionAerolinea.UI.Controllers
{
    public class PropietarioController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _url = "https://gestionaerolinea-ewg6dtbchgdqeucy.canadacentral-01.azurewebsites.net/api/Propietarios";

        public PropietarioController(IHttpClientFactory f)
        {
            _client = f.CreateClient();
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var lista = await _client.GetFromJsonAsync<List<Propietario>>(_url);
                return View(lista ?? new List<Propietario>());
            }
            catch { return View(new List<Propietario>()); }
        }

        public IActionResult Crear() => View();

        [HttpPost]
        public async Task<IActionResult> Crear(Propietario p)
        {
            if (ModelState.IsValid)
            {
                await _client.PostAsJsonAsync(_url, p);
                return RedirectToAction("Index");
            }
            return View(p);
        }

        public async Task<IActionResult> Editar(int id)
        {
            var p = await _client.GetFromJsonAsync<Propietario>($"{_url}/{id}");
            return View(p);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Propietario p)
        {
            if (ModelState.IsValid)
            {
                await _client.PutAsJsonAsync($"{_url}/{p.IdPropietario}", p);
                return RedirectToAction("Index");
            }
            return View(p);
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var p = await _client.GetFromJsonAsync<Propietario>($"{_url}/{id}");
                if (p == null) return NotFound();
                return View(p);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int IdPropietario)
        {
            await _client.DeleteAsync($"{_url}/{IdPropietario}");
            return RedirectToAction("Index");
        }
    }
}