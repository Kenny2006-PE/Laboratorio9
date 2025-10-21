using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductosController : Controller
    {
        private const string ProductsSessionKey = "products";

        private List<ProductModel> GetProductsFromSession()
        {
            if (Session[ProductsSessionKey] == null)
            {
                Session[ProductsSessionKey] = new List<ProductModel>
                {
                    new ProductModel { id = 1, nombre = "Producto A", precio = 10.5m, stock = 5, categoria = "Categoria 1" },
                    new ProductModel { id = 2, nombre = "Producto B", precio = 20m, stock = 10, categoria = "Categoria 2" },
                    new ProductModel { id = 3, nombre = "Producto C", precio = 15m, stock = 0, categoria = "Categoria 1" }
                };
            }

            return (List<ProductModel>)Session[ProductsSessionKey];
        }

        // GET: Productos
        public ActionResult Index()
        {
            var products = GetProductsFromSession();
            return View(products);
        }

        // GET: Productos/Details/5
        public ActionResult Details(int id)
        {
            var products = GetProductsFromSession();
            var product = products.FirstOrDefault(p => p.id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // GET: Productos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var products = GetProductsFromSession();
            int nextId = products.Any() ? products.Max(p => p.id) + 1 : 1;
            model.id = nextId;
            products.Add(model);

            return RedirectToAction("Index");
        }

        // GET: Productos/Edit/5
        public ActionResult Edit(int id)
        {
            var products = GetProductsFromSession();
            var product = products.FirstOrDefault(p => p.id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ProductModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var products = GetProductsFromSession();
            var product = products.FirstOrDefault(p => p.id == id);
            if (product == null)
                return HttpNotFound();

            product.nombre = model.nombre;
            product.precio = model.precio;
            product.stock = model.stock;
            product.categoria = model.categoria;

            return RedirectToAction("Index");
        }

        // GET: Productos/Delete/5
        public ActionResult Delete(int id)
        {
            var products = GetProductsFromSession();
            var product = products.FirstOrDefault(p => p.id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: Productos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var products = GetProductsFromSession();
            var product = products.FirstOrDefault(p => p.id == id);
            if (product == null)
                return HttpNotFound();

            products.Remove(product);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, FormCollection collection)
        {
            return DeleteConfirmed(id);
        }
    }
}
