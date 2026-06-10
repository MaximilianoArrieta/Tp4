using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using Tp4_Mov_def.Models;
using Tp4_Mov_def.Services;

namespace Tp4_Mov_def.Services
{
    public class ProductoService
    {
        private readonly HttpClient _http;

        public ProductoService(HttpClient http)
        {
            _http = http;
        }

        public async Task<HttpResponseMessage> ObtenerProductos()
        {
            return await _http.GetAsync("products");
        }

        public async Task<HttpResponseMessage> CrearProducto(Producto producto)
        {
            return await _http.PostAsJsonAsync("products", producto);
        }

        public async Task<HttpResponseMessage> EditarProducto(int id, Producto producto)
        {
            return await _http.PutAsJsonAsync($"products/{id}", producto);
        }

        public async Task<HttpResponseMessage> EliminarProducto(int id)
        {
            return await _http.DeleteAsync($"products/{id}");
        }
    }
}
