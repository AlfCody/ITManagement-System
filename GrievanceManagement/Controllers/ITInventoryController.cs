using ITManagement.Data;
using ITManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using ClosedXML.Excel;
using System.IO;

namespace ITManagement.Controllers
{
    public class ITInventoryController : Controller
    {
        private readonly AppDbContext _context;

        public ITInventoryController(AppDbContext context)
        {
            _context = context;
        }

        // LIST PAGE
        public IActionResult ITList()
        {
            if (HttpContext.Session.GetString("IsITAdmin") != "true")
                return RedirectToAction("Index", "Dashboard");

            return View(_context.ITInventory.ToList());
        }
        
        // ADD 
        [HttpGet]
        public IActionResult ITRecord(string? id)
        {

            if (HttpContext.Session.GetString("IsITAdmin") != "true")
                return RedirectToAction("Index", "Dashboard");
            if (id == null)
                return View(new ITInventory());

            var data = _context.ITInventory.FirstOrDefault(x => x.AssetId == id);
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> ITRecord(ITInventory item)
        {
            try
            {
                if (HttpContext.Session.GetString("IsITAdmin") != "true")
                    return RedirectToAction("Index", "Dashboard");
                if (!ModelState.IsValid)
                {
                    ViewBag.Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return View(item);
                }
                // If AssetId is empty, generate NOID
                bool generatedNoId = false;

                if (string.IsNullOrWhiteSpace(item.AssetId))
                {
                    item.AssetId = await GenerateNoIdAsync();
                    generatedNoId = true;
                }
                // Oracle-safe query (no boolean)
                var existing = _context.ITInventory
                    .Where(x => x.AssetId == item.AssetId)
                    .ToList()
                    .FirstOrDefault();

                if (existing != null)
                {
                    ModelState.AddModelError("AssetId", "Asset ID already exists.");
                    return View(item);
                }

                // INSERT only — update is NOT allowed here anymore
                _context.ITInventory.Add(item);
                await _context.SaveChangesAsync();
                if (generatedNoId)
                {
                    TempData["Success"] = $"New item added successfully! Generated Asset ID: {item.AssetId}";
                }
                else
                {
                    TempData["Success"] = "New item added successfully!";
                }
                return RedirectToAction("ITList");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                ViewBag.StackTrace = ex.StackTrace;
                return View(item);
            }
        }
        //delete
        [HttpPost]
        public JsonResult DeleteAsset([FromBody] DeleteAssetRequest req)
        {
            try
            {
                if (HttpContext.Session.GetString("IsITAdmin") != "true")
                {
                    return Json(new { success = false, message = "Unauthorized" });
                }

                var asset = _context.ITInventory
                    .FirstOrDefault(x => x.AssetId == req.AssetId);

                if (asset == null)
                    return Json(new { success = false, message = "Asset not found" });

                if (asset.Status != "Disposed")
                {
                    return Json(new
                    {
                        success = false,
                        message = "Only disposed assets can be deleted"
                    });
                }

                _context.ITInventory.Remove(asset);
                _context.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ADMIN LOGIN FOR IT
        [HttpPost]
        public IActionResult VerifyITAdmin(string password)
        {
            var admin = _context.DeptLogs.FirstOrDefault(x => x.LoginId == "ITAdmin");
            if (admin != null && admin.LoginPass == password)
            {
                HttpContext.Session.SetString("IsITAdmin", "true");
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }
        [HttpPost]
        public JsonResult UpdateAsset([FromBody] ITInventory model)
        {
            if (HttpContext.Session.GetString("IsITAdmin") != "true")
            {
                return Json(new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                if (model == null)
                    return Json(new { success = false, message = "Invalid data received" });

                var asset = _context.ITInventory
                    .FirstOrDefault(a => a.AssetId == model.AssetId);

                if (asset == null)
                    return Json(new { success = false, message = "Asset not found" });

                bool isBecomingDisposed =
                    model.Status == "Disposed" && asset.Status != "Disposed";

                // ===== IF DISPOSING → INSERT INTO DISPOSAL_LIST =====
                if (isBecomingDisposed)
                {
                    var disposal = new DisposalList
                    {
                        AssetId = asset.AssetId,
                        Model = asset.Model,
                        PurchaseDate = asset.PurchaseDate,
                        DisposedDate = DateTime.Now,
                        DisposalYear = DateTime.Now.Year,
                        Description = asset.Discription
                    };

                    _context.DisposalList.Add(disposal);
                }

                // ===== NORMAL FIELD UPDATE =====
                asset.AssetType = model.AssetType;
                asset.Model = model.Model;
                asset.DeviceName = model.DeviceName;

                asset.EmpNo = model.EmpNo;
                asset.EmpName = model.EmpName;
                asset.Username = model.Username;
                asset.Password = model.Password;
                asset.Department = model.Department;

                asset.SerialNumber = model.SerialNumber;
                asset.IpAddress = model.IpAddress;
                asset.MacAddress = model.MacAddress;
                asset.OS = model.OS;
                asset.RAM = model.RAM;
                asset.Storage = model.Storage;
                asset.MSOffice = model.MSOffice;
                asset.BatteryType = model.BatteryType;
                asset.NormalPort = model.NormalPort;
                asset.SFPPort = model.SFPPort;

                asset.WarType = model.WarType;
                asset.PurchaseDate = model.PurchaseDate;
                asset.Status = model.Status;

                asset.Discription = model.Discription;
                asset.Remark = model.Remark;

                _context.SaveChanges();
                transaction.Commit();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Json(new { success = false, message = ex.Message });
            }
        }
 
        // noID counter methos
        private async Task<string> GenerateNoIdAsync()
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var counter = await _context.NoIdCounter.FirstAsync();

            counter.LastNumber += 1;

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return $"NOID/{counter.LastNumber:D5}";
        }
        public IActionResult ITReport(
        string assetType,
        string department,
        string status,
        string warType,
        string search,
        bool showGraph = false)
        {
            if (HttpContext.Session.GetString("IsITAdmin") != "true")
                return RedirectToAction("Index", "Dashboard");
            var query = _context.ITInventory.AsQueryable();

            if (!string.IsNullOrEmpty(assetType))
                query = query.Where(x => x.AssetType == assetType);

            if (!string.IsNullOrEmpty(department))
                query = query.Where(x => x.Department == department);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(x => x.Status == status);

            if (!string.IsNullOrEmpty(warType))
                query = query.Where(x => x.WarType == warType);

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();

                query = query.Where(x =>

                    (x.AssetId != null && x.AssetId.ToLower().Contains(search)) ||
                    (x.AssetType != null && x.AssetType.ToLower().Contains(search)) ||
                    (x.Model != null && x.Model.ToLower().Contains(search)) ||
                    (x.Department != null && x.Department.ToLower().Contains(search)) ||
                    (x.EmpName != null && x.EmpName.ToLower().Contains(search)) ||
                    (x.EmpNo != null && x.EmpNo.ToLower().Contains(search)) ||
                    (x.Status != null && x.Status.ToLower().Contains(search)) ||
                    (x.IpAddress != null && x.IpAddress.ToLower().Contains(search))
                );
            }

            var data = query
                .OrderBy(x => x.AssetType)
                .ThenBy(x => x.AssetId)
                .ToList();

            // ===== REPORT SUMMARY =====
            ViewBag.TotalCount = data.Count;

            ViewBag.AssetTypeSummary = data
                .GroupBy(x => x.AssetType)
                .Select(g => new
                {
                    AssetType = g.Key,
                    Count = g.Count()
                })
                .ToList();

            // Graph View
            ViewBag.ShowGraph = showGraph;

            if (showGraph)
            {
                var grouped = data
                    .GroupBy(x => new { x.Department, x.AssetType })
                    .Select(g => new
                    {
                        Department = g.Key.Department,
                        AssetType = g.Key.AssetType,
                        Count = g.Count()
                    })
                    .ToList();

                ViewBag.GraphData = grouped;
            }

            // ===== FILTER LISTS =====
            ViewBag.AssetTypes = _context.ITInventory
                .Select(x => x.AssetType).Distinct().ToList();

            ViewBag.Departments = _context.ITInventory
                .Select(x => x.Department).Distinct().ToList();

            ViewBag.Statuses = _context.ITInventory
                .Select(x => x.Status).Distinct().ToList();

            ViewBag.WarTypes = _context.ITInventory
                .Select(x => x.WarType).Distinct().ToList();

            return View(data);
        }


    }

}
