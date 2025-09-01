using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using ProjectBanHang.Identity;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;

namespace ProjectBanHang.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController()
        {
            _context = new AppDbContext();
            _userManager = new UserManager<AppUser>(new UserStore<AppUser>(_context));
            _roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(_context));
        }

        // GET: Admin/Users
        public ActionResult Index()
        {
            var users = _context.Users.ToList();
            var userRoles = new Dictionary<string, string>();
            foreach (var user in users)
            {
                var roles = _userManager.GetRoles(user.Id);
                userRoles[user.Id] = roles.Any() ? string.Join(", ", roles) : "Không có vai trò";
            }
            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        // GET: Admin/Users/Details/5
        public ActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return HttpNotFound();
            }

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var roles = _userManager.GetRoles(id);
            ViewBag.Roles = roles.Any() ? string.Join(", ", roles) : "Không có vai trò";
            return View(user);
        }

        // GET: Admin/Users/Create
        public ActionResult Create()
        {
            ViewBag.Roles = _roleManager.Roles.Select(r => new SelectListItem
            {
                Value = r.Name,
                Text = r.Name
            }).ToList();
            return View();
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AppUser user, string role, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Mật khẩu và xác nhận mật khẩu không khớp.");
            }

            if (ModelState.IsValid)
            {
                var newUser = new AppUser
                {
                    UserName = user.UserName,
                    Email = user.Email,
                    Birthday = user.Birthday,
                    Address = user.Address,
                    City = user.City,
                    PhoneNumber = user.PhoneNumber,
                    FullName = user.FullName,
                    Avatar = user.Avatar
                };

                var result = _userManager.Create(newUser, password);
                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(role))
                    {
                        _userManager.AddToRole(newUser.Id, role);
                    }
                    return RedirectToAction("Index");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
            }

            ViewBag.Roles = _roleManager.Roles.Select(r => new SelectListItem
            {
                Value = r.Name,
                Text = r.Name
            }).ToList();
            return View(user);
        }

        // GET: Admin/Users/Edit/5
        public ActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return HttpNotFound();
            }

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var userRoles = _userManager.GetRoles(id);
            ViewBag.Roles = _roleManager.Roles.Select(r => new SelectListItem
            {
                Value = r.Name,
                Text = r.Name,
                Selected = userRoles.Contains(r.Name)
            }).ToList();

            return View(user);
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppUser user, string role, string newPassword, string confirmNewPassword)
        {
            if (ModelState.IsValid)
            {
                var existingUser = _context.Users.Find(user.Id);
                if (existingUser == null)
                {
                    return HttpNotFound();
                }

                existingUser.UserName = user.UserName;
                existingUser.Email = user.Email;
                existingUser.Birthday = user.Birthday;
                existingUser.Address = user.Address;
                existingUser.City = user.City;
                existingUser.PhoneNumber = user.PhoneNumber;
                existingUser.FullName = user.FullName;
                existingUser.Avatar = user.Avatar;

                _context.Entry(existingUser).State = EntityState.Modified;
                _context.SaveChanges();

                // Xử lý thay đổi mật khẩu nếu có
                if (!string.IsNullOrEmpty(newPassword))
                {
                    if (newPassword != confirmNewPassword)
                    {
                        ModelState.AddModelError("confirmNewPassword", "Mật khẩu mới và xác nhận mật khẩu không khớp.");
                        ViewBag.Roles = _roleManager.Roles.Select(r => new SelectListItem
                        {
                            Value = r.Name,
                            Text = r.Name
                        }).ToList();
                        return View(user);
                    }

                    var token = _userManager.GeneratePasswordResetToken(user.Id);
                    var result = _userManager.ResetPassword(user.Id, token, newPassword);
                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                        ViewBag.Roles = _roleManager.Roles.Select(r => new SelectListItem
                        {
                            Value = r.Name,
                            Text = r.Name
                        }).ToList();
                        return View(user);
                    }
                }

                // Cập nhật vai trò
                var currentRoles = _userManager.GetRoles(user.Id);
                if (currentRoles.Any())
                {
                    _userManager.RemoveFromRoles(user.Id, currentRoles.ToArray());
                }
                if (!string.IsNullOrEmpty(role))
                {
                    _userManager.AddToRole(user.Id, role);
                }

                return RedirectToAction("Index");
            }

            ViewBag.Roles = _roleManager.Roles.Select(r => new SelectListItem
            {
                Value = r.Name,
                Text = r.Name
            }).ToList();
            return View(user);
        }

        // GET: Admin/Users/Delete/5
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return HttpNotFound();
            }

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var roles = _userManager.GetRoles(id);
            ViewBag.Roles = roles.Any() ? string.Join(", ", roles) : "Không có vai trò";
            return View(user);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            _userManager.Delete(user);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
                _userManager.Dispose();
                _roleManager.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}