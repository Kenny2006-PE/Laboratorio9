using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class PeopleController : Controller
    {
        private const string PeopleSessionKey = "people";

        // Ensures the session list exists and returns it
        private List<PersonModel> GetPeopleFromSession()
        {
            if (Session[PeopleSessionKey] == null)
            {
                Session[PeopleSessionKey] = new List<PersonModel>
                {
                    new PersonModel { id = 1, FirstName = "John", LastName = "Doe" },
                    new PersonModel { id = 2, FirstName = "Jane", LastName = "Smith" },
                    new PersonModel { id = 3, FirstName = "Michael", LastName = "Johnson" }
                };
            }

            return (List<PersonModel>)Session[PeopleSessionKey];
        }

        // GET: People
        public ActionResult Index()
        {
            var people = GetPeopleFromSession();
            return View(people);
        }

        // GET: People/Details/5
        public ActionResult Details(int id)
        {
            var people = GetPeopleFromSession();
            var person = people.FirstOrDefault(p => p.id == id);
            if (person == null)
                return HttpNotFound();

            return View(person);
        }

        // GET: People/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: People/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PersonModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var people = GetPeopleFromSession();

            // Assign a new id
            int nextId = people.Any() ? people.Max(p => p.id) + 1 : 1;
            model.id = nextId;

            people.Add(model);

            return RedirectToAction("Index");
        }

        // GET: People/Edit/5
        public ActionResult Edit(int id)
        {
            var people = GetPeopleFromSession();
            var person = people.FirstOrDefault(p => p.id == id);
            if (person == null)
                return HttpNotFound();

            return View(person);
        }

        // POST: People/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PersonModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var people = GetPeopleFromSession();
            var person = people.FirstOrDefault(p => p.id == id);
            if (person == null)
                return HttpNotFound();

            // Update fields
            person.FirstName = model.FirstName;
            person.LastName = model.LastName;

            return RedirectToAction("Index");
        }

        // GET: People/Delete/5
        public ActionResult Delete(int id)
        {
            var people = GetPeopleFromSession();
            var person = people.FirstOrDefault(p => p.id == id);
            if (person == null)
                return HttpNotFound();

            return View(person);
        }

        // POST: People/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var people = GetPeopleFromSession();
            var person = people.FirstOrDefault(p => p.id == id);
            if (person == null)
                return HttpNotFound();

            people.Remove(person);

            return RedirectToAction("Index");
        }

        // Keep original Delete POST action name mapping for forms that post to Delete
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, FormCollection collection)
        {
            return DeleteConfirmed(id);
        }
    }
}