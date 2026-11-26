using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using AttendanceMvc.Models;

namespace AttendanceMvc.Controllers
{
    public class StudentSubjectAttendancesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index(string studentName, string subjectName, DateTime? date, bool? isPresent)
        {
            IQueryable<StudentSubjectAttendance> query = db.StudentSubjectAttendances
                .Include(a => a.Student)
                .Include(a => a.Subject);

            if (!string.IsNullOrWhiteSpace(studentName))
            {
                string value = studentName.Trim().ToLower();
                query = query.Where(a =>
                    (a.Student.LastName + " " + a.Student.FirstName).ToLower().Contains(value)
                    || (a.Student.FirstName + " " + a.Student.LastName).ToLower().Contains(value));
            }

            if (!string.IsNullOrWhiteSpace(subjectName))
            {
                string value = subjectName.Trim().ToLower();
                query = query.Where(a => a.Subject.Name.ToLower().Contains(value));
            }

            if (date.HasValue)
                query = query.Where(a => a.Date == date.Value);

            if (isPresent.HasValue)
                query = query.Where(a => a.IsPresent == isPresent.Value);

            ViewBag.StudentName = studentName;
            ViewBag.SubjectName = subjectName;
            ViewBag.Date = date.HasValue ? date.Value.ToString("yyyy-MM-dd") : string.Empty;
            ViewBag.IsPresent = isPresent;

            return View(query.OrderByDescending(a => a.Date).ThenBy(a => a.Student.LastName).ToList());
        }

        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            string studentName = form["studentName"];
            string subjectName = form["subjectName"];
            string dateText = form["date"];
            string presentText = form["isPresent"];

            DateTime? date = null;
            DateTime parsedDate;
            if (!string.IsNullOrWhiteSpace(dateText) && DateTime.TryParse(dateText, out parsedDate))
                date = parsedDate.Date;

            bool? isPresent = null;
            if (!string.IsNullOrWhiteSpace(presentText))
            {
                if (presentText == "true")
                    isPresent = true;
                else if (presentText == "false")
                    isPresent = false;
            }

            return Index(studentName, subjectName, date, isPresent);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            StudentSubjectAttendance item = db.StudentSubjectAttendances
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .FirstOrDefault(a => a.Id == id);

            if (item == null)
                return HttpNotFound();

            return View(item);
        }

        public ActionResult Create()
        {
            PopulateDropDowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "StudentId,SubjectId,Date,IsPresent")] StudentSubjectAttendance item)
        {
            if (ModelState.IsValid)
            {
                db.StudentSubjectAttendances.Add(item);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateDropDowns(item.StudentId, item.SubjectId);
            return View(item);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            StudentSubjectAttendance item = db.StudentSubjectAttendances.Find(id);
            if (item == null)
                return HttpNotFound();

            PopulateDropDowns(item.StudentId, item.SubjectId);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,StudentId,SubjectId,Date,IsPresent")] StudentSubjectAttendance item)
        {
            if (ModelState.IsValid)
            {
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateDropDowns(item.StudentId, item.SubjectId);
            return View(item);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            StudentSubjectAttendance item = db.StudentSubjectAttendances
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .FirstOrDefault(a => a.Id == id);

            if (item == null)
                return HttpNotFound();

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            StudentSubjectAttendance item = db.StudentSubjectAttendances.Find(id);
            db.StudentSubjectAttendances.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        private void PopulateDropDowns(int? studentId = null, int? subjectId = null)
        {
            var students = db.Students
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .ToList()
                .Select(s => new { s.Id, Name = s.FullName });
            ViewBag.StudentId = new SelectList(students, "Id", "Name", studentId);

            ViewBag.SubjectId = new SelectList(
                db.Subjects.OrderBy(s => s.Name).ToList(),
                "Id",
                "Name",
                subjectId);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
