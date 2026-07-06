using ITManagement.Models;
using Microsoft.AspNetCore.Mvc;
using ITManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace ITManagement.Controllers
{
    public class CommunicationController : AdminBaseController
    {
        private readonly AppDbContext _context;

        public CommunicationController(AppDbContext context)
        {
            _context = context;
        }

        // LIST PAGE
        public IActionResult ComList()
        {
            var check = CheckAdminAccess();
            if (check != null) return check;
            try
            {
                var data = _context.CommunicationAssets.ToList();
                return View(data);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<CommunicationAssets>());
            }
        }
        // GET FORM
        public IActionResult ComRecord()
        {
            var check = CheckAdminAccess();
            if (check != null) return check;
            return View();
        }

        // POST FORM
        [HttpPost]
        public IActionResult ComRecord(CommunicationAssets model)
        {
            var check = CheckAdminAccess();
            if (check != null) return check;
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // STEP 1: get counter safely
                var counter = _context.CommCounter.FirstOrDefault();

                if (counter == null)
                {
                    counter = new CommCounter { LAST_NUMBER = 0 };
                    _context.CommCounter.Add(counter);
                    _context.SaveChanges();
                }

                // STEP 2: increment
                counter.LAST_NUMBER++;

                // STEP 3: generate SYS_ID
                model.SYS_ID = $"COM/{counter.LAST_NUMBER:D5}";

                // STEP 4: save
                _context.CommunicationAssets.Add(model);
                _context.SaveChanges();

                return RedirectToAction("ComList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View(model);
            }
        }
        [HttpPost]
        public JsonResult DeleteCommunication([FromBody] string sysId)
        {
            if (HttpContext.Session.GetString("IsITAdmin") != "true")
                return Json(new { success = false, message = "Unauthorized" });
            try
            {
                var asset = _context.CommunicationAssets
                    .FirstOrDefault(x => x.SYS_ID == sysId);

                if (asset == null)
                    return Json(new { success = false, message = "Not found" });

                if (asset.STATUS != "DISPOSED")
                {
                    return Json(new
                    {
                        success = false,
                        message = "Only DISPOSED items can be deleted"
                    });
                }

                _context.CommunicationAssets.Remove(asset);
                _context.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public JsonResult UpdateCommunication([FromBody] CommunicationAssets model)
        {
            if (HttpContext.Session.GetString("IsITAdmin") != "true")
                return Json(new { success = false, message = "Unauthorized" });
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var asset = _context.CommunicationAssets
                    .FirstOrDefault(x => x.SYS_ID == model.SYS_ID);

                if (asset == null)
                    return Json(new { success = false, message = "Not found" });

                bool isBecomingDisposed =
                    model.STATUS == "DISPOSED" && asset.STATUS != "DISPOSED";

                // 🔥 IF DISPOSING → ADD TO DISPOSAL LIST
                if (isBecomingDisposed)
                {
                    var disposal = new DisposalList
                    {
                        AssetId = asset.ASSET_ID, // using SYS_ID
                        Model = asset.ITEM_NAME,
                        PurchaseDate = asset.PURCHASE_DATE,
                        DisposedDate = DateTime.Now,
                        DisposalYear = DateTime.Now.Year,
                        Description = "Bulk disposal"

                    };

                    _context.DisposalList.Add(disposal);
                }

                // 🔥 NORMAL UPDATE
                asset.ITEM_NAME = model.ITEM_NAME;
                asset.ASSET_TYPE = model.ASSET_TYPE;
                asset.QUANTITY = model.QUANTITY;
                asset.LOCATION = model.LOCATION;
                asset.STATUS = model.STATUS;
                asset.PURCHASE_DATE = model.PURCHASE_DATE;
                asset.REMARK = model.REMARK;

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
        public IActionResult CommunicationReport(
     string assetType,
     string location,
     string status,
     bool showGraph = false)
        {
            var check = CheckAdminAccess();
            if (check != null) return check;

            try
            {
                var query = _context.CommunicationAssets.AsQueryable();

                if (!string.IsNullOrEmpty(assetType))
                    query = query.Where(x => x.ASSET_TYPE == assetType);

                if (!string.IsNullOrEmpty(location))
                    query = query.Where(x => x.LOCATION == location);

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(x => x.STATUS == status);

                var data = query.ToList();

                ViewBag.TotalCount = data.Count;

                ViewBag.AssetTypeSummary = data
                    .GroupBy(x => x.ASSET_TYPE)
                    .Select(g => new
                    {
                        AssetType = g.Key,
                        Count = g.Count()
                    })
                    .ToList();

                ViewBag.AssetTypes = _context.CommunicationAssets
                    .Select(x => x.ASSET_TYPE)
                    .Distinct()
                    .ToList();

                ViewBag.Locations = _context.CommunicationAssets
                    .Select(x => x.LOCATION)
                    .Distinct()
                    .ToList();

                ViewBag.Statuses = _context.CommunicationAssets
                    .Select(x => x.STATUS)
                    .Distinct()
                    .ToList();

                ViewBag.ShowGraph = showGraph;

                if (showGraph)
                {
                    var grouped = data
                        .GroupBy(x => new { x.LOCATION, x.ASSET_TYPE })
                        .Select(g => new
                        {
                            Location = g.Key.LOCATION,
                            AssetType = g.Key.ASSET_TYPE,
                            Count = g.Count()
                        })
                        .ToList();

                    ViewBag.GraphData = grouped;
                }

                return View(data);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<CommunicationAssets>());
            }
        }
    }
}