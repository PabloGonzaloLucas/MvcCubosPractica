using Microsoft.EntityFrameworkCore;
using MvcCubosPractica.Data;
using MvcCubosPractica.Models;

namespace MvcCubosPractica.Repositories
{
    public class RepositoryCubos
    {
        private IWebHostEnvironment hostEnvironment;
        private CubosContext context;
        public RepositoryCubos(CubosContext context, IWebHostEnvironment environment)
        {
            this.context = context;
            this.hostEnvironment = environment;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            var consulta = from datos in this.context.Cubos
                           select datos;
            return await consulta.ToListAsync();
        }
        public async Task<List<Cubo>> GetCubosCarritoAsync(List<int> idsCubos)
        {

            var consulta = from datos in this.context.Cubos
                           where idsCubos.Contains(datos.IdCubo)
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Cubo> FindCuboAsync(int idCubo)
        {
            var consulta = from datos in this.context.Cubos
                           where datos.IdCubo == idCubo
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task ComprarCubos(List<int> idsCubos)
        {
            foreach (int id in idsCubos)
            {
                Cubo cubo = await this.FindCuboAsync(id);
                Compra compra = new Compra();
                compra.IdCompra = await this.GetMaxIdCompra() + 1;
                compra.IdCubo = cubo.IdCubo;
                compra.Cantidad = 1;
                compra.Precio = cubo.Precio;
                compra.fechapedido = DateTime.Now;
                this.context.Compra.Add(compra);
                await this.context.SaveChangesAsync();
            }
        }
        public async Task ComprarCubosv2(List<CuboCarrito> cubos)
        {
            foreach (CuboCarrito cuboCar in cubos)
            {
                Cubo cubo = await this.FindCuboAsync(cuboCar.IdCubo);
                Compra compra = new Compra();
                compra.IdCompra = await this.GetMaxIdCompra() + 1;
                compra.IdCubo = cubo.IdCubo;
                compra.Cantidad = cuboCar.Cantidad;
                compra.Precio = cubo.Precio * cuboCar.Cantidad;
                compra.fechapedido = DateTime.Now;
                this.context.Compra.Add(compra);
                await this.context.SaveChangesAsync();
            }
        }

        private async Task<int> GetMaxIdCompra()
        {
            int maxid = this.context.Compra.Max(c => c.IdCompra);
            return maxid;
        }
        private async Task<int> GetMaxIdCubo()
        {
            int maxid = this.context.Cubos.Max(c => c.IdCubo);
            return maxid;
        }

        public async Task EditCuboAsync(int idCubo, string nombre, string modelo, string marca, int precio)
        {
            Cubo cubo = await this.FindCuboAsync(idCubo);
            cubo.Nombre = nombre;
            cubo.Modelo = modelo;
            cubo.Marca = marca;
            cubo.Precio = precio;
            await this.context.SaveChangesAsync();
        }

        public async Task<int> CreateCubo(int idCubo, string nombre, string modelo, string marca, IFormFile Imagen, int precio)
        {
            string rootFolder = this.hostEnvironment.WebRootPath;
            string filename = Imagen.FileName;
            string path = Path.Combine(rootFolder, "images", filename);
            using (Stream stream = new FileStream(path, FileMode.Create))
            {
                await Imagen.CopyToAsync(stream);
            }
            Cubo cubo = new Cubo();
            cubo.IdCubo = await this.GetMaxIdCubo() + 1;
            cubo.Nombre = nombre;
            cubo.Modelo = modelo;
            cubo.Marca = marca;
            cubo.Precio = precio;
            cubo.Imagen = filename;
            await this.context.Cubos.AddAsync(cubo);
            await this.context.SaveChangesAsync();
            return cubo.IdCubo;
        }
    }
}
