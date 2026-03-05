using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCubosPractica.Extensions;
using MvcCubosPractica.Models;
using MvcCubosPractica.Repositories;

namespace MvcCubosPractica.Controllers
{
    public class CubosController : Controller
    {
        private RepositoryCubos repo;
        private IMemoryCache memoryCache;
        private IWebHostEnvironment hostEnvironment;
        public CubosController(RepositoryCubos repo, IMemoryCache cache, IWebHostEnvironment hostEnvironment)
        {
            this.repo = repo;
            this.memoryCache = cache;
            this.hostEnvironment = hostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Cubos()
        {
            List<Cubo> cubos = await this.repo.GetCubosAsync();
            return View(cubos);
        }
        public async Task<IActionResult> Details(int idCubo)
        {
            Cubo cubo = await this.repo.FindCuboAsync(idCubo);
            return View(cubo);
        }
        public async Task<IActionResult> Editar(int idCubo)
        {
            Cubo cubo = await this.repo.FindCuboAsync(idCubo);
            return View(cubo);
        }
        [HttpPost]
        public async Task<IActionResult> Editar(int idCubo, string nombre, string modelo, string marca, int precio)
        {

            await this.repo.EditCuboAsync(idCubo, nombre, modelo, marca, precio);

            return RedirectToAction("Details", "Cubos", new { idCubo = idCubo });
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(int idCubo, string nombre, string modelo, string marca, IFormFile Imagen, int precio)
        {

            int idCuboo = await this.repo.CreateCubo(idCubo, nombre, modelo, marca, Imagen, precio);

            return RedirectToAction("Details", "Cubos", new { idCubo = idCuboo });
        }

        public async Task<IActionResult> AddFavorito(int idfavorito)
        {
            List<Cubo> cubosFavoritos;
            if (this.memoryCache.Get("FAVORITOS") == null)
            {
                cubosFavoritos = new List<Cubo>();
            }
            else
            {
                cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
            }
            Cubo cuboFavorito = await this.repo.FindCuboAsync(idfavorito);
            cubosFavoritos.Add(cuboFavorito);
            this.memoryCache.Set("FAVORITOS", cubosFavoritos);
            return RedirectToAction("Cubos");
        }
        public async Task<IActionResult> EliminarFavorito(int idfavorito)
        {

            List<Cubo> cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
            Cubo delete = cubosFavoritos.Find(x => x.IdCubo == idfavorito);
            cubosFavoritos.Remove(delete);
            if (cubosFavoritos.Count == 0)
            {
                this.memoryCache.Remove("FAVORITOS");
            }
            else
            {
                this.memoryCache.Set("FAVORITOS", cubosFavoritos);
            }
            return RedirectToAction("Cubos");
        }

        public async Task<IActionResult> CubosFavoritos()
        {
            return View();
        }
        public async Task<IActionResult> Carrito()
        {
            //RECUPERAMOS LA COLECCION DE SESSION
            List<int> idsCubos =
                HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if (idsCubos == null)
            {
                ViewData["MENSAJE"] = "No hay cubos en el carrito";
                return View();
            }
            List<Cubo> cubos = await this.repo.GetCubosCarritoAsync(idsCubos);
            return View(cubos);
        }
        public async Task<IActionResult> EliminarCarrito(int ideliminar)
        {
            //RECUPERAMOS LA COLECCION DE SESSION
            List<int> idsCubos =
                HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if (idsCubos == null)
            {
                ViewData["MENSAJE"] = "No existen cubos en Carrito";
                return View();
            }
            else
            {
                if (ideliminar != null)
                {
                    idsCubos.Remove(ideliminar);
                    if (idsCubos.Count == 0)
                    {
                        HttpContext.Session.Remove("IDSCUBOS");
                    }
                    HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
                }

                return RedirectToAction("CARRITO");
            }
        }

        public async Task<IActionResult> AddCarrito(int idCubo)
        {

            //ALMACENAMOS LO MINIMO...
            List<int> idsCubosList;
            if (HttpContext.Session.GetObject<List<int>>
                ("IDSCUBOS") != null)
            {
                //RECUPERAMOS LA COLECCION
                idsCubosList =
                    HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            }
            else
            {
                //CREAMOS LA COLECCION
                idsCubosList = new List<int>();
            }
            //ALMACENAMOS EL ID DEL EMPLEADO
            idsCubosList.Add(idCubo);
            //ALMACENAMOS EN SESSION LOS DATOS
            HttpContext.Session.SetObject("IDSCUBOS", idsCubosList);
            ViewData["MENSAJE"] = "Cubos Carrito: "
                + idsCubosList.Count;

            return RedirectToAction("Cubos");
        }
        [HttpPost]
        public async Task<IActionResult> Comprar(List<CuboCarrito> cubos)
        {

            await this.repo.ComprarCubosv2(cubos);
            HttpContext.Session.Remove("IDSCUBOS");

            return RedirectToAction("Cubos");
        }

    }
}
